using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RAG
{
    public class ApiKeyLoader
    {
        static string _dashscopeApiKey = "DASHSCOPE_API_KEY";
        static string _apiKey = string.Empty;
        static string _requestUri = "https://dashscope.aliyuncs.com/compatible-mode/v1/chat/completions";

        public ApiKeyLoader(string apiKey)
        {
            _apiKey = apiKey;

            // 确认环境变量中是否api key，无的话把api key 保存到环境变量中
            LoadKey(_apiKey);

            // 多轮对应初始化
            MultiTurnChat();
        }

        #region api key
        static void LoadKey(string apiKey)
        {
            // 判断是否已经存在api key,是的话重新替换
            string ownApiKeyFromEnv = GetApiKeyFromEnvironment();
            if (apiKey != ownApiKeyFromEnv)
            {
                SetApiKey(apiKey);
                var newApiKey = GetApiKeyFromEnvironment();
                if (newApiKey == null)
                {
                    MessageBox.Show("新api key追加不成功。");
                }
                else
                {
                    MessageBox.Show("新api key追加成功。");
                }
            }
        }

        /// <summary>
        /// 保存api key到环境变量中
        /// </summary>
        /// <param name="apiKey"></param>
        /// <exception cref="ArgumentException"></exception>
        public static void SetApiKey(string apiKey)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new ArgumentException("API Key 不能为空", nameof(apiKey));
            }

            Environment.SetEnvironmentVariable(_dashscopeApiKey, apiKey.Trim(), EnvironmentVariableTarget.User);
        }

        /// <summary>
        /// 从环境变量中取出api key
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static string GetApiKeyFromEnvironment()
        {
            string apiKey = Environment.GetEnvironmentVariable(_dashscopeApiKey);

            if (!string.IsNullOrWhiteSpace(apiKey))
            {
                return apiKey;
            }
            else { return null; }
        }
        #endregion

        #region 单次问答
        /// <summary>
        /// 单次会话：没有记忆
        /// 调用千问大模型获取回答（对应 Python 版的 get_qwen_response）
        /// </summary>
        public async Task<string> GetQwenResponse(string prompt)
        {
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };

            // 设置请求头：Authorization Bearer {apiKey}
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");

            // 构造请求体（与 Python 版 messages 参数等价）
            var requestBody = new
            {
                model = "qwen-max",
                messages = new[]
                {
                new { role = "system", content = "你负责教育内容开发公司的答疑，你的名字叫公司小蜜，你要回答同事们的问题。" },
                new { role = "user", content = prompt }
            }
            };

            // 序列化为 JSON
            string json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // 发送 POST 请求到百炼兼容接口
            HttpResponseMessage response = await client.PostAsync(_requestUri, content);

            // 确保请求成功
            response.EnsureSuccessStatusCode();

            // 解析返回的 JSON，提取回答内容
            string responseJson = await response.Content.ReadAsStringAsync();
            JsonDocument doc = JsonDocument.Parse(responseJson);

            string answer = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            return answer;
        }
        #endregion

        #region 多轮对话

        static HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
        static List<Dictionary<string, string>> conversationHistory = new List<Dictionary<string, string>>();
        /// <summary>
        /// 多次会话： 每轮把用户问题和模型回答都追加进去，再传给下一次请求
        /// 初始化
        /// </summary>
        /// <param name="apiKey"></param>
        /// <returns></returns>
        public void MultiTurnChat()
        {
            // 1. 初始化对话历史，包含系统提示词
            conversationHistory.Add(new Dictionary<string, string>
            {
                { "role", "system" },
                { "content", "你负责教育内容开发公司的答疑，你的名字叫公司小蜜，你要回答同事们的问题。" }
            });

            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
        }

        public async Task<string> MultiTurnChatSendQuest(string userPrompt)
        {
            // 3. 将用户问题添加到对话历史
            conversationHistory.Add(new Dictionary<string, string>
            {
                { "role", "user" },
                { "content", userPrompt }
            });

            // 4. 调用大模型，传入完整的对话历史
            var requestBody = new
            {
                model = "qwen-max",
                messages = conversationHistory
            };

            string json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(_requestUri, content);
            response.EnsureSuccessStatusCode();

            string responseJson = await response.Content.ReadAsStringAsync();
            var doc = JsonDocument.Parse(responseJson);
            string assistantMessage = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            // 5. 将模型回复也添加到对话历史，以便下一轮对话使用
            conversationHistory.Add(new Dictionary<string, string>
            {
                { "role", "assistant" },
                { "content", assistantMessage }
            });

            return assistantMessage;
        }

        #endregion

        #region 流式问答

        /// <summary>
        /// 流式调用千问大模型，收到一个字就传一个字
        /// </summary>
        public async Task GetQwenResponseStream(string prompt, IProgress<string> progress)
        {
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };

            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");

            // 注意：stream = true 开启流式输出
            var requestBody = new
            {
                model = "qwen-max",
                stream = true,
                messages = new[]
                {
                    new { role = "system", content = "你负责教育内容开发公司的答疑，你的名字叫公司小蜜，你要回答同事们的问题。" },
                    new { role = "user", content = prompt }
                }
            };

            string json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await client.PostAsync(_requestUri, content);
            response.EnsureSuccessStatusCode();

            // 获取流，逐行读取（SSE 格式）
            var stream = await response.Content.ReadAsStreamAsync();
            var reader = new StreamReader(stream);

            while (!reader.EndOfStream)
            {
                string line = await reader.ReadLineAsync();

                // SSE 格式：每行以 "data:" 开头
                if (string.IsNullOrWhiteSpace(line) || !line.StartsWith("data:"))
                    continue;

                string data = line.Substring(5).Trim();

                // [DONE] 表示流式传输结束
                if (data == "[DONE]")
                    break;

                try
                {
                    JsonDocument doc = JsonDocument.Parse(data);
                    var choices = doc.RootElement.GetProperty("choices");

                    if (choices.GetArrayLength() > 0)
                    {
                        var delta = choices[0].GetProperty("delta");
                        if (delta.TryGetProperty("content", out JsonElement contentElement))
                        {
                            string chunk = contentElement.GetString();
                            if (!string.IsNullOrEmpty(chunk))
                            {
                                progress?.Report(chunk);  // 传回 UI
                            }
                        }
                    }
                }
                catch
                {
                    // 忽略解析失败的行
                    MessageBox.Show("解释出错");
                }
            }
        }

        #endregion
    }
}
