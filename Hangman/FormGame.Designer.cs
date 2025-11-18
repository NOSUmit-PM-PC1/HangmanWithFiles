namespace Hangman
{
    partial class FormGame
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormGame));
            this.labelSecretWord = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxLetter = new System.Windows.Forms.TextBox();
            this.buttonCheckLetter = new System.Windows.Forms.Button();
            this.pictureBoxgallows = new System.Windows.Forms.PictureBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.выбратьТемуToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuIGetTheme = new System.Windows.Forms.ToolStripMenuItem();
            this.случайнаяТемаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.результатыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripMenuItemShowScoring = new System.Windows.Forms.ToolStripMenuItem();
            this.справкаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.справкаToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.openFileDialogTheme = new System.Windows.Forms.OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxgallows)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelSecretWord
            // 
            this.labelSecretWord.AutoSize = true;
            this.labelSecretWord.Font = new System.Drawing.Font("Microsoft Sans Serif", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelSecretWord.Location = new System.Drawing.Point(86, 76);
            this.labelSecretWord.Name = "labelSecretWord";
            this.labelSecretWord.Size = new System.Drawing.Size(136, 73);
            this.labelSecretWord.TabIndex = 0;
            this.labelSecretWord.Text = "****";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(104, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Загаданное слово";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(104, 153);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Введите букву";
            // 
            // textBoxLetter
            // 
            this.textBoxLetter.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxLetter.Location = new System.Drawing.Point(107, 187);
            this.textBoxLetter.Name = "textBoxLetter";
            this.textBoxLetter.Size = new System.Drawing.Size(100, 62);
            this.textBoxLetter.TabIndex = 3;
            this.textBoxLetter.Text = "а";
            // 
            // buttonCheckLetter
            // 
            this.buttonCheckLetter.Location = new System.Drawing.Point(109, 293);
            this.buttonCheckLetter.Name = "buttonCheckLetter";
            this.buttonCheckLetter.Size = new System.Drawing.Size(265, 23);
            this.buttonCheckLetter.TabIndex = 4;
            this.buttonCheckLetter.Text = "Проверить букву";
            this.buttonCheckLetter.UseVisualStyleBackColor = true;
            this.buttonCheckLetter.Click += new System.EventHandler(this.buttonCheckLetter_Click);
            // 
            // pictureBoxgallows
            // 
            this.pictureBoxgallows.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pictureBoxgallows.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxgallows.Image")));
            this.pictureBoxgallows.Location = new System.Drawing.Point(488, 76);
            this.pictureBoxgallows.Name = "pictureBoxgallows";
            this.pictureBoxgallows.Size = new System.Drawing.Size(221, 233);
            this.pictureBoxgallows.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxgallows.TabIndex = 5;
            this.pictureBoxgallows.TabStop = false;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.выбратьТемуToolStripMenuItem,
            this.результатыToolStripMenuItem,
            this.справкаToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(775, 24);
            this.menuStrip1.TabIndex = 6;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // выбратьТемуToolStripMenuItem
            // 
            this.выбратьТемуToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuIGetTheme,
            this.случайнаяТемаToolStripMenuItem});
            this.выбратьТемуToolStripMenuItem.Name = "выбратьТемуToolStripMenuItem";
            this.выбратьТемуToolStripMenuItem.Size = new System.Drawing.Size(46, 20);
            this.выбратьТемуToolStripMenuItem.Text = "Тема";
            // 
            // toolStripMenuIGetTheme
            // 
            this.toolStripMenuIGetTheme.Name = "toolStripMenuIGetTheme";
            this.toolStripMenuIGetTheme.Size = new System.Drawing.Size(163, 22);
            this.toolStripMenuIGetTheme.Text = "Выбрать тему";
            this.toolStripMenuIGetTheme.Click += new System.EventHandler(this.toolStripMenuIGetTheme_Click);
            // 
            // случайнаяТемаToolStripMenuItem
            // 
            this.случайнаяТемаToolStripMenuItem.Name = "случайнаяТемаToolStripMenuItem";
            this.случайнаяТемаToolStripMenuItem.Size = new System.Drawing.Size(163, 22);
            this.случайнаяТемаToolStripMenuItem.Text = "Случайная тема";
            // 
            // результатыToolStripMenuItem
            // 
            this.результатыToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStripMenuItemShowScoring});
            this.результатыToolStripMenuItem.Name = "результатыToolStripMenuItem";
            this.результатыToolStripMenuItem.Size = new System.Drawing.Size(81, 20);
            this.результатыToolStripMenuItem.Text = "Результаты";
            // 
            // ToolStripMenuItemShowScoring
            // 
            this.ToolStripMenuItemShowScoring.Name = "ToolStripMenuItemShowScoring";
            this.ToolStripMenuItemShowScoring.Size = new System.Drawing.Size(227, 22);
            this.ToolStripMenuItemShowScoring.Text = "Посмотреть все результаты";
            this.ToolStripMenuItemShowScoring.Click += new System.EventHandler(this.ToolStripMenuItemShowScoring_Click);
            // 
            // справкаToolStripMenuItem
            // 
            this.справкаToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.справкаToolStripMenuItem1,
            this.toolStripMenuItemAbout});
            this.справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            this.справкаToolStripMenuItem.Size = new System.Drawing.Size(65, 20);
            this.справкаToolStripMenuItem.Text = "Справка";
            // 
            // справкаToolStripMenuItem1
            // 
            this.справкаToolStripMenuItem1.Name = "справкаToolStripMenuItem1";
            this.справкаToolStripMenuItem1.Size = new System.Drawing.Size(149, 22);
            this.справкаToolStripMenuItem1.Text = "Справка";
            // 
            // toolStripMenuItemAbout
            // 
            this.toolStripMenuItemAbout.Name = "toolStripMenuItemAbout";
            this.toolStripMenuItemAbout.Size = new System.Drawing.Size(149, 22);
            this.toolStripMenuItemAbout.Text = "О программе";
            this.toolStripMenuItemAbout.Click += new System.EventHandler(this.toolStripMenuItemAbout_Click);
            // 
            // openFileDialogTheme
            // 
            this.openFileDialogTheme.FileName = "openFileDialog1";
            // 
            // FormGame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(775, 391);
            this.Controls.Add(this.pictureBoxgallows);
            this.Controls.Add(this.buttonCheckLetter);
            this.Controls.Add(this.textBoxLetter);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.labelSecretWord);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FormGame";
            this.Text = "Висилица";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormGame_FormClosed);
            this.Load += new System.EventHandler(this.FormGame_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxgallows)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelSecretWord;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxLetter;
        private System.Windows.Forms.Button buttonCheckLetter;
        private System.Windows.Forms.PictureBox pictureBoxgallows;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem выбратьТемуToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuIGetTheme;
        private System.Windows.Forms.ToolStripMenuItem случайнаяТемаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem справкаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem справкаToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemAbout;
        private System.Windows.Forms.OpenFileDialog openFileDialogTheme;
        private System.Windows.Forms.ToolStripMenuItem результатыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemShowScoring;
    }
}

