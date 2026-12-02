namespace RoomsChat
{
    partial class ChatForm
    {
        private void InitializeComponent()
        {
            this.tabs = new System.Windows.Forms.TabControl();
            this.chatTab = new System.Windows.Forms.TabPage();
            this.serverTab = new System.Windows.Forms.TabPage();
            this.clientIpLabel = new System.Windows.Forms.Label();
            this.clientIp = new System.Windows.Forms.TextBox();
            this.clientPortLabel = new System.Windows.Forms.Label();
            this.clientPort = new System.Windows.Forms.NumericUpDown();
            this.loginLabel = new System.Windows.Forms.Label();
            this.loginText = new System.Windows.Forms.TextBox();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.passwordText = new System.Windows.Forms.TextBox();
            this.loginButton = new System.Windows.Forms.Button();
            this.registerButton = new System.Windows.Forms.Button();
            this.disconnectButton = new System.Windows.Forms.Button();
            this.roomLabel = new System.Windows.Forms.Label();
            this.roomText = new System.Windows.Forms.TextBox();
            this.createButton = new System.Windows.Forms.Button();
            this.joinButton = new System.Windows.Forms.Button();
            this.leaveButton = new System.Windows.Forms.Button();
            this.listButton = new System.Windows.Forms.Button();
            this.currentRoom = new System.Windows.Forms.Label();
            this.historyText = new System.Windows.Forms.TextBox();
            this.modeLabel = new System.Windows.Forms.Label();
            this.modeBox = new System.Windows.Forms.ComboBox();
            this.targetLabel = new System.Windows.Forms.Label();
            this.targetText = new System.Windows.Forms.TextBox();
            this.messageText = new System.Windows.Forms.TextBox();
            this.sendButton = new System.Windows.Forms.Button();
            this.serverIpLabel = new System.Windows.Forms.Label();
            this.serverIp = new System.Windows.Forms.TextBox();
            this.serverPortLabel = new System.Windows.Forms.Label();
            this.serverPort = new System.Windows.Forms.NumericUpDown();
            this.startButton = new System.Windows.Forms.Button();
            this.wordsLabel = new System.Windows.Forms.Label();
            this.wordsText = new System.Windows.Forms.TextBox();
            this.applyWordsButton = new System.Windows.Forms.Button();
            this.banLabel = new System.Windows.Forms.Label();
            this.banLogin = new System.Windows.Forms.TextBox();
            this.minutesLabel = new System.Windows.Forms.Label();
            this.minutesBox = new System.Windows.Forms.NumericUpDown();
            this.banButton = new System.Windows.Forms.Button();
            this.deleteButton = new System.Windows.Forms.Button();
            this.adminLabel = new System.Windows.Forms.Label();
            this.adminLog = new System.Windows.Forms.TextBox();
            this.tabs.SuspendLayout();
            this.chatTab.SuspendLayout();
            this.serverTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.clientPort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.serverPort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.minutesBox)).BeginInit();
            this.SuspendLayout();
            //
            // tabs
            //
            this.tabs.Controls.Add(this.chatTab);
            this.tabs.Controls.Add(this.serverTab);
            this.tabs.Location = new System.Drawing.Point(12, 12);
            this.tabs.Name = "tabs";
            this.tabs.Size = new System.Drawing.Size(650, 505);
            this.tabs.TabIndex = 0;
            this.tabs.SelectedIndex = 0;
            //
            // chatTab
            //
            this.chatTab.Controls.Add(this.clientIpLabel);
            this.chatTab.Controls.Add(this.clientIp);
            this.chatTab.Controls.Add(this.clientPortLabel);
            this.chatTab.Controls.Add(this.clientPort);
            this.chatTab.Controls.Add(this.loginLabel);
            this.chatTab.Controls.Add(this.loginText);
            this.chatTab.Controls.Add(this.passwordLabel);
            this.chatTab.Controls.Add(this.passwordText);
            this.chatTab.Controls.Add(this.loginButton);
            this.chatTab.Controls.Add(this.registerButton);
            this.chatTab.Controls.Add(this.disconnectButton);
            this.chatTab.Controls.Add(this.roomLabel);
            this.chatTab.Controls.Add(this.roomText);
            this.chatTab.Controls.Add(this.createButton);
            this.chatTab.Controls.Add(this.joinButton);
            this.chatTab.Controls.Add(this.leaveButton);
            this.chatTab.Controls.Add(this.listButton);
            this.chatTab.Controls.Add(this.currentRoom);
            this.chatTab.Controls.Add(this.historyText);
            this.chatTab.Controls.Add(this.modeLabel);
            this.chatTab.Controls.Add(this.modeBox);
            this.chatTab.Controls.Add(this.targetLabel);
            this.chatTab.Controls.Add(this.targetText);
            this.chatTab.Controls.Add(this.messageText);
            this.chatTab.Controls.Add(this.sendButton);
            this.chatTab.Location = new System.Drawing.Point(4, 22);
            this.chatTab.Name = "chatTab";
            this.chatTab.Size = new System.Drawing.Size(642, 479);
            this.chatTab.TabIndex = 0;
            this.chatTab.UseVisualStyleBackColor = true;
            this.chatTab.Text = "Чат";
            //
            // serverTab
            //
            this.serverTab.Controls.Add(this.serverIpLabel);
            this.serverTab.Controls.Add(this.serverIp);
            this.serverTab.Controls.Add(this.serverPortLabel);
            this.serverTab.Controls.Add(this.serverPort);
            this.serverTab.Controls.Add(this.startButton);
            this.serverTab.Controls.Add(this.wordsLabel);
            this.serverTab.Controls.Add(this.wordsText);
            this.serverTab.Controls.Add(this.applyWordsButton);
            this.serverTab.Controls.Add(this.banLabel);
            this.serverTab.Controls.Add(this.banLogin);
            this.serverTab.Controls.Add(this.minutesLabel);
            this.serverTab.Controls.Add(this.minutesBox);
            this.serverTab.Controls.Add(this.banButton);
            this.serverTab.Controls.Add(this.deleteButton);
            this.serverTab.Controls.Add(this.adminLabel);
            this.serverTab.Controls.Add(this.adminLog);
            this.serverTab.Location = new System.Drawing.Point(4, 22);
            this.serverTab.Name = "serverTab";
            this.serverTab.Size = new System.Drawing.Size(642, 479);
            this.serverTab.TabIndex = 1;
            this.serverTab.UseVisualStyleBackColor = true;
            this.serverTab.Text = "Сервер / администратор";
            //
            // clientIpLabel
            //
            this.clientIpLabel.Location = new System.Drawing.Point(15, 18);
            this.clientIpLabel.Name = "clientIpLabel";
            this.clientIpLabel.Size = new System.Drawing.Size(70, 16);
            this.clientIpLabel.TabIndex = 0;
            this.clientIpLabel.AutoSize = true;
            this.clientIpLabel.Text = "IP сервера";
            //
            // clientIp
            //
            this.clientIp.Location = new System.Drawing.Point(90, 15);
            this.clientIp.Name = "clientIp";
            this.clientIp.Size = new System.Drawing.Size(133, 20);
            this.clientIp.TabIndex = 1;
            this.clientIp.Text = "127.0.0.1";
            //
            // clientPortLabel
            //
            this.clientPortLabel.Location = new System.Drawing.Point(243, 26);
            this.clientPortLabel.Name = "clientPortLabel";
            this.clientPortLabel.Size = new System.Drawing.Size(40, 16);
            this.clientPortLabel.TabIndex = 2;
            this.clientPortLabel.AutoSize = true;
            this.clientPortLabel.Text = "Порт";
            //
            // clientPort
            //
            this.clientPort.Location = new System.Drawing.Point(285, 23);
            this.clientPort.Name = "clientPort";
            this.clientPort.Size = new System.Drawing.Size(70, 20);
            this.clientPort.TabIndex = 3;
            this.clientPort.Maximum = 65535;
            this.clientPort.Minimum = 1;
            this.clientPort.Value = 5204;
            //
            // loginLabel
            //
            this.loginLabel.Location = new System.Drawing.Point(17, 54);
            this.loginLabel.Name = "loginLabel";
            this.loginLabel.Size = new System.Drawing.Size(60, 16);
            this.loginLabel.TabIndex = 4;
            this.loginLabel.AutoSize = true;
            this.loginLabel.Text = "Логин";
            //
            // loginText
            //
            this.loginText.Location = new System.Drawing.Point(90, 50);
            this.loginText.Name = "loginText";
            this.loginText.Size = new System.Drawing.Size(124, 20);
            this.loginText.TabIndex = 5;
            this.loginText.MaxLength = 24;
            //
            // passwordLabel
            //
            this.passwordLabel.Location = new System.Drawing.Point(233, 60);
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Size = new System.Drawing.Size(53, 16);
            this.passwordLabel.TabIndex = 6;
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Text = "Пароль";
            //
            // passwordText
            //
            this.passwordText.Location = new System.Drawing.Point(285, 56);
            this.passwordText.Name = "passwordText";
            this.passwordText.Size = new System.Drawing.Size(114, 20);
            this.passwordText.TabIndex = 7;
            this.passwordText.UseSystemPasswordChar = true;
            this.passwordText.MaxLength = 80;
            //
            // loginButton
            //
            this.loginButton.Location = new System.Drawing.Point(415, 14);
            this.loginButton.Name = "loginButton";
            this.loginButton.Size = new System.Drawing.Size(103, 25);
            this.loginButton.TabIndex = 8;
            this.loginButton.Enabled = true;
            this.loginButton.UseVisualStyleBackColor = true;
            this.loginButton.Text = "Войти в чат";
            this.loginButton.Click += new System.EventHandler(this.loginButton_Click);
            //
            // registerButton
            //
            this.registerButton.Location = new System.Drawing.Point(530, 21);
            this.registerButton.Name = "registerButton";
            this.registerButton.Size = new System.Drawing.Size(100, 25);
            this.registerButton.TabIndex = 9;
            this.registerButton.Enabled = true;
            this.registerButton.UseVisualStyleBackColor = true;
            this.registerButton.Text = "Регистрация";
            this.registerButton.Click += new System.EventHandler(this.registerButton_Click);
            //
            // disconnectButton
            //
            this.disconnectButton.Location = new System.Drawing.Point(432, 56);
            this.disconnectButton.Name = "disconnectButton";
            this.disconnectButton.Size = new System.Drawing.Size(110, 25);
            this.disconnectButton.TabIndex = 10;
            this.disconnectButton.Enabled = false;
            this.disconnectButton.UseVisualStyleBackColor = true;
            this.disconnectButton.Text = "Отключиться";
            this.disconnectButton.Click += new System.EventHandler(this.disconnectButton_Click);
            //
            // roomLabel
            //
            this.roomLabel.Location = new System.Drawing.Point(15, 100);
            this.roomLabel.Name = "roomLabel";
            this.roomLabel.Size = new System.Drawing.Size(120, 16);
            this.roomLabel.TabIndex = 11;
            this.roomLabel.AutoSize = true;
            this.roomLabel.Text = "Название комнаты";
            //
            // roomText
            //
            this.roomText.Location = new System.Drawing.Point(133, 95);
            this.roomText.Name = "roomText";
            this.roomText.Size = new System.Drawing.Size(155, 20);
            this.roomText.TabIndex = 12;
            this.roomText.MaxLength = 24;
            //
            // createButton
            //
            this.createButton.Location = new System.Drawing.Point(307, 90);
            this.createButton.Name = "createButton";
            this.createButton.Size = new System.Drawing.Size(77, 25);
            this.createButton.TabIndex = 13;
            this.createButton.Enabled = false;
            this.createButton.UseVisualStyleBackColor = true;
            this.createButton.Text = "Создать";
            this.createButton.Click += new System.EventHandler(this.createButton_Click);
            //
            // joinButton
            //
            this.joinButton.Location = new System.Drawing.Point(395, 96);
            this.joinButton.Name = "joinButton";
            this.joinButton.Size = new System.Drawing.Size(65, 25);
            this.joinButton.TabIndex = 14;
            this.joinButton.Enabled = false;
            this.joinButton.UseVisualStyleBackColor = true;
            this.joinButton.Text = "Войти";
            this.joinButton.Click += new System.EventHandler(this.joinButton_Click);
            //
            // leaveButton
            //
            this.leaveButton.Location = new System.Drawing.Point(470, 94);
            this.leaveButton.Name = "leaveButton";
            this.leaveButton.Size = new System.Drawing.Size(67, 25);
            this.leaveButton.TabIndex = 15;
            this.leaveButton.Enabled = false;
            this.leaveButton.UseVisualStyleBackColor = true;
            this.leaveButton.Text = "Выйти";
            this.leaveButton.Click += new System.EventHandler(this.leaveButton_Click);
            //
            // listButton
            //
            this.listButton.Location = new System.Drawing.Point(550, 99);
            this.listButton.Name = "listButton";
            this.listButton.Size = new System.Drawing.Size(73, 25);
            this.listButton.TabIndex = 16;
            this.listButton.Enabled = false;
            this.listButton.UseVisualStyleBackColor = true;
            this.listButton.Text = "Списки";
            this.listButton.Click += new System.EventHandler(this.listButton_Click);
            //
            // currentRoom
            //
            this.currentRoom.Location = new System.Drawing.Point(17, 132);
            this.currentRoom.Name = "currentRoom";
            this.currentRoom.Size = new System.Drawing.Size(210, 16);
            this.currentRoom.TabIndex = 17;
            this.currentRoom.AutoSize = true;
            this.currentRoom.Text = "Вне комнаты";
            //
            // historyText
            //
            this.historyText.Location = new System.Drawing.Point(15, 154);
            this.historyText.Name = "historyText";
            this.historyText.Size = new System.Drawing.Size(609, 208);
            this.historyText.TabIndex = 18;
            this.historyText.Multiline = true;
            this.historyText.ReadOnly = true;
            this.historyText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.historyText.TabStop = false;
            //
            // modeLabel
            //
            this.modeLabel.Location = new System.Drawing.Point(17, 378);
            this.modeLabel.Name = "modeLabel";
            this.modeLabel.Size = new System.Drawing.Size(56, 16);
            this.modeLabel.TabIndex = 19;
            this.modeLabel.AutoSize = true;
            this.modeLabel.Text = "Кому";
            //
            // modeBox
            //
            this.modeBox.Location = new System.Drawing.Point(62, 374);
            this.modeBox.Name = "modeBox";
            this.modeBox.Size = new System.Drawing.Size(111, 21);
            this.modeBox.TabIndex = 20;
            this.modeBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.modeBox.Items.AddRange(new object[] { "Всем", "Личное", "В комнату" });
            this.modeBox.SelectedIndexChanged += new System.EventHandler(this.modeBox_SelectedIndexChanged);
            //
            // targetLabel
            //
            this.targetLabel.Location = new System.Drawing.Point(191, 385);
            this.targetLabel.Name = "targetLabel";
            this.targetLabel.Size = new System.Drawing.Size(110, 16);
            this.targetLabel.TabIndex = 21;
            this.targetLabel.AutoSize = true;
            this.targetLabel.Text = "Логин для личного";
            //
            // targetText
            //
            this.targetText.Location = new System.Drawing.Point(313, 380);
            this.targetText.Name = "targetText";
            this.targetText.Size = new System.Drawing.Size(149, 20);
            this.targetText.TabIndex = 22;
            this.targetText.MaxLength = 24;
            //
            // messageText
            //
            this.messageText.Location = new System.Drawing.Point(16, 418);
            this.messageText.Name = "messageText";
            this.messageText.Size = new System.Drawing.Size(481, 20);
            this.messageText.TabIndex = 23;
            this.messageText.MaxLength = 2000;
            //
            // sendButton
            //
            this.sendButton.Location = new System.Drawing.Point(514, 411);
            this.sendButton.Name = "sendButton";
            this.sendButton.Size = new System.Drawing.Size(107, 25);
            this.sendButton.TabIndex = 24;
            this.sendButton.Enabled = false;
            this.sendButton.UseVisualStyleBackColor = true;
            this.sendButton.Text = "Отправить";
            this.sendButton.Click += new System.EventHandler(this.sendButton_Click);
            //
            // serverIpLabel
            //
            this.serverIpLabel.Location = new System.Drawing.Point(17, 20);
            this.serverIpLabel.Name = "serverIpLabel";
            this.serverIpLabel.Size = new System.Drawing.Size(67, 16);
            this.serverIpLabel.TabIndex = 0;
            this.serverIpLabel.AutoSize = true;
            this.serverIpLabel.Text = "IP-адрес";
            //
            // serverIp
            //
            this.serverIp.Location = new System.Drawing.Point(86, 17);
            this.serverIp.Name = "serverIp";
            this.serverIp.Size = new System.Drawing.Size(137, 20);
            this.serverIp.TabIndex = 1;
            this.serverIp.Text = "127.0.0.1";
            //
            // serverPortLabel
            //
            this.serverPortLabel.Location = new System.Drawing.Point(251, 29);
            this.serverPortLabel.Name = "serverPortLabel";
            this.serverPortLabel.Size = new System.Drawing.Size(40, 16);
            this.serverPortLabel.TabIndex = 2;
            this.serverPortLabel.AutoSize = true;
            this.serverPortLabel.Text = "Порт";
            //
            // serverPort
            //
            this.serverPort.Location = new System.Drawing.Point(295, 25);
            this.serverPort.Name = "serverPort";
            this.serverPort.Size = new System.Drawing.Size(71, 20);
            this.serverPort.TabIndex = 3;
            this.serverPort.Maximum = 65535;
            this.serverPort.Minimum = 1;
            this.serverPort.Value = 5204;
            //
            // startButton
            //
            this.startButton.Location = new System.Drawing.Point(395, 14);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(142, 25);
            this.startButton.TabIndex = 4;
            this.startButton.Enabled = true;
            this.startButton.UseVisualStyleBackColor = true;
            this.startButton.Text = "Запустить сервер";
            this.startButton.Click += new System.EventHandler(this.startButton_Click);
            //
            // wordsLabel
            //
            this.wordsLabel.Location = new System.Drawing.Point(16, 72);
            this.wordsLabel.Name = "wordsLabel";
            this.wordsLabel.Size = new System.Drawing.Size(240, 16);
            this.wordsLabel.TabIndex = 5;
            this.wordsLabel.AutoSize = true;
            this.wordsLabel.Text = "Запрещённые слова через запятую";
            //
            // wordsText
            //
            this.wordsText.Location = new System.Drawing.Point(16, 93);
            this.wordsText.Name = "wordsText";
            this.wordsText.Size = new System.Drawing.Size(380, 20);
            this.wordsText.TabIndex = 6;
            this.wordsText.MaxLength = 1000;
            this.wordsText.Text = "спам";
            //
            // applyWordsButton
            //
            this.applyWordsButton.Location = new System.Drawing.Point(415, 98);
            this.applyWordsButton.Name = "applyWordsButton";
            this.applyWordsButton.Size = new System.Drawing.Size(109, 25);
            this.applyWordsButton.TabIndex = 7;
            this.applyWordsButton.Enabled = false;
            this.applyWordsButton.UseVisualStyleBackColor = true;
            this.applyWordsButton.Text = "Применить";
            this.applyWordsButton.Click += new System.EventHandler(this.applyWordsButton_Click);
            //
            // banLabel
            //
            this.banLabel.Location = new System.Drawing.Point(16, 148);
            this.banLabel.Name = "banLabel";
            this.banLabel.Size = new System.Drawing.Size(117, 16);
            this.banLabel.TabIndex = 8;
            this.banLabel.AutoSize = true;
            this.banLabel.Text = "Логин пользователя";
            //
            // banLogin
            //
            this.banLogin.Location = new System.Drawing.Point(142, 144);
            this.banLogin.Name = "banLogin";
            this.banLogin.Size = new System.Drawing.Size(143, 20);
            this.banLogin.TabIndex = 9;
            this.banLogin.MaxLength = 24;
            //
            // minutesLabel
            //
            this.minutesLabel.Location = new System.Drawing.Point(307, 155);
            this.minutesLabel.Name = "minutesLabel";
            this.minutesLabel.Size = new System.Drawing.Size(55, 16);
            this.minutesLabel.TabIndex = 10;
            this.minutesLabel.AutoSize = true;
            this.minutesLabel.Text = "Минут";
            //
            // minutesBox
            //
            this.minutesBox.Location = new System.Drawing.Point(365, 150);
            this.minutesBox.Name = "minutesBox";
            this.minutesBox.Size = new System.Drawing.Size(73, 20);
            this.minutesBox.TabIndex = 11;
            this.minutesBox.Maximum = 525600;
            this.minutesBox.Minimum = 1;
            this.minutesBox.Value = 5;
            //
            // banButton
            //
            this.banButton.Location = new System.Drawing.Point(465, 142);
            this.banButton.Name = "banButton";
            this.banButton.Size = new System.Drawing.Size(132, 25);
            this.banButton.TabIndex = 12;
            this.banButton.Enabled = false;
            this.banButton.UseVisualStyleBackColor = true;
            this.banButton.Text = "Заблокировать";
            this.banButton.Click += new System.EventHandler(this.banButton_Click);
            //
            // deleteButton
            //
            this.deleteButton.Location = new System.Drawing.Point(457, 183);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(142, 25);
            this.deleteButton.TabIndex = 13;
            this.deleteButton.Enabled = false;
            this.deleteButton.UseVisualStyleBackColor = true;
            this.deleteButton.Text = "Удалить навсегда";
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            //
            // adminLabel
            //
            this.adminLabel.Location = new System.Drawing.Point(17, 223);
            this.adminLabel.Name = "adminLabel";
            this.adminLabel.Size = new System.Drawing.Size(170, 16);
            this.adminLabel.TabIndex = 14;
            this.adminLabel.AutoSize = true;
            this.adminLabel.Text = "Журнал администратора";
            //
            // adminLog
            //
            this.adminLog.Location = new System.Drawing.Point(15, 245);
            this.adminLog.Name = "adminLog";
            this.adminLog.Size = new System.Drawing.Size(604, 207);
            this.adminLog.TabIndex = 15;
            this.adminLog.Multiline = true;
            this.adminLog.ReadOnly = true;
            this.adminLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.adminLog.TabStop = false;
            //
            // ChatForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(674, 529);
            this.Controls.Add(this.tabs);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ChatForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Чат с комнатами";
            ((System.ComponentModel.ISupportInitialize)(this.minutesBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.serverPort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.clientPort)).EndInit();
            this.serverTab.ResumeLayout(false);
            this.serverTab.PerformLayout();
            this.chatTab.ResumeLayout(false);
            this.chatTab.PerformLayout();
            this.tabs.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage chatTab;
        private System.Windows.Forms.TabPage serverTab;
        private System.Windows.Forms.Label clientIpLabel;
        private System.Windows.Forms.TextBox clientIp;
        private System.Windows.Forms.Label clientPortLabel;
        private System.Windows.Forms.NumericUpDown clientPort;
        private System.Windows.Forms.Label loginLabel;
        private System.Windows.Forms.TextBox loginText;
        private System.Windows.Forms.Label passwordLabel;
        private System.Windows.Forms.TextBox passwordText;
        private System.Windows.Forms.Button loginButton;
        private System.Windows.Forms.Button registerButton;
        private System.Windows.Forms.Button disconnectButton;
        private System.Windows.Forms.Label roomLabel;
        private System.Windows.Forms.TextBox roomText;
        private System.Windows.Forms.Button createButton;
        private System.Windows.Forms.Button joinButton;
        private System.Windows.Forms.Button leaveButton;
        private System.Windows.Forms.Button listButton;
        private System.Windows.Forms.Label currentRoom;
        private System.Windows.Forms.TextBox historyText;
        private System.Windows.Forms.Label modeLabel;
        private System.Windows.Forms.ComboBox modeBox;
        private System.Windows.Forms.Label targetLabel;
        private System.Windows.Forms.TextBox targetText;
        private System.Windows.Forms.TextBox messageText;
        private System.Windows.Forms.Button sendButton;
        private System.Windows.Forms.Label serverIpLabel;
        private System.Windows.Forms.TextBox serverIp;
        private System.Windows.Forms.Label serverPortLabel;
        private System.Windows.Forms.NumericUpDown serverPort;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.Label wordsLabel;
        private System.Windows.Forms.TextBox wordsText;
        private System.Windows.Forms.Button applyWordsButton;
        private System.Windows.Forms.Label banLabel;
        private System.Windows.Forms.TextBox banLogin;
        private System.Windows.Forms.Label minutesLabel;
        private System.Windows.Forms.NumericUpDown minutesBox;
        private System.Windows.Forms.Button banButton;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Label adminLabel;
        private System.Windows.Forms.TextBox adminLog;
    }
}
