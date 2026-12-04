namespace WeatherMovies
{
    partial class Form1
    {
        private void InitializeComponent()
        {
            this.tabs = new System.Windows.Forms.TabControl();
            this.weatherTab = new System.Windows.Forms.TabPage();
            this.moviesTab = new System.Windows.Forms.TabPage();
            this.cityLabel = new System.Windows.Forms.Label();
            this.cityText = new System.Windows.Forms.TextBox();
            this.weatherKeyLabel = new System.Windows.Forms.Label();
            this.weatherKey = new System.Windows.Forms.TextBox();
            this.todayButton = new System.Windows.Forms.Button();
            this.weekButton = new System.Windows.Forms.Button();
            this.oneCallLabel = new System.Windows.Forms.Label();
            this.weatherInfo = new System.Windows.Forms.TextBox();
            this.movieLabel = new System.Windows.Forms.Label();
            this.movieTitle = new System.Windows.Forms.TextBox();
            this.movieKeyLabel = new System.Windows.Forms.Label();
            this.movieKey = new System.Windows.Forms.TextBox();
            this.movieButton = new System.Windows.Forms.Button();
            this.movieInfo = new System.Windows.Forms.TextBox();
            this.mailGroup = new System.Windows.Forms.GroupBox();
            this.smtpHostLabel = new System.Windows.Forms.Label();
            this.smtpHost = new System.Windows.Forms.TextBox();
            this.smtpPortLabel = new System.Windows.Forms.Label();
            this.smtpPort = new System.Windows.Forms.NumericUpDown();
            this.tlsBox = new System.Windows.Forms.CheckBox();
            this.fromTextLabel = new System.Windows.Forms.Label();
            this.fromText = new System.Windows.Forms.TextBox();
            this.loginTextLabel = new System.Windows.Forms.Label();
            this.loginText = new System.Windows.Forms.TextBox();
            this.passwordTextLabel = new System.Windows.Forms.Label();
            this.passwordText = new System.Windows.Forms.TextBox();
            this.toTextLabel = new System.Windows.Forms.Label();
            this.toText = new System.Windows.Forms.TextBox();
            this.subjectTextLabel = new System.Windows.Forms.Label();
            this.subjectText = new System.Windows.Forms.TextBox();
            this.bodyLabel = new System.Windows.Forms.Label();
            this.bodyText = new System.Windows.Forms.TextBox();
            this.sendButton = new System.Windows.Forms.Button();
            this.mailStatus = new System.Windows.Forms.Label();
            this.tabs.SuspendLayout();
            this.weatherTab.SuspendLayout();
            this.moviesTab.SuspendLayout();
            this.mailGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.smtpPort)).BeginInit();
            this.SuspendLayout();
            //
            // tabs
            //
            this.tabs.Controls.Add(this.weatherTab);
            this.tabs.Controls.Add(this.moviesTab);
            this.tabs.Location = new System.Drawing.Point(12, 12);
            this.tabs.Name = "tabs";
            this.tabs.Size = new System.Drawing.Size(875, 574);
            this.tabs.TabIndex = 0;
            this.tabs.SelectedIndex = 0;
            //
            // weatherTab
            //
            this.weatherTab.Controls.Add(this.cityLabel);
            this.weatherTab.Controls.Add(this.cityText);
            this.weatherTab.Controls.Add(this.weatherKeyLabel);
            this.weatherTab.Controls.Add(this.weatherKey);
            this.weatherTab.Controls.Add(this.todayButton);
            this.weatherTab.Controls.Add(this.weekButton);
            this.weatherTab.Controls.Add(this.oneCallLabel);
            this.weatherTab.Controls.Add(this.weatherInfo);
            this.weatherTab.Location = new System.Drawing.Point(4, 22);
            this.weatherTab.Name = "weatherTab";
            this.weatherTab.Size = new System.Drawing.Size(867, 548);
            this.weatherTab.TabIndex = 0;
            this.weatherTab.Text = "Погода";
            this.weatherTab.UseVisualStyleBackColor = true;
            //
            // moviesTab
            //
            this.moviesTab.Controls.Add(this.movieLabel);
            this.moviesTab.Controls.Add(this.movieTitle);
            this.moviesTab.Controls.Add(this.movieKeyLabel);
            this.moviesTab.Controls.Add(this.movieKey);
            this.moviesTab.Controls.Add(this.movieButton);
            this.moviesTab.Controls.Add(this.movieInfo);
            this.moviesTab.Controls.Add(this.mailGroup);
            this.moviesTab.Location = new System.Drawing.Point(4, 22);
            this.moviesTab.Name = "moviesTab";
            this.moviesTab.Size = new System.Drawing.Size(867, 548);
            this.moviesTab.TabIndex = 1;
            this.moviesTab.Text = "Фильмы и почта";
            this.moviesTab.UseVisualStyleBackColor = true;
            //
            // cityLabel
            //
            this.cityLabel.Location = new System.Drawing.Point(18, 23);
            this.cityLabel.Name = "cityLabel";
            this.cityLabel.Size = new System.Drawing.Size(68, 16);
            this.cityLabel.TabIndex = 0;
            this.cityLabel.AutoSize = true;
            this.cityLabel.Text = "Город";
            //
            // cityText
            //
            this.cityText.Location = new System.Drawing.Point(18, 44);
            this.cityText.Name = "cityText";
            this.cityText.Size = new System.Drawing.Size(251, 20);
            this.cityText.TabIndex = 1;
            this.cityText.MaxLength = 120;
            this.cityText.Text = "Москва,RU";
            //
            // weatherKeyLabel
            //
            this.weatherKeyLabel.Location = new System.Drawing.Point(310, 29);
            this.weatherKeyLabel.Name = "weatherKeyLabel";
            this.weatherKeyLabel.Size = new System.Drawing.Size(160, 16);
            this.weatherKeyLabel.TabIndex = 2;
            this.weatherKeyLabel.AutoSize = true;
            this.weatherKeyLabel.Text = "Ключ OpenWeatherMap";
            //
            // weatherKey
            //
            this.weatherKey.Location = new System.Drawing.Point(310, 51);
            this.weatherKey.Name = "weatherKey";
            this.weatherKey.Size = new System.Drawing.Size(269, 20);
            this.weatherKey.TabIndex = 3;
            this.weatherKey.UseSystemPasswordChar = true;
            //
            // todayButton
            //
            this.todayButton.Location = new System.Drawing.Point(600, 41);
            this.todayButton.Name = "todayButton";
            this.todayButton.Size = new System.Drawing.Size(106, 26);
            this.todayButton.TabIndex = 4;
            this.todayButton.Enabled = true;
            this.todayButton.Text = "Сегодня";
            this.todayButton.Click += new System.EventHandler(this.todayButton_Click);
            this.todayButton.UseVisualStyleBackColor = true;
            //
            // weekButton
            //
            this.weekButton.Location = new System.Drawing.Point(721, 49);
            this.weekButton.Name = "weekButton";
            this.weekButton.Size = new System.Drawing.Size(114, 26);
            this.weekButton.TabIndex = 5;
            this.weekButton.Enabled = true;
            this.weekButton.Text = "На 7 дней";
            this.weekButton.Click += new System.EventHandler(this.weekButton_Click);
            this.weekButton.UseVisualStyleBackColor = true;
            //
            // oneCallLabel
            //
            this.oneCallLabel.Location = new System.Drawing.Point(17, 88);
            this.oneCallLabel.Name = "oneCallLabel";
            this.oneCallLabel.Size = new System.Drawing.Size(350, 16);
            this.oneCallLabel.TabIndex = 6;
            this.oneCallLabel.AutoSize = true;
            this.oneCallLabel.Text = "Для 7 дней нужен доступ к One Call API 3.0.";
            //
            // weatherInfo
            //
            this.weatherInfo.Location = new System.Drawing.Point(16, 116);
            this.weatherInfo.Name = "weatherInfo";
            this.weatherInfo.Size = new System.Drawing.Size(831, 411);
            this.weatherInfo.TabIndex = 7;
            this.weatherInfo.Multiline = true;
            this.weatherInfo.ReadOnly = true;
            this.weatherInfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.weatherInfo.Font = new System.Drawing.Font("Segoe UI", 10F);
            //
            // movieLabel
            //
            this.movieLabel.Location = new System.Drawing.Point(18, 25);
            this.movieLabel.Name = "movieLabel";
            this.movieLabel.Size = new System.Drawing.Size(150, 16);
            this.movieLabel.TabIndex = 0;
            this.movieLabel.AutoSize = true;
            this.movieLabel.Text = "Название фильма";
            //
            // movieTitle
            //
            this.movieTitle.Location = new System.Drawing.Point(17, 48);
            this.movieTitle.Name = "movieTitle";
            this.movieTitle.Size = new System.Drawing.Size(369, 20);
            this.movieTitle.TabIndex = 1;
            this.movieTitle.MaxLength = 160;
            this.movieTitle.Text = "Interstellar";
            //
            // movieKeyLabel
            //
            this.movieKeyLabel.Location = new System.Drawing.Point(21, 85);
            this.movieKeyLabel.Name = "movieKeyLabel";
            this.movieKeyLabel.Size = new System.Drawing.Size(100, 16);
            this.movieKeyLabel.TabIndex = 2;
            this.movieKeyLabel.AutoSize = true;
            this.movieKeyLabel.Text = "Ключ OMDb";
            //
            // movieKey
            //
            this.movieKey.Location = new System.Drawing.Point(18, 106);
            this.movieKey.Name = "movieKey";
            this.movieKey.Size = new System.Drawing.Size(234, 20);
            this.movieKey.TabIndex = 3;
            this.movieKey.UseSystemPasswordChar = true;
            //
            // movieButton
            //
            this.movieButton.Location = new System.Drawing.Point(267, 100);
            this.movieButton.Name = "movieButton";
            this.movieButton.Size = new System.Drawing.Size(120, 26);
            this.movieButton.TabIndex = 4;
            this.movieButton.Enabled = true;
            this.movieButton.Text = "Найти фильм";
            this.movieButton.Click += new System.EventHandler(this.movieButton_Click);
            this.movieButton.UseVisualStyleBackColor = true;
            //
            // movieInfo
            //
            this.movieInfo.Location = new System.Drawing.Point(16, 146);
            this.movieInfo.Name = "movieInfo";
            this.movieInfo.Size = new System.Drawing.Size(372, 380);
            this.movieInfo.TabIndex = 5;
            this.movieInfo.Multiline = true;
            this.movieInfo.ReadOnly = true;
            this.movieInfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // mailGroup
            //
            this.mailGroup.Controls.Add(this.smtpHostLabel);
            this.mailGroup.Controls.Add(this.smtpHost);
            this.mailGroup.Controls.Add(this.smtpPortLabel);
            this.mailGroup.Controls.Add(this.smtpPort);
            this.mailGroup.Controls.Add(this.tlsBox);
            this.mailGroup.Controls.Add(this.fromTextLabel);
            this.mailGroup.Controls.Add(this.fromText);
            this.mailGroup.Controls.Add(this.loginTextLabel);
            this.mailGroup.Controls.Add(this.loginText);
            this.mailGroup.Controls.Add(this.passwordTextLabel);
            this.mailGroup.Controls.Add(this.passwordText);
            this.mailGroup.Controls.Add(this.toTextLabel);
            this.mailGroup.Controls.Add(this.toText);
            this.mailGroup.Controls.Add(this.subjectTextLabel);
            this.mailGroup.Controls.Add(this.subjectText);
            this.mailGroup.Controls.Add(this.bodyLabel);
            this.mailGroup.Controls.Add(this.bodyText);
            this.mailGroup.Controls.Add(this.sendButton);
            this.mailGroup.Controls.Add(this.mailStatus);
            this.mailGroup.Location = new System.Drawing.Point(410, 14);
            this.mailGroup.Name = "mailGroup";
            this.mailGroup.Size = new System.Drawing.Size(437, 514);
            this.mailGroup.TabIndex = 6;
            this.mailGroup.TabStop = false;
            this.mailGroup.Text = "Отправка по почте";
            //
            // smtpHostLabel
            //
            this.smtpHostLabel.Location = new System.Drawing.Point(15, 25);
            this.smtpHostLabel.Name = "smtpHostLabel";
            this.smtpHostLabel.Size = new System.Drawing.Size(130, 16);
            this.smtpHostLabel.TabIndex = 0;
            this.smtpHostLabel.AutoSize = true;
            this.smtpHostLabel.Text = "Сервер SMTP";
            //
            // smtpHost
            //
            this.smtpHost.Location = new System.Drawing.Point(15, 47);
            this.smtpHost.Name = "smtpHost";
            this.smtpHost.Size = new System.Drawing.Size(237, 20);
            this.smtpHost.TabIndex = 1;
            //
            // smtpPortLabel
            //
            this.smtpPortLabel.Location = new System.Drawing.Point(270, 27);
            this.smtpPortLabel.Name = "smtpPortLabel";
            this.smtpPortLabel.Size = new System.Drawing.Size(55, 16);
            this.smtpPortLabel.TabIndex = 2;
            this.smtpPortLabel.AutoSize = true;
            this.smtpPortLabel.Text = "Порт";
            //
            // smtpPort
            //
            this.smtpPort.Location = new System.Drawing.Point(270, 50);
            this.smtpPort.Name = "smtpPort";
            this.smtpPort.Size = new System.Drawing.Size(56, 20);
            this.smtpPort.TabIndex = 3;
            this.smtpPort.Maximum = 65535;
            this.smtpPort.Minimum = 1;
            this.smtpPort.Value = 587;
            //
            // tlsBox
            //
            this.tlsBox.Location = new System.Drawing.Point(340, 51);
            this.tlsBox.Name = "tlsBox";
            this.tlsBox.Size = new System.Drawing.Size(90, 22);
            this.tlsBox.TabIndex = 4;
            this.tlsBox.AutoSize = true;
            this.tlsBox.Checked = true;
            this.tlsBox.Text = "STARTTLS";
            this.tlsBox.UseVisualStyleBackColor = true;
            //
            // fromTextLabel
            //
            this.fromTextLabel.Location = new System.Drawing.Point(16, 88);
            this.fromTextLabel.Name = "fromTextLabel";
            this.fromTextLabel.Size = new System.Drawing.Size(104, 16);
            this.fromTextLabel.TabIndex = 5;
            this.fromTextLabel.AutoSize = true;
            this.fromTextLabel.Text = "Отправитель";
            //
            // fromText
            //
            this.fromText.Location = new System.Drawing.Point(129, 85);
            this.fromText.Name = "fromText";
            this.fromText.Size = new System.Drawing.Size(288, 20);
            this.fromText.TabIndex = 6;
            //
            // loginTextLabel
            //
            this.loginTextLabel.Location = new System.Drawing.Point(16, 119);
            this.loginTextLabel.Name = "loginTextLabel";
            this.loginTextLabel.Size = new System.Drawing.Size(104, 16);
            this.loginTextLabel.TabIndex = 7;
            this.loginTextLabel.AutoSize = true;
            this.loginTextLabel.Text = "Логин SMTP";
            //
            // loginText
            //
            this.loginText.Location = new System.Drawing.Point(129, 116);
            this.loginText.Name = "loginText";
            this.loginText.Size = new System.Drawing.Size(288, 20);
            this.loginText.TabIndex = 8;
            //
            // passwordTextLabel
            //
            this.passwordTextLabel.Location = new System.Drawing.Point(16, 150);
            this.passwordTextLabel.Name = "passwordTextLabel";
            this.passwordTextLabel.Size = new System.Drawing.Size(104, 16);
            this.passwordTextLabel.TabIndex = 9;
            this.passwordTextLabel.AutoSize = true;
            this.passwordTextLabel.Text = "Пароль SMTP";
            //
            // passwordText
            //
            this.passwordText.Location = new System.Drawing.Point(129, 147);
            this.passwordText.Name = "passwordText";
            this.passwordText.Size = new System.Drawing.Size(288, 20);
            this.passwordText.TabIndex = 10;
            this.passwordText.UseSystemPasswordChar = true;
            //
            // toTextLabel
            //
            this.toTextLabel.Location = new System.Drawing.Point(16, 186);
            this.toTextLabel.Name = "toTextLabel";
            this.toTextLabel.Size = new System.Drawing.Size(104, 16);
            this.toTextLabel.TabIndex = 11;
            this.toTextLabel.AutoSize = true;
            this.toTextLabel.Text = "Адресат";
            //
            // toText
            //
            this.toText.Location = new System.Drawing.Point(129, 183);
            this.toText.Name = "toText";
            this.toText.Size = new System.Drawing.Size(288, 20);
            this.toText.TabIndex = 12;
            //
            // subjectTextLabel
            //
            this.subjectTextLabel.Location = new System.Drawing.Point(16, 219);
            this.subjectTextLabel.Name = "subjectTextLabel";
            this.subjectTextLabel.Size = new System.Drawing.Size(104, 16);
            this.subjectTextLabel.TabIndex = 13;
            this.subjectTextLabel.AutoSize = true;
            this.subjectTextLabel.Text = "Тема";
            //
            // subjectText
            //
            this.subjectText.Location = new System.Drawing.Point(129, 216);
            this.subjectText.Name = "subjectText";
            this.subjectText.Size = new System.Drawing.Size(288, 20);
            this.subjectText.TabIndex = 14;
            //
            // bodyLabel
            //
            this.bodyLabel.Location = new System.Drawing.Point(17, 252);
            this.bodyLabel.Name = "bodyLabel";
            this.bodyLabel.Size = new System.Drawing.Size(113, 16);
            this.bodyLabel.TabIndex = 15;
            this.bodyLabel.AutoSize = true;
            this.bodyLabel.Text = "Текст письма";
            //
            // bodyText
            //
            this.bodyText.Location = new System.Drawing.Point(15, 274);
            this.bodyText.Name = "bodyText";
            this.bodyText.Size = new System.Drawing.Size(402, 119);
            this.bodyText.TabIndex = 16;
            this.bodyText.Multiline = true;
            this.bodyText.ReadOnly = false;
            this.bodyText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // sendButton
            //
            this.sendButton.Location = new System.Drawing.Point(19, 407);
            this.sendButton.Name = "sendButton";
            this.sendButton.Size = new System.Drawing.Size(123, 26);
            this.sendButton.TabIndex = 17;
            this.sendButton.Enabled = false;
            this.sendButton.Text = "Отправить";
            this.sendButton.Click += new System.EventHandler(this.sendButton_Click);
            this.sendButton.UseVisualStyleBackColor = true;
            //
            // mailStatus
            //
            this.mailStatus.Location = new System.Drawing.Point(16, 449);
            this.mailStatus.Name = "mailStatus";
            this.mailStatus.Size = new System.Drawing.Size(401, 51);
            this.mailStatus.TabIndex = 18;
            this.mailStatus.AutoEllipsis = true;
            this.mailStatus.Text = "Вложение: сначала найди фильм.";
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(899, 598);
            this.Controls.Add(this.tabs);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Погода и фильмы";
            ((System.ComponentModel.ISupportInitialize)(this.smtpPort)).EndInit();
            this.mailGroup.ResumeLayout(false);
            this.mailGroup.PerformLayout();
            this.moviesTab.ResumeLayout(false);
            this.moviesTab.PerformLayout();
            this.weatherTab.ResumeLayout(false);
            this.weatherTab.PerformLayout();
            this.tabs.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage weatherTab;
        private System.Windows.Forms.TabPage moviesTab;
        private System.Windows.Forms.Label cityLabel;
        private System.Windows.Forms.TextBox cityText;
        private System.Windows.Forms.Label weatherKeyLabel;
        private System.Windows.Forms.TextBox weatherKey;
        private System.Windows.Forms.Button todayButton;
        private System.Windows.Forms.Button weekButton;
        private System.Windows.Forms.Label oneCallLabel;
        private System.Windows.Forms.TextBox weatherInfo;
        private System.Windows.Forms.Label movieLabel;
        private System.Windows.Forms.TextBox movieTitle;
        private System.Windows.Forms.Label movieKeyLabel;
        private System.Windows.Forms.TextBox movieKey;
        private System.Windows.Forms.Button movieButton;
        private System.Windows.Forms.TextBox movieInfo;
        private System.Windows.Forms.GroupBox mailGroup;
        private System.Windows.Forms.Label smtpHostLabel;
        private System.Windows.Forms.TextBox smtpHost;
        private System.Windows.Forms.Label smtpPortLabel;
        private System.Windows.Forms.NumericUpDown smtpPort;
        private System.Windows.Forms.CheckBox tlsBox;
        private System.Windows.Forms.Label fromTextLabel;
        private System.Windows.Forms.TextBox fromText;
        private System.Windows.Forms.Label loginTextLabel;
        private System.Windows.Forms.TextBox loginText;
        private System.Windows.Forms.Label passwordTextLabel;
        private System.Windows.Forms.TextBox passwordText;
        private System.Windows.Forms.Label toTextLabel;
        private System.Windows.Forms.TextBox toText;
        private System.Windows.Forms.Label subjectTextLabel;
        private System.Windows.Forms.TextBox subjectText;
        private System.Windows.Forms.Label bodyLabel;
        private System.Windows.Forms.TextBox bodyText;
        private System.Windows.Forms.Button sendButton;
        private System.Windows.Forms.Label mailStatus;
    }
}
