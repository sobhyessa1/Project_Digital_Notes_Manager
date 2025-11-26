namespace WinFormsApp1
{
    partial class FormatSettingsForm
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
            cmbFonts = new ComboBox();
            nudFontSize = new NumericUpDown();
            btnColor = new Button();
            btnApply = new Button();
            colorDialog1 = new ColorDialog();
            btnCancel = new Button();
            cmbStyle = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            chkUnderline = new CheckBox();
            chkStrikeout = new CheckBox();
            lblSample = new Label();
            ((System.ComponentModel.ISupportInitialize)nudFontSize).BeginInit();
            SuspendLayout();
            // 
            // cmbFonts
            // 
            cmbFonts.FormattingEnabled = true;
            cmbFonts.Location = new Point(12, 65);
            cmbFonts.Name = "cmbFonts";
            cmbFonts.Size = new Size(151, 28);
            cmbFonts.TabIndex = 0;
            // 
            // nudFontSize
            // 
            nudFontSize.Location = new Point(414, 65);
            nudFontSize.Name = "nudFontSize";
            nudFontSize.Size = new Size(150, 27);
            nudFontSize.TabIndex = 1;
            // 
            // btnColor
            // 
            btnColor.Location = new Point(431, 137);
            btnColor.Name = "btnColor";
            btnColor.Size = new Size(133, 30);
            btnColor.TabIndex = 2;
            btnColor.Text = "Color";
            btnColor.UseVisualStyleBackColor = true;
            btnColor.Click += btnColor_Click;
            // 
            // btnApply
            // 
            btnApply.Location = new Point(431, 196);
            btnApply.Name = "btnApply";
            btnApply.Size = new Size(133, 33);
            btnApply.TabIndex = 3;
            btnApply.Text = "Apply";
            btnApply.UseVisualStyleBackColor = true;
            btnApply.Click += btnApply_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(431, 262);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(133, 30);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // cmbStyle
            // 
            cmbStyle.FormattingEnabled = true;
            cmbStyle.Location = new Point(203, 65);
            cmbStyle.Name = "cmbStyle";
            cmbStyle.Size = new Size(151, 28);
            cmbStyle.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Image = Properties.Resources.unnamed1;
            label1.Location = new Point(203, 42);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 6;
            label1.Text = "Font Style";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Image = Properties.Resources.unnamed1;
            label2.Location = new Point(414, 42);
            label2.Name = "label2";
            label2.Size = new Size(36, 20);
            label2.TabIndex = 7;
            label2.Text = "Size";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Image = Properties.Resources.unnamed1;
            label3.Location = new Point(12, 42);
            label3.Name = "label3";
            label3.Size = new Size(40, 20);
            label3.TabIndex = 8;
            label3.Text = "Font";
            // 
            // chkUnderline
            // 
            chkUnderline.AutoSize = true;
            chkUnderline.Location = new Point(12, 262);
            chkUnderline.Name = "chkUnderline";
            chkUnderline.Size = new Size(95, 24);
            chkUnderline.TabIndex = 9;
            chkUnderline.Text = "Underline";
            chkUnderline.UseVisualStyleBackColor = true;
            // 
            // chkStrikeout
            // 
            chkStrikeout.AutoSize = true;
            chkStrikeout.Location = new Point(12, 310);
            chkStrikeout.Name = "chkStrikeout";
            chkStrikeout.Size = new Size(90, 24);
            chkStrikeout.TabIndex = 10;
            chkStrikeout.Text = "Strikeout";
            chkStrikeout.UseVisualStyleBackColor = true;
            // 
            // lblSample
            // 
            lblSample.AutoSize = true;
            lblSample.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSample.Location = new Point(265, 282);
            lblSample.Name = "lblSample";
            lblSample.Size = new Size(71, 25);
            lblSample.TabIndex = 11;
            lblSample.Text = "Sample";
            // 
            // FormatSettingsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.unnamed;
            ClientSize = new Size(636, 448);
            Controls.Add(lblSample);
            Controls.Add(chkStrikeout);
            Controls.Add(chkUnderline);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbStyle);
            Controls.Add(btnCancel);
            Controls.Add(btnApply);
            Controls.Add(btnColor);
            Controls.Add(nudFontSize);
            Controls.Add(cmbFonts);
            Name = "FormatSettingsForm";
            Text = "FormatSettingsForm";
            ((System.ComponentModel.ISupportInitialize)nudFontSize).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbFonts;
        private NumericUpDown nudFontSize;
        private Button btnColor;
        private Button btnApply;
        private ColorDialog colorDialog1;
        private Button btnCancel;
        private ComboBox cmbStyle;
        private Label label1;
        private Label label2;
        private Label label3;
        private CheckBox chkUnderline;
        private CheckBox chkStrikeout;
        private Label lblSample;
    }
}