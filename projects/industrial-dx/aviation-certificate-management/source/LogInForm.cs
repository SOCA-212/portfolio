using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace AMOEM
{
    public partial class LogInForm : Form
    {
        public LogInForm()
        {
            InitializeComponent();
        }

        private string username;
        private string password;

        DataSet GetData(string s)
        {
            DataSet data = new DataSet();

            string query = s;
            using (SqlConnection connection = new SqlConnection(ConnectionString.connectionstring))
            {
                connection.Open();

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                adapter.Fill(data);
                connection.Close();
            }
            return data;
        }

        private bool IsServerConnected()
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString.connectionstring))
            {
                try
                {
                    connection.Open();
                    return true;
                }
                catch (SqlException)
                {
                    return false;
                }
            }
            
        }

        private void UserNameTextBox_Click(object sender, EventArgs e)
        {
            if (UserNameTextBox.Text == "username")
            {
                UserNameTextBox.Text = "";
            }

        }

        private void UserNameTextBox_Leave(object sender, EventArgs e)
        {
            if (UserNameTextBox.Text == "")
            {
                UserNameTextBox.Text = "username";
            }
        }

        private void UserNameTextBox_TextChanged(object sender, EventArgs e)
        {
            username = UserNameTextBox.Text;
            UserName.UserNameString = username;
        }

        private void UserNameTextBox_Enter(object sender, EventArgs e)
        {
            username = UserNameTextBox.Text;
            UserName.UserNameString = username;
        }

        //
        private void PasswordTextBox_Click(object sender, EventArgs e)
        {
            if (PasswordTextBox.Text == "password")
            {
                PasswordTextBox.Text = "";
            }

        }

        private void PasswordTextBox_Leave(object sender, EventArgs e)
        {
            if (PasswordTextBox.Text == "")
            {
                PasswordTextBox.Text = "password";
            }
        }

        private void PasswordTextBox_TextChanged(object sender, EventArgs e)
        {
            password = PasswordTextBox.Text;
        }

        private void PasswordTextBox_Enter(object sender, EventArgs e)
        {
            password = PasswordTextBox.Text;
        }

        private void CheckPassword(string s)
        {

        }

        private void SignInButton_Click(object sender, EventArgs e)
        {
            if (IsServerConnected() == true)
            {
                MessageBox.Show("Server connected");
                username = UserNameTextBox.Text;
                UserName.UserNameString = username;
                password = PasswordTextBox.Text;
                string GetPassword = @"select [password] from [USERS] where [USERS].[username] = '" + username + "';";

                if (GetData(GetPassword).Tables[0].Rows.Count > 0)
                {
                    if (GetData(GetPassword).Tables[0].Rows[0][0].ToString() == password)
                    {
                        // ✅ Lưu thông tin nếu checkbox được chọn
                        if (chkRemember.Checked)
                        {
                            AMOEMSUN.Properties.Settings.Default.SavedUsername = username;
                            AMOEMSUN.Properties.Settings.Default.SavedPassword = password;
                            AMOEMSUN.Properties.Settings.Default.RememberAccount = true;
                        }
                        else
                        {
                            AMOEMSUN.Properties.Settings.Default.SavedUsername = "";
                            AMOEMSUN.Properties.Settings.Default.SavedPassword = "";
                            AMOEMSUN.Properties.Settings.Default.RememberAccount = false;
                        }
                        AMOEMSUN.Properties.Settings.Default.Save();

                        this.Hide();
                        NewHomeForm f = new NewHomeForm();
                        f.ShowDialog();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Wrong username or password. \nPlease try again!");
                    }
                }
                else
                {
                    MessageBox.Show("Wrong username or password. \nPlease try again!");
                }
            }
            else
            {
                MessageBox.Show("Cannot connect to server");
            }
        }

        private void UserNameTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Enter) || (e.KeyCode == Keys.Tab))
            {
                PasswordTextBox.Focus();
            }
        }

        private void PasswordTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SignInButton.PerformClick();
            }
        }

        

        private void LogInForm_Click(object sender, EventArgs e)
        {
            this.ActiveControl = null;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void LogInForm_Load(object sender, EventArgs e)
        {
            this.ActiveControl = null;

            // Tự động điền thông tin nếu đã lưu
            if (AMOEMSUN.Properties.Settings.Default.RememberAccount)
            {
                UserNameTextBox.Text = AMOEMSUN.Properties.Settings.Default.SavedUsername;
                PasswordTextBox.Text = AMOEMSUN.Properties.Settings.Default.SavedPassword;
                chkRemember.Checked = true;
            }
        }
    }
}
