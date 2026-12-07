namespace RAG
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.textBox_api_key = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.richTextBox_conmunication = new System.Windows.Forms.RichTextBox();
            this.textBox_user = new System.Windows.Forms.TextBox();
            this.button_send = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textBox_api_key
            // 
            this.textBox_api_key.Location = new System.Drawing.Point(62, 12);
            this.textBox_api_key.Name = "textBox_api_key";
            this.textBox_api_key.Size = new System.Drawing.Size(703, 19);
            this.textBox_api_key.TabIndex = 0;
            this.textBox_api_key.Text = "sk-ws-H.PPIMMPL.2Z33.MEQCIBg_yd-IzIc5I6jRhCO5RF7sRX2Yjwu_ZiQdQImJAOymAiA8Sz83WNz9" +
    "bkGBvmCs6U_zDf0epx3SXGOQs6DqoKmRYQ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "api_key:";
            // 
            // richTextBox_conmunication
            // 
            this.richTextBox_conmunication.Location = new System.Drawing.Point(283, 37);
            this.richTextBox_conmunication.Name = "richTextBox_conmunication";
            this.richTextBox_conmunication.Size = new System.Drawing.Size(482, 373);
            this.richTextBox_conmunication.TabIndex = 2;
            this.richTextBox_conmunication.Text = "";
            // 
            // textBox_user
            // 
            this.textBox_user.Location = new System.Drawing.Point(283, 419);
            this.textBox_user.Name = "textBox_user";
            this.textBox_user.Size = new System.Drawing.Size(389, 19);
            this.textBox_user.TabIndex = 3;
            // 
            // button_send
            // 
            this.button_send.Location = new System.Drawing.Point(679, 416);
            this.button_send.Name = "button_send";
            this.button_send.Size = new System.Drawing.Size(86, 23);
            this.button_send.TabIndex = 5;
            this.button_send.Text = "发送";
            this.button_send.UseVisualStyleBackColor = true;
            this.button_send.Click += new System.EventHandler(this.button_send_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button_send);
            this.Controls.Add(this.textBox_user);
            this.Controls.Add(this.richTextBox_conmunication);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox_api_key);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox_api_key;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RichTextBox richTextBox_conmunication;
        private System.Windows.Forms.TextBox textBox_user;
        private System.Windows.Forms.Button button_send;
    }
}

