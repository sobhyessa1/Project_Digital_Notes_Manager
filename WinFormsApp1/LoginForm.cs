using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginBTN_Click(object sender, EventArgs e)
        {
            string username = UsernameTXT.Text;
            string password = PasswordTXT.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter Username and Password",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (var context = new DigitalNoteManagerContext())
            {
                var checkUser = context.Users
                                       .FirstOrDefault(u => u.Username == username && u.Password == password);

                if (checkUser == null)
                {
                    MessageBox.Show("User not found!\nPlease enter valid Username and Password",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show($"Login Successful! Welcome {checkUser.Username}",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    MainForm main = new MainForm(checkUser);
                    main.Show();
                    this.Hide();
                }
            }
        }
    }
}
