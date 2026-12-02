namespace SocketChat
{
    partial class ChatForm
    {
        private void InitializeComponent()
        {
            this.ipLabel = new System.Windows.Forms.Label();
            this.ipText = new System.Windows.Forms.TextBox();
            this.portLabel = new System.Windows.Forms.Label();
            this.portBox = new System.Windows.Forms.NumericUpDown();
            this.connectButton = new System.Windows.Forms.Button();
            this.automaticBox = new System.Windows.Forms.CheckBox();
            this.historyLabel = new System.Windows.Forms.Label();
            this.historyText = new System.Windows.Forms.TextBox();
            this.messageText = new System.Windows.Forms.TextBox();
            this.sendButton = new System.Windows.Forms.Button();
            this.byeButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.portBox)).BeginInit();
            this.SuspendLayout();
            //
            // ipLabel
            //
            this.ipLabel.Location = new System.Drawing.Point(16, 18);
            this.ipLabel.Name = "ipLabel";
            this.ipLabel.Size = new System.Drawing.Size(68, 16);
            this.ipLabel.TabIndex = 0;
            this.ipLabel.AutoSize = true;
            this.ipLabel.Text = "IP-адрес";
            //
            // ipText
            //
            this.ipText.Location = new System.Drawing.Point(85, 15);
            this.ipText.Name = "ipText";
            this.ipText.Size = new System.Drawing.Size(147, 20);
            this.ipText.TabIndex = 1;
            this.ipText.Text = "127.0.0.1";
            //
            // portLabel
            //
            this.portLabel.Location = new System.Drawing.Point(253, 26);
            this.portLabel.Name = "portLabel";
            this.portLabel.Size = new System.Drawing.Size(40, 16);
            this.portLabel.TabIndex = 2;
            this.portLabel.AutoSize = true;
            this.portLabel.Text = "Порт";
            //
            // portBox
            //
            this.portBox.Location = new System.Drawing.Point(298, 23);
            this.portBox.Name = "portBox";
            this.portBox.Size = new System.Drawing.Size(72, 20);
            this.portBox.TabIndex = 3;
            this.portBox.Maximum = 65535;
            this.portBox.Minimum = 1;
            this.portBox.Value = 5202;
            //
            // connectButton
            //
            this.connectButton.Location = new System.Drawing.Point(396, 13);
            this.connectButton.Name = "connectButton";
            this.connectButton.Size = new System.Drawing.Size(144, 25);
            this.connectButton.TabIndex = 4;
            this.connectButton.Enabled = true;
            this.connectButton.UseVisualStyleBackColor = true;
            this.connectButton.Text = "Подсоединиться";
            this.connectButton.Click += new System.EventHandler(this.connectButton_Click);
            //
            // automaticBox
            //
            this.automaticBox.Location = new System.Drawing.Point(18, 53);
            this.automaticBox.Name = "automaticBox";
            this.automaticBox.Size = new System.Drawing.Size(201, 22);
            this.automaticBox.TabIndex = 5;
            this.automaticBox.AutoSize = true;
            this.automaticBox.UseVisualStyleBackColor = true;
            this.automaticBox.Text = "Отвечать автоматически";
            //
            // historyLabel
            //
            this.historyLabel.Location = new System.Drawing.Point(16, 91);
            this.historyLabel.Name = "historyLabel";
            this.historyLabel.Size = new System.Drawing.Size(85, 16);
            this.historyLabel.TabIndex = 6;
            this.historyLabel.AutoSize = true;
            this.historyLabel.Text = "Сообщения";
            //
            // historyText
            //
            this.historyText.Location = new System.Drawing.Point(14, 110);
            this.historyText.Name = "historyText";
            this.historyText.Size = new System.Drawing.Size(530, 208);
            this.historyText.TabIndex = 7;
            this.historyText.Multiline = true;
            this.historyText.ReadOnly = true;
            this.historyText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.historyText.TabStop = false;
            //
            // messageText
            //
            this.messageText.Location = new System.Drawing.Point(16, 335);
            this.messageText.Name = "messageText";
            this.messageText.Size = new System.Drawing.Size(399, 20);
            this.messageText.TabIndex = 8;
            this.messageText.MaxLength = 2000;
            //
            // sendButton
            //
            this.sendButton.Location = new System.Drawing.Point(433, 331);
            this.sendButton.Name = "sendButton";
            this.sendButton.Size = new System.Drawing.Size(110, 25);
            this.sendButton.TabIndex = 9;
            this.sendButton.Enabled = false;
            this.sendButton.UseVisualStyleBackColor = true;
            this.sendButton.Text = "Отправить";
            this.sendButton.Click += new System.EventHandler(this.sendButton_Click);
            //
            // byeButton
            //
            this.byeButton.Location = new System.Drawing.Point(329, 369);
            this.byeButton.Name = "byeButton";
            this.byeButton.Size = new System.Drawing.Size(119, 25);
            this.byeButton.TabIndex = 10;
            this.byeButton.Enabled = false;
            this.byeButton.UseVisualStyleBackColor = true;
            this.byeButton.Text = "Отправить Bye";
            this.byeButton.Click += new System.EventHandler(this.byeButton_Click);
            //
            // ChatForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 409);
            this.Controls.Add(this.ipLabel);
            this.Controls.Add(this.ipText);
            this.Controls.Add(this.portLabel);
            this.Controls.Add(this.portBox);
            this.Controls.Add(this.connectButton);
            this.Controls.Add(this.automaticBox);
            this.Controls.Add(this.historyLabel);
            this.Controls.Add(this.historyText);
            this.Controls.Add(this.messageText);
            this.Controls.Add(this.sendButton);
            this.Controls.Add(this.byeButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ChatForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Чат TCP";
            ((System.ComponentModel.ISupportInitialize)(this.portBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label ipLabel;
        private System.Windows.Forms.TextBox ipText;
        private System.Windows.Forms.Label portLabel;
        private System.Windows.Forms.NumericUpDown portBox;
        private System.Windows.Forms.Button connectButton;
        private System.Windows.Forms.CheckBox automaticBox;
        private System.Windows.Forms.Label historyLabel;
        private System.Windows.Forms.TextBox historyText;
        private System.Windows.Forms.TextBox messageText;
        private System.Windows.Forms.Button sendButton;
        private System.Windows.Forms.Button byeButton;
    }
}
