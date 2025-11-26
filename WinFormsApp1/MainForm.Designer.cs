namespace WinFormsApp1
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            sidebar = new FlowLayoutPanel();
            panel2 = new Panel();
            button6 = new Button();
            dashmenu = new PictureBox();
            button1 = new Button();
            Notecontainer = new Panel();
            button3 = new Button();
            AddNoteButton = new Button();
            SettingsContainer = new Panel();
            FormatBTN = new Button();
            button4 = new Button();
            button5 = new Button();
            SidebarTime = new System.Windows.Forms.Timer(components);
            HomePanel = new Panel();
            cmbCategory = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            SearchTXT = new TextBox();
            NoteTimer = new System.Windows.Forms.Timer(components);
            SettingsTimer = new System.Windows.Forms.Timer(components);
            sidebar.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dashmenu).BeginInit();
            Notecontainer.SuspendLayout();
            SettingsContainer.SuspendLayout();
            HomePanel.SuspendLayout();
            SuspendLayout();
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // sidebar
            // 
            sidebar.BackColor = Color.LightSteelBlue;
            sidebar.BackgroundImage = Properties.Resources.unnamed;
            sidebar.Controls.Add(panel2);
            sidebar.Controls.Add(button1);
            sidebar.Controls.Add(Notecontainer);
            sidebar.Controls.Add(SettingsContainer);
            sidebar.Controls.Add(button5);
            sidebar.Dock = DockStyle.Left;
            sidebar.Location = new Point(0, 0);
            sidebar.MaximumSize = new Size(212, 495);
            sidebar.MinimumSize = new Size(65, 495);
            sidebar.Name = "sidebar";
            sidebar.Size = new Size(212, 495);
            sidebar.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.AutoScroll = true;
            panel2.BackgroundImage = Properties.Resources.unnamed1;
            panel2.Controls.Add(button6);
            panel2.Controls.Add(dashmenu);
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(209, 97);
            panel2.TabIndex = 0;
            // 
            // button6
            // 
            button6.BackColor = Color.Transparent;
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button6.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button6.ForeColor = SystemColors.ButtonHighlight;
            button6.Location = new Point(60, 9);
            button6.Name = "button6";
            button6.Size = new Size(136, 85);
            button6.TabIndex = 10;
            button6.TabStop = false;
            button6.UseVisualStyleBackColor = false;
            // 
            // dashmenu
            // 
            dashmenu.BackColor = SystemColors.Desktop;
            dashmenu.BackgroundImage = Properties.Resources.unnamed1;
            dashmenu.Cursor = Cursors.Hand;
            dashmenu.Image = (Image)resources.GetObject("dashmenu.Image");
            dashmenu.Location = new Point(3, 18);
            dashmenu.Name = "dashmenu";
            dashmenu.Size = new Size(51, 61);
            dashmenu.SizeMode = PictureBoxSizeMode.Zoom;
            dashmenu.TabIndex = 9;
            dashmenu.TabStop = false;
            dashmenu.Click += dashmenu_Click_1;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.InactiveCaption;
            button1.BackgroundImage = Properties.Resources.unnamed1;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(3, 106);
            button1.Name = "button1";
            button1.Size = new Size(209, 52);
            button1.TabIndex = 2;
            button1.Text = "          Home";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Notecontainer
            // 
            Notecontainer.BackgroundImage = Properties.Resources.unnamed1;
            Notecontainer.Controls.Add(button3);
            Notecontainer.Controls.Add(AddNoteButton);
            Notecontainer.Location = new Point(3, 164);
            Notecontainer.MaximumSize = new Size(209, 102);
            Notecontainer.MinimumSize = new Size(209, 50);
            Notecontainer.Name = "Notecontainer";
            Notecontainer.Size = new Size(209, 54);
            Notecontainer.TabIndex = 5;
            // 
            // button3
            // 
            button3.BackgroundImage = Properties.Resources.unnamed1;
            button3.FlatStyle = FlatStyle.Popup;
            button3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.ForeColor = SystemColors.ButtonHighlight;
            button3.Image = Properties.Resources.writing;
            button3.ImageAlign = ContentAlignment.MiddleLeft;
            button3.Location = new Point(0, 3);
            button3.MinimumSize = new Size(209, 52);
            button3.Name = "button3";
            button3.Size = new Size(209, 52);
            button3.TabIndex = 4;
            button3.Text = "          Note";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // AddNoteButton
            // 
            AddNoteButton.BackgroundImage = Properties.Resources.unnamed1;
            AddNoteButton.FlatStyle = FlatStyle.Popup;
            AddNoteButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AddNoteButton.ForeColor = SystemColors.ButtonHighlight;
            AddNoteButton.Image = Properties.Resources.writing;
            AddNoteButton.ImageAlign = ContentAlignment.MiddleLeft;
            AddNoteButton.Location = new Point(27, 56);
            AddNoteButton.Name = "AddNoteButton";
            AddNoteButton.Size = new Size(172, 44);
            AddNoteButton.TabIndex = 5;
            AddNoteButton.Text = "         Add";
            AddNoteButton.UseVisualStyleBackColor = true;
            AddNoteButton.Click += button2_Click;
            // 
            // SettingsContainer
            // 
            SettingsContainer.BackgroundImage = Properties.Resources.unnamed1;
            SettingsContainer.Controls.Add(FormatBTN);
            SettingsContainer.Controls.Add(button4);
            SettingsContainer.Location = new Point(3, 224);
            SettingsContainer.MaximumSize = new Size(209, 102);
            SettingsContainer.MinimumSize = new Size(209, 50);
            SettingsContainer.Name = "SettingsContainer";
            SettingsContainer.Size = new Size(209, 51);
            SettingsContainer.TabIndex = 7;
            // 
            // FormatBTN
            // 
            FormatBTN.BackgroundImage = Properties.Resources.unnamed1;
            FormatBTN.FlatStyle = FlatStyle.Popup;
            FormatBTN.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormatBTN.ForeColor = SystemColors.ButtonHighlight;
            FormatBTN.Image = Properties.Resources.writing;
            FormatBTN.ImageAlign = ContentAlignment.MiddleLeft;
            FormatBTN.Location = new Point(27, 54);
            FormatBTN.Name = "FormatBTN";
            FormatBTN.Size = new Size(172, 44);
            FormatBTN.TabIndex = 5;
            FormatBTN.Text = "         Format";
            FormatBTN.UseVisualStyleBackColor = true;
            FormatBTN.Click += FormatBTN_Click;
            // 
            // button4
            // 
            button4.BackgroundImage = Properties.Resources.unnamed1;
            button4.FlatStyle = FlatStyle.Popup;
            button4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button4.ForeColor = SystemColors.ButtonHighlight;
            button4.Image = Properties.Resources.work;
            button4.ImageAlign = ContentAlignment.MiddleLeft;
            button4.Location = new Point(2, -2);
            button4.Name = "button4";
            button4.Size = new Size(209, 52);
            button4.TabIndex = 5;
            button4.Text = "             Settings";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackgroundImage = Properties.Resources.unnamed1;
            button5.FlatStyle = FlatStyle.Popup;
            button5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button5.ForeColor = SystemColors.ButtonHighlight;
            button5.Image = Properties.Resources.logout;
            button5.ImageAlign = ContentAlignment.MiddleLeft;
            button5.Location = new Point(3, 281);
            button5.Name = "button5";
            button5.Size = new Size(209, 61);
            button5.TabIndex = 6;
            button5.Text = "           Logout";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // SidebarTime
            // 
            SidebarTime.Tick += SidebarTime_Tick;
            // 
            // HomePanel
            // 
            HomePanel.BackColor = Color.SteelBlue;
            HomePanel.BackgroundImage = Properties.Resources.unnamed11;
            HomePanel.Controls.Add(cmbCategory);
            HomePanel.Controls.Add(label3);
            HomePanel.Controls.Add(label2);
            HomePanel.Controls.Add(SearchTXT);
            HomePanel.Location = new Point(212, 0);
            HomePanel.MaximumSize = new Size(586, 480);
            HomePanel.MinimumSize = new Size(586, 410);
            HomePanel.Name = "HomePanel";
            HomePanel.Size = new Size(586, 480);
            HomePanel.TabIndex = 11;
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(259, 31);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(239, 28);
            cmbCategory.TabIndex = 15;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Image = Properties.Resources.unnamed1;
            label3.Location = new Point(3, 4);
            label3.Name = "label3";
            label3.Size = new Size(69, 25);
            label3.TabIndex = 14;
            label3.Text = "Search";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Image = Properties.Resources.unnamed1;
            label2.Location = new Point(220, 2);
            label2.Name = "label2";
            label2.Size = new Size(90, 25);
            label2.TabIndex = 13;
            label2.Text = "Category";
            // 
            // SearchTXT
            // 
            SearchTXT.Location = new Point(44, 33);
            SearchTXT.Name = "SearchTXT";
            SearchTXT.Size = new Size(156, 27);
            SearchTXT.TabIndex = 0;
            SearchTXT.TextChanged += SearchTXT_TextChanged;
            // 
            // NoteTimer
            // 
            NoteTimer.Interval = 10;
            NoteTimer.Tick += NoteTimer_Tick;
            // 
            // SettingsTimer
            // 
            SettingsTimer.Tick += SettingsTimer_Tick;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.CadetBlue;
            BackgroundImage = Properties.Resources.unnamed;
            ClientSize = new Size(800, 490);
            Controls.Add(HomePanel);
            Controls.Add(sidebar);
            MaximizeBox = false;
            MaximumSize = new Size(818, 537);
            MinimizeBox = false;
            MinimumSize = new Size(818, 537);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            FormClosed += MainForm_FormClosed;
            Load += MainForm_Load;
            sidebar.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dashmenu).EndInit();
            Notecontainer.ResumeLayout(false);
            SettingsContainer.ResumeLayout(false);
            HomePanel.ResumeLayout(false);
            HomePanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private FlowLayoutPanel sidebar;
        private Button button1;
        private Panel panel2;
        private Button button3;
        private Button button4;
        private Button button5;
        private PictureBox dashmenu;
        private System.Windows.Forms.Timer SidebarTime;
        private Button button6;
        private Panel HomePanel;
        private Panel Notecontainer;
        private Button AddNoteButton;
        private System.Windows.Forms.Timer NoteTimer;
        private Label label2;
        private Panel SettingsContainer;
        private Button FormatBTN;
        private System.Windows.Forms.Timer SettingsTimer;
        private TextBox SearchTXT;
        private Label label3;
        private ComboBox cmbCategory;
    }
}