using System.Text;

namespace StringHandling
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnParse_Click(object sender, EventArgs e)
        {
            try
            {
                string email = txtEmail.Text;
                email = email.Trim();
                string[] emailinfo = email.Split("@");
                string emailName = emailinfo[0];
                string emailWebsite = emailinfo[1];
                MessageBox.Show("username: " + emailName + "\ndomainname: " + emailWebsite);
            }
            catch {
                MessageBox.Show("pls enter a valid Email", "error");
            }
        }

        private void btnFormat_Click(object sender, EventArgs e)
        {
            StringBuilder localInfo = new StringBuilder(txtCity.Text.Insert(txtCity.TextLength, ", ") + txtState.Text.Insert(txtState.TextLength, ", ").ToUpper() + txtZipCode.Text);
            localInfo.ToString();
            MessageBox.Show
                (
                 "city, state, Zip: " + localInfo
                );
        }
        
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}