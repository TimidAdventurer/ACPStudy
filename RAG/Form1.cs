using System;
using System.Drawing;
using System.Windows.Forms;

namespace RAG
{
    public partial class Form1 : Form
    {
        // api key从环境变量用获取，这里只做记录
        string api_key = "sk-ws-H.PPIMMPL.2Z33.MEQCIBg_yd-IzIc5I6jRhCO5RF7sRX2Yjwu_ZiQdQImJAOymAiA8Sz83WNz9bkGBvmCs6U_zDf0epx3SXGOQs6DqoKmRYQ";

        public ApiKeyLoader _apiKeyLoader;
        public Form1()
        {
            InitializeComponent();

            // 初始化模型
            _apiKeyLoader = new ApiKeyLoader(textBox_api_key.Text);
        }

        private async void button_send_Click(object sender, System.EventArgs e)
        {
            try
            {
                // 禁用按钮，防止重复点击
                button_send.Enabled = false;

                // 显示用户的问题
                AddCommunicationLine("用户：" + textBox_user.Text, true);

                // 调用 AI（await 不会阻塞界面）
                // 只能回答一个问题，无记忆功能
                //string response = await _apiKeyLoader.GetQwenResponse(textBox_user.Text);
                // 多轮回话，有忘记功能
                string response = await _apiKeyLoader.MultiTurnChatSendQuest(textBox_user.Text);

                // 显示 AI 的回答
                AddCommunicationLine("AI：" + response);

                #region 流式输出
                //// 先在 RichTextBox 里追加 "AI：" 前缀
                //if (!string.IsNullOrEmpty(richTextBox_conmunication.Text))
                //{
                //    richTextBox_conmunication.AppendText(Environment.NewLine);
                //}
                //// 显示 AI 的回答
                //AddCommunicationLine("AI：");

                //// 定义流式回调：每收到一个字，就追加到 RichTextBox
                //var progress = new Progress<string>(chunk =>
                //{
                //    richTextBox_conmunication.AppendText(chunk);
                //    richTextBox_conmunication.ScrollToCaret();  // 自动滚动
                //    richTextBox_conmunication.Refresh();  // 强制立即重绘
                //});

                //// 流式调用（逐字返回）
                //await _apiKeyLoader.GetQwenResponseStream(textBox_user.Text, progress);
                #endregion

                // 清空输入框
                textBox_user.Clear();
            }
            catch (Exception ex)
            {
                AddCommunicationLine("系统：请求失败 - " + ex.Message);
                MessageBox.Show("请求失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // 恢复按钮
                button_send.Enabled = true;
            }
        }

        public void AddCommunicationLine(string text, bool isUser = false)
        {
            if (!string.IsNullOrEmpty(richTextBox_conmunication.Text))
            {
                richTextBox_conmunication.AppendText(Environment.NewLine);
            }

            int start = richTextBox_conmunication.Text.Length;
            richTextBox_conmunication.AppendText(text);

            if (isUser)
            {
                // 选中用户消息，设置淡蓝色
                richTextBox_conmunication.Select(start, text.Length);
                richTextBox_conmunication.SelectionColor = Color.DarkBlue;
                richTextBox_conmunication.SelectionBackColor = Color.AliceBlue;
                richTextBox_conmunication.Select(richTextBox_conmunication.Text.Length, 0);
            }

            richTextBox_conmunication.ScrollToCaret();
        }

        /// <summary>
        /// 消息类型
        /// </summary>
        public enum MessageType
        {
            User,   // 用户消息
            AI,     // AI 回复
            System  // 系统提示
        }
    }
}
