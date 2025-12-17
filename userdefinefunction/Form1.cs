using System.DirectoryServices;

namespace userdefinefunction
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string firstname;
        string lastname;
        string username;
        string password;

        private void checkfirstname()
        {
            firstname = textBox1.Text;
            if (string.IsNullOrEmpty(firstname))
            {
                MessageBox.Show("First name cannot be empty");
                textBox1.Focus();
                return;
            }
            if (firstname.Length < 2)
            {
                MessageBox.Show("First name must be at least 2 characters long");
                textBox1.Focus();
            }
        }
        private void checklastname()
        {
            lastname = textBox5.Text;
            if (string.IsNullOrEmpty(lastname))
            {
                MessageBox.Show("Last name cannot be empty");
                textBox5.Focus();
                return;
            }
            if (lastname.Length < 2)
            {
                MessageBox.Show("Last name must be at least 2 characters long");
                textBox5.Focus();
            }
        }
        private void checkusername()
        {
            username = textBox2.Text;
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Username cannot be empty");
                textBox2.Focus();
                return;
            }
            if (username.Length < 20)
            {
                MessageBox.Show("Username must be at least 20 characters long");
                textBox2.Focus();
            }
        }
        private void checkname(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Name cannot be empty");
                return;
            }
            if (name.Length < 2)
            {
                MessageBox.Show("Name must be at least 2 characters long");
            }
        }
        private void checkpassword(TextBox Password, TextBox confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirmPassword.Text))
            {
                MessageBox.Show("Password cannot be empty");
                textBox3.Focus();
                return;
            }
            if (password.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters long");
                textBox3.Focus();

            }
            if (Password.Text != confirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match");
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //checkfirstname();
            //checklastname();
            firstname = textBox1.Text;
            lastname = textBox5.Text;
            checkname(firstname);
            checkname(lastname);
            checkusername();
            checkpassword(textBox3, textBox4);
        }
    }
}
