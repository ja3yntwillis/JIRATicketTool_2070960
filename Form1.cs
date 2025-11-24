using JIRATicketTool_2070960.Codes;
using System.Configuration;
using static System.Net.WebRequestMethods;

namespace JIRATicketTool_2070960
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.BackColor = Color.White;
            this.Size = new Size(500, 400);
            this.MinimumSize = new Size(500, 400);
            this.MaximumSize = new Size(500, 400);
            // Allow minimize and dragging
            this.MinimizeBox = true;
            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.textBox1.Text = ConfigurationManager.AppSettings["username"];
            this.textBox2.Text = ConfigurationManager.AppSettings["password "];
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = "https://github.com/ja3yntwillis/JIRATicketTool_2070960",
                UseShellExecute = true
            });
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            var username = textBox1.Text;
            var password = textBox2.Text;
            MessageBox.Show("Jira Tickets are in Creation.. Please wait , we will inform again");
            var a = await JIRA.CreateJiraSubTask(username, password);
            if (a == true)
            {
                MessageBox.Show("Jira Tickets are created");
            }

        }
    }
    // Remove WndProc override to allow dragging
}
