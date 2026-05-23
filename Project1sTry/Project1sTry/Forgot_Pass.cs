using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project1sTry
{
    public partial class Forgot_Pass : Form
    {
        private readonly string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
        public Forgot_Pass()
        {
            InitializeComponent();
        }

        private void BackBtn_Click(object sender, EventArgs e)
        {
            LOGIN lg4 = new LOGIN();
            lg4.Show();
            this.Hide();
        }

        private void TxtBoxEmail_SignUp_MouseClick(object sender, MouseEventArgs e)
        {
            if (TxtBoxEmail_SignUp.Text == "Email")
            {
                TxtBoxEmail_SignUp.Clear();
            }
        }

        private void TxtBoxPassword_Signup_MouseClick(object sender, MouseEventArgs e)
        {
            if (TxtBoxPassword_Signup.Text == "New Password")
            {
                TxtBoxPassword_Signup.Clear();
            }
        }

        private void TxtBoxConPassword_Signup_MouseClick(object sender, MouseEventArgs e)
        {
            if (TxtBoxConPassword_Signup.Text == "Confirm Password")
            {
                TxtBoxConPassword_Signup.Clear();
            }
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            if (PlayerRadio.Checked) {
                SqlConnection con = new SqlConnection(cs);
                string query = "UPDATE Users SET  password = @password WHERE email = @email1";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@password", TxtBoxPassword_Signup.Text);
                cmd.Parameters.AddWithValue("@email1", TxtBoxEmail_SignUp.Text);
                con.Open();

                int a = cmd.ExecuteNonQuery();
                if (a > 0)
                {
                    MessageBox.Show("Updated Successfully!!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MessageBox.Show("Your New Password is " + TxtBoxPassword_Signup.Text + "\n" + "Your New email is " + TxtBoxEmail_SignUp.Text, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    TxtBoxEmail_SignUp.Clear();
                    TxtBoxPassword_Signup.Clear();
                    TxtBoxConPassword_Signup.Clear();
                    

                }
                else
                {
                    MessageBox.Show("Update Failed!! No matching record found.", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                con.Close();
            }

            if (PremiumRadio.Checked)
            {
                SqlConnection con = new SqlConnection(cs);
                string query = "UPDATE PremiumPlayer SET  password = @password WHERE email = @email1";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@email1", TxtBoxEmail_SignUp.Text);
                cmd.Parameters.AddWithValue("@password", TxtBoxPassword_Signup.Text);
                con.Open();

                int a = cmd.ExecuteNonQuery();
                if (a > 0)
                {
                    MessageBox.Show("Updated Successfully!!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MessageBox.Show("Your New Password is " + TxtBoxPassword_Signup.Text + "\n" + "Your New email is " + TxtBoxEmail_SignUp.Text, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    TxtBoxEmail_SignUp.Clear();
                    TxtBoxPassword_Signup.Clear();
                    TxtBoxConPassword_Signup.Clear();


                }
                else
                {
                    MessageBox.Show("Update Failed!! No matching record found.", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                con.Close();
            }
        }
    }
}
