namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        
        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop(); 
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide(); 
        }

    }
}
