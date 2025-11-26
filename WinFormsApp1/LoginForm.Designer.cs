namespace WinFormsApp1
{
    partial class LoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            label1 = new Label();
            label2 = new Label();
            UsernameTXT = new TextBox();
            PasswordTXT = new TextBox();
            LoginBTN = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Font = new Font("Trebuchet MS", 16.2F, FontStyle.Italic);
            label1.Location = new Point(183, 235);
            label1.Name = "label1";
            label1.Size = new Size(139, 36);
            label1.TabIndex = 0;
            label1.Text = "Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Trebuchet MS", 16.2F, FontStyle.Italic);
            label2.Location = new Point(188, 303);
            label2.Name = "label2";
            label2.Size = new Size(131, 36);
            label2.TabIndex = 1;
            label2.Text = "Password";
            // 
            // UsernameTXT
            // 
            UsernameTXT.Location = new Point(322, 244);
            UsernameTXT.Name = "UsernameTXT";
            UsernameTXT.Size = new Size(295, 27);
            UsernameTXT.TabIndex = 2;
            // 
            // PasswordTXT
            // 
            PasswordTXT.Font = new Font("Trebuchet MS", 16.2F, FontStyle.Italic);
            PasswordTXT.Location = new Point(323, 303);
            PasswordTXT.Name = "PasswordTXT";
            PasswordTXT.PasswordChar = '*';
            PasswordTXT.Size = new Size(288, 39);
            PasswordTXT.TabIndex = 3;
            // 
            // LoginBTN
            // 
            LoginBTN.Font = new Font("Stencil", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            LoginBTN.ForeColor = SystemColors.ActiveCaption;
            LoginBTN.Location = new Point(310, 388);
            LoginBTN.Name = "LoginBTN";
            LoginBTN.Size = new Size(167, 50);
            LoginBTN.TabIndex = 4;
            LoginBTN.Text = "Login";
            LoginBTN.UseVisualStyleBackColor = true;
            LoginBTN.Click += LoginBTN_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 490);
            Controls.Add(LoginBTN);
            Controls.Add(PasswordTXT);
            Controls.Add(UsernameTXT);
            Controls.Add(label2);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MaximumSize = new Size(818, 537);
            MinimumSize = new Size(818, 537);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LoginForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox UsernameTXT;
        private TextBox PasswordTXT;
        private Button LoginBTN;
    }
}