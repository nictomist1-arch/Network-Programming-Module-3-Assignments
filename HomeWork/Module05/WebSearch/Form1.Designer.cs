namespace WebSearch
{
    partial class Form1
    {
        private void InitializeComponent()
        {
            this.tabs = new System.Windows.Forms.TabControl();
            this.textTab = new System.Windows.Forms.TabPage();
            this.imageTab = new System.Windows.Forms.TabPage();
            this.textLabel = new System.Windows.Forms.Label();
            this.textQuery = new System.Windows.Forms.TextBox();
            this.textSearchButton = new System.Windows.Forms.Button();
            this.wikiBox = new System.Windows.Forms.CheckBox();
            this.stackBox = new System.Windows.Forms.CheckBox();
            this.textResults = new System.Windows.Forms.ListView();
            this.textDetails = new System.Windows.Forms.TextBox();
            this.textStatus = new System.Windows.Forms.Label();
            this.imageLabel = new System.Windows.Forms.Label();
            this.imageQuery = new System.Windows.Forms.TextBox();
            this.imageSearchButton = new System.Windows.Forms.Button();
            this.commonsBox = new System.Windows.Forms.CheckBox();
            this.openverseBox = new System.Windows.Forms.CheckBox();
            this.imageResults = new System.Windows.Forms.FlowLayoutPanel();
            this.imageStatus = new System.Windows.Forms.Label();
            this.tabs.SuspendLayout();
            this.textTab.SuspendLayout();
            this.imageTab.SuspendLayout();
            this.SuspendLayout();
            //
            // tabs
            //
            this.tabs.Controls.Add(this.textTab);
            this.tabs.Controls.Add(this.imageTab);
            this.tabs.Location = new System.Drawing.Point(12, 12);
            this.tabs.Name = "tabs";
            this.tabs.Size = new System.Drawing.Size(798, 532);
            this.tabs.TabIndex = 0;
            this.tabs.SelectedIndex = 0;
            //
            // textTab
            //
            this.textTab.Controls.Add(this.textLabel);
            this.textTab.Controls.Add(this.textQuery);
            this.textTab.Controls.Add(this.textSearchButton);
            this.textTab.Controls.Add(this.wikiBox);
            this.textTab.Controls.Add(this.stackBox);
            this.textTab.Controls.Add(this.textResults);
            this.textTab.Controls.Add(this.textDetails);
            this.textTab.Controls.Add(this.textStatus);
            this.textTab.Location = new System.Drawing.Point(4, 22);
            this.textTab.Name = "textTab";
            this.textTab.Size = new System.Drawing.Size(790, 506);
            this.textTab.TabIndex = 0;
            this.textTab.Text = "Текст";
            this.textTab.UseVisualStyleBackColor = true;
            //
            // imageTab
            //
            this.imageTab.Controls.Add(this.imageLabel);
            this.imageTab.Controls.Add(this.imageQuery);
            this.imageTab.Controls.Add(this.imageSearchButton);
            this.imageTab.Controls.Add(this.commonsBox);
            this.imageTab.Controls.Add(this.openverseBox);
            this.imageTab.Controls.Add(this.imageResults);
            this.imageTab.Controls.Add(this.imageStatus);
            this.imageTab.Location = new System.Drawing.Point(4, 22);
            this.imageTab.Name = "imageTab";
            this.imageTab.Size = new System.Drawing.Size(790, 506);
            this.imageTab.TabIndex = 1;
            this.imageTab.Text = "Картинки";
            this.imageTab.UseVisualStyleBackColor = true;
            //
            // textLabel
            //
            this.textLabel.Location = new System.Drawing.Point(17, 24);
            this.textLabel.Name = "textLabel";
            this.textLabel.Size = new System.Drawing.Size(55, 16);
            this.textLabel.TabIndex = 0;
            this.textLabel.AutoSize = true;
            this.textLabel.Text = "Запрос";
            //
            // textQuery
            //
            this.textQuery.Location = new System.Drawing.Point(84, 19);
            this.textQuery.Name = "textQuery";
            this.textQuery.Size = new System.Drawing.Size(359, 20);
            this.textQuery.TabIndex = 1;
            this.textQuery.MaxLength = 180;
            this.textQuery.Text = "Visual Studio";
            //
            // textSearchButton
            //
            this.textSearchButton.Location = new System.Drawing.Point(460, 23);
            this.textSearchButton.Name = "textSearchButton";
            this.textSearchButton.Size = new System.Drawing.Size(106, 26);
            this.textSearchButton.TabIndex = 2;
            this.textSearchButton.Enabled = true;
            this.textSearchButton.Text = "Найти";
            this.textSearchButton.Click += new System.EventHandler(this.textSearchButton_Click);
            this.textSearchButton.UseVisualStyleBackColor = true;
            //
            // wikiBox
            //
            this.wikiBox.Location = new System.Drawing.Point(18, 59);
            this.wikiBox.Name = "wikiBox";
            this.wikiBox.Size = new System.Drawing.Size(126, 22);
            this.wikiBox.TabIndex = 3;
            this.wikiBox.AutoSize = true;
            this.wikiBox.Checked = true;
            this.wikiBox.Text = "Википедия";
            this.wikiBox.UseVisualStyleBackColor = true;
            //
            // stackBox
            //
            this.stackBox.Location = new System.Drawing.Point(159, 63);
            this.stackBox.Name = "stackBox";
            this.stackBox.Size = new System.Drawing.Size(130, 22);
            this.stackBox.TabIndex = 4;
            this.stackBox.AutoSize = true;
            this.stackBox.Checked = true;
            this.stackBox.Text = "Stack Overflow";
            this.stackBox.UseVisualStyleBackColor = true;
            //
            // textResults
            //
            this.textResults.Location = new System.Drawing.Point(15, 99);
            this.textResults.Name = "textResults";
            this.textResults.Size = new System.Drawing.Size(758, 239);
            this.textResults.TabIndex = 5;
            this.textResults.View = System.Windows.Forms.View.Details;
            this.textResults.FullRowSelect = true;
            this.textResults.HideSelection = false;
            this.textResults.MultiSelect = false;
            this.textResults.Columns.Add("Источник", 155);
            this.textResults.Columns.Add("Результат", 580);
            this.textResults.SelectedIndexChanged += new System.EventHandler(this.textResults_SelectedIndexChanged);
            this.textResults.DoubleClick += new System.EventHandler(this.textResults_DoubleClick);
            //
            // textDetails
            //
            this.textDetails.Location = new System.Drawing.Point(20, 351);
            this.textDetails.Name = "textDetails";
            this.textDetails.Size = new System.Drawing.Size(752, 98);
            this.textDetails.TabIndex = 6;
            this.textDetails.Multiline = true;
            this.textDetails.ReadOnly = true;
            this.textDetails.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // textStatus
            //
            this.textStatus.Location = new System.Drawing.Point(17, 457);
            this.textStatus.Name = "textStatus";
            this.textStatus.Size = new System.Drawing.Size(754, 39);
            this.textStatus.TabIndex = 7;
            this.textStatus.AutoEllipsis = true;
            //
            // imageLabel
            //
            this.imageLabel.Location = new System.Drawing.Point(16, 25);
            this.imageLabel.Name = "imageLabel";
            this.imageLabel.Size = new System.Drawing.Size(55, 16);
            this.imageLabel.TabIndex = 0;
            this.imageLabel.AutoSize = true;
            this.imageLabel.Text = "Запрос";
            //
            // imageQuery
            //
            this.imageQuery.Location = new System.Drawing.Point(81, 21);
            this.imageQuery.Name = "imageQuery";
            this.imageQuery.Size = new System.Drawing.Size(351, 20);
            this.imageQuery.TabIndex = 1;
            this.imageQuery.MaxLength = 180;
            this.imageQuery.Text = "mountain";
            //
            // imageSearchButton
            //
            this.imageSearchButton.Location = new System.Drawing.Point(450, 16);
            this.imageSearchButton.Name = "imageSearchButton";
            this.imageSearchButton.Size = new System.Drawing.Size(132, 26);
            this.imageSearchButton.TabIndex = 2;
            this.imageSearchButton.Enabled = true;
            this.imageSearchButton.Text = "Найти картинки";
            this.imageSearchButton.Click += new System.EventHandler(this.imageSearchButton_Click);
            this.imageSearchButton.UseVisualStyleBackColor = true;
            //
            // commonsBox
            //
            this.commonsBox.Location = new System.Drawing.Point(20, 60);
            this.commonsBox.Name = "commonsBox";
            this.commonsBox.Size = new System.Drawing.Size(148, 22);
            this.commonsBox.TabIndex = 3;
            this.commonsBox.AutoSize = true;
            this.commonsBox.Checked = true;
            this.commonsBox.Text = "Wikimedia Commons";
            this.commonsBox.UseVisualStyleBackColor = true;
            //
            // openverseBox
            //
            this.openverseBox.Location = new System.Drawing.Point(192, 65);
            this.openverseBox.Name = "openverseBox";
            this.openverseBox.Size = new System.Drawing.Size(110, 22);
            this.openverseBox.TabIndex = 4;
            this.openverseBox.AutoSize = true;
            this.openverseBox.Checked = true;
            this.openverseBox.Text = "Openverse";
            this.openverseBox.UseVisualStyleBackColor = true;
            //
            // imageResults
            //
            this.imageResults.Location = new System.Drawing.Point(15, 100);
            this.imageResults.Name = "imageResults";
            this.imageResults.Size = new System.Drawing.Size(757, 353);
            this.imageResults.TabIndex = 5;
            this.imageResults.AutoScroll = true;
            this.imageResults.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            //
            // imageStatus
            //
            this.imageStatus.Location = new System.Drawing.Point(17, 462);
            this.imageStatus.Name = "imageStatus";
            this.imageStatus.Size = new System.Drawing.Size(753, 35);
            this.imageStatus.TabIndex = 6;
            this.imageStatus.AutoEllipsis = true;
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(822, 556);
            this.Controls.Add(this.tabs);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Поиск в интернете";
            this.imageTab.ResumeLayout(false);
            this.imageTab.PerformLayout();
            this.textTab.ResumeLayout(false);
            this.textTab.PerformLayout();
            this.tabs.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage textTab;
        private System.Windows.Forms.TabPage imageTab;
        private System.Windows.Forms.Label textLabel;
        private System.Windows.Forms.TextBox textQuery;
        private System.Windows.Forms.Button textSearchButton;
        private System.Windows.Forms.CheckBox wikiBox;
        private System.Windows.Forms.CheckBox stackBox;
        private System.Windows.Forms.ListView textResults;
        private System.Windows.Forms.TextBox textDetails;
        private System.Windows.Forms.Label textStatus;
        private System.Windows.Forms.Label imageLabel;
        private System.Windows.Forms.TextBox imageQuery;
        private System.Windows.Forms.Button imageSearchButton;
        private System.Windows.Forms.CheckBox commonsBox;
        private System.Windows.Forms.CheckBox openverseBox;
        private System.Windows.Forms.FlowLayoutPanel imageResults;
        private System.Windows.Forms.Label imageStatus;
    }
}
