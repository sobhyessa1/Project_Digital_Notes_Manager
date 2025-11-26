namespace WinFormsApp1
{
    partial class AddNoteForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            TitleTXT = new TextBox();
            Category = new ComboBox();
            SaveBTN = new Button();
            label2 = new Label();
            groupBox1 = new GroupBox();
            btnLoadFromFile = new Button();
            btnSaveToFile = new Button();
            ContentTXT = new RichTextBox();
            DeleteBTN = new Button();
            label4 = new Label();
            ReminderDate = new DateTimePicker();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Desktop;
            label1.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(5, 18);
            label1.Name = "label1";
            label1.Size = new Size(49, 25);
            label1.TabIndex = 0;
            label1.Text = "Title";
            // 
            // TitleTXT
            // 
            TitleTXT.ForeColor = SystemColors.Desktop;
            TitleTXT.Location = new Point(152, 14);
            TitleTXT.Name = "TitleTXT";
            TitleTXT.Size = new Size(125, 27);
            TitleTXT.TabIndex = 1;
            // 
            // Category
            // 
            Category.BackColor = SystemColors.InactiveCaption;
            Category.ForeColor = SystemColors.Desktop;
            Category.FormattingEnabled = true;
            Category.Location = new Point(457, 17);
            Category.Name = "Category";
            Category.Size = new Size(124, 28);
            Category.TabIndex = 2;
            // 
            // SaveBTN
            // 
            SaveBTN.FlatStyle = FlatStyle.Flat;
            SaveBTN.Font = new Font("Segoe UI", 11F, FontStyle.Italic);
            SaveBTN.ForeColor = SystemColors.Desktop;
            SaveBTN.Image = Properties.Resources.unnamed;
            SaveBTN.Location = new Point(412, 26);
            SaveBTN.Name = "SaveBTN";
            SaveBTN.Size = new Size(120, 40);
            SaveBTN.TabIndex = 3;
            SaveBTN.Text = "Save";
            SaveBTN.UseVisualStyleBackColor = true;
            SaveBTN.Click += SaveBTN_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.Desktop;
            label2.FlatStyle = FlatStyle.Popup;
            label2.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(308, 17);
            label2.Name = "label2";
            label2.Size = new Size(91, 25);
            label2.TabIndex = 4;
            label2.Text = "Category";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ActiveCaption;
            groupBox1.Controls.Add(btnLoadFromFile);
            groupBox1.Controls.Add(btnSaveToFile);
            groupBox1.Controls.Add(ContentTXT);
            groupBox1.Controls.Add(DeleteBTN);
            groupBox1.Controls.Add(SaveBTN);
            groupBox1.FlatStyle = FlatStyle.Flat;
            groupBox1.Location = new Point(12, 105);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(540, 290);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Content";
            // 
            // btnLoadFromFile
            // 
            btnLoadFromFile.FlatStyle = FlatStyle.Flat;
            btnLoadFromFile.Font = new Font("Segoe UI", 11F, FontStyle.Italic);
            btnLoadFromFile.ForeColor = SystemColors.Desktop;
            btnLoadFromFile.Image = Properties.Resources.unnamed;
            btnLoadFromFile.Location = new Point(412, 216);
            btnLoadFromFile.Name = "btnLoadFromFile";
            btnLoadFromFile.Size = new Size(120, 40);
            btnLoadFromFile.TabIndex = 12;
            btnLoadFromFile.Text = "Load From File";
            btnLoadFromFile.UseVisualStyleBackColor = true;
            btnLoadFromFile.Click += btnLoadFromFile_Click;
            // 
            // btnSaveToFile
            // 
            btnSaveToFile.FlatStyle = FlatStyle.Flat;
            btnSaveToFile.Font = new Font("Segoe UI", 11F, FontStyle.Italic);
            btnSaveToFile.ForeColor = SystemColors.Desktop;
            btnSaveToFile.Image = Properties.Resources.unnamed;
            btnSaveToFile.Location = new Point(412, 149);
            btnSaveToFile.Name = "btnSaveToFile";
            btnSaveToFile.Size = new Size(120, 40);
            btnSaveToFile.TabIndex = 11;
            btnSaveToFile.Text = "Save To File";
            btnSaveToFile.UseVisualStyleBackColor = true;
            btnSaveToFile.Click += btnSaveToFile_Click;
            // 
            // ContentTXT
            // 
            ContentTXT.Location = new Point(6, 26);
            ContentTXT.MaximumSize = new Size(381, 209);
            ContentTXT.MinimumSize = new Size(381, 209);
            ContentTXT.Name = "ContentTXT";
            ContentTXT.Size = new Size(381, 209);
            ContentTXT.TabIndex = 10;
            ContentTXT.Text = "";
            // 
            // DeleteBTN
            // 
            DeleteBTN.FlatStyle = FlatStyle.Flat;
            DeleteBTN.Font = new Font("Segoe UI", 11F, FontStyle.Italic);
            DeleteBTN.ForeColor = SystemColors.Desktop;
            DeleteBTN.Image = Properties.Resources.unnamed;
            DeleteBTN.Location = new Point(412, 82);
            DeleteBTN.Name = "DeleteBTN";
            DeleteBTN.Size = new Size(122, 40);
            DeleteBTN.TabIndex = 10;
            DeleteBTN.Text = "Delete";
            DeleteBTN.UseVisualStyleBackColor = true;
            DeleteBTN.Click += DeleteBTN_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.Desktop;
            label4.FlatStyle = FlatStyle.Flat;
            label4.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(2, 65);
            label4.Name = "label4";
            label4.Size = new Size(135, 25);
            label4.TabIndex = 8;
            label4.Text = "ReminderDate";
            // 
            // ReminderDate
            // 
            ReminderDate.Location = new Point(150, 63);
            ReminderDate.Name = "ReminderDate";
            ReminderDate.Size = new Size(301, 27);
            ReminderDate.TabIndex = 9;
            // 
            // AddNoteForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.unnamed;
            ClientSize = new Size(586, 451);
            Controls.Add(ReminderDate);
            Controls.Add(label4);
            Controls.Add(groupBox1);
            Controls.Add(label2);
            Controls.Add(Category);
            Controls.Add(TitleTXT);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MaximumSize = new Size(586, 451);
            MinimizeBox = false;
            MinimumSize = new Size(586, 451);
            Name = "AddNoteForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AddNoteForm";
            Load += AddNoteForm_Load;
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox TitleTXT;
        private ComboBox Category;
        private Button SaveBTN;
        private Label label2;
        private GroupBox groupBox1;
        private Label label4;
        private DateTimePicker ReminderDate;
        private Button DeleteBTN;
        private RichTextBox ContentTXT;
        private Button btnLoadFromFile;
        private Button btnSaveToFile;
    }
}