using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Xml.Linq;
using System.Text.RegularExpressions;

namespace Project1sTry
{
    public partial class Settings : Form
    {
        private readonly string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
        private readonly string emailPattern = "^([0-9a-zA-Z]([-\\.\\w]*[0-9a-zA-Z])*@([0-9a-zA-Z][-\\w]*[0-9a-zA-Z]\\.)+[a-zA-Z]{2,9})$";
        private readonly string PassPattern = "(?=^.{8,}$)((?=.*\\d)|(?=.*\\W+))(?![.\\n])(?=.*[A-Z])(?=.*[a-z]).*$";
        private string userName = "";
        private int id;

        public Settings(string userName, int id)
        {
            InitializeComponent();
            this.userName = userName;
            this.id = id;
        }
        
        private void BackBtn_Click(object sender, EventArgs e)
        {
            ////User_Dash u1 = new User_Dash();
            //u1.Show();
            //this.Hide();
        }

        private void BackBtn_Click_1(object sender, EventArgs e)
        {
            User_Dash u1 = new User_Dash(userName,id);
            u1.Show();
            this.Hide();
        }

        private void TxtBoxUser_SignUp_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void TxtBoxEmail_SignUp_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void TxtBoxPassword_Signup_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void Txt_Username_MouseClick(object sender, MouseEventArgs e)
        {
            if (Txt_Username.Text == "Email")
            {
                Txt_Username.Clear();
            }
        }

        private void Txt_Pass_MouseClick(object sender, MouseEventArgs e)
        {
            if (Txt_Pass.Text == "Password")
            {
                Txt_Pass.Clear();
                Txt_Pass.UseSystemPasswordChar = true;

            }
        }

        private void EnterBtn_Click(object sender, EventArgs e)
        {
            string email = Txt_Username.Text.Trim();
            string password = Txt_Pass.Text.Trim();
            if (string.IsNullOrEmpty(Txt_Username.Text))
            {
                Txt_Username.Focus();
                errorProvider1.SetError(this.Txt_Username, "Please Fill the Username !!");
            }
            else if (string.IsNullOrEmpty(Txt_Pass.Text))
            {
                Txt_Pass.Focus();
                errorProvider2.SetError(this.Txt_Pass, "Please Fill the Password !!");
            }
            else
            {
                using (SqlConnection connection = new SqlConnection(cs))
                {
                    try
                    {
                        connection.Open();
                        string query = "SELECT name, email, password FROM PremiumPlayer WHERE email = @email AND password = @password";
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@email", email);
                            command.Parameters.AddWithValue("@password", password);

                            SqlDataReader reader = command.ExecuteReader();
                            if (reader.Read())
                            {
                                TxtBoxUser_SignUp.Text = reader["name"].ToString();
                                TxtBoxEmail_SignUp.Text = reader["email"].ToString();
                                TxtBoxPassword_Signup.Text = reader["password"].ToString();
                                // MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Invalid email or password.", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                            reader.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

            private void ShowCheck_CheckedChanged(object sender, EventArgs e)
            {
                bool check = ShowCheck.Checked;
                switch (check)
                {
                    case true:
                        Txt_Pass.UseSystemPasswordChar = false;
                        break;

                    default:
                        Txt_Pass.UseSystemPasswordChar = true;
                        break;
                }
            }

            private void Txt_Username_Leave(object sender, EventArgs e)
            {
                if (string.IsNullOrEmpty(Txt_Username.Text))
                {
                    Txt_Username.Focus();
                    errorProvider1.SetError(this.Txt_Username, "Please Fill the Username !!");
                }
                else
                {
                    errorProvider1.Clear();
                }
            }

            private void Txt_Pass_Leave(object sender, EventArgs e)
            {
                if (string.IsNullOrEmpty(Txt_Pass.Text))
                {
                    Txt_Pass.Focus();
                    errorProvider2.SetError(this.Txt_Pass, "Please Fill the Password !!");
                }
                else
                {
                    errorProvider2.Clear();
                }
            }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            string email1 = Txt_Username.Text.Trim();
            if (string.IsNullOrEmpty(TxtBoxUser_SignUp.Text) || string.IsNullOrEmpty(TxtBoxEmail_SignUp.Text ) || string.IsNullOrEmpty(TxtBoxPassword_Signup.Text)||string.IsNullOrEmpty(TxtBoxConPassword_Signup.Text) ) {
                MessageBox.Show("Please fill in all fields !!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
               TxtBoxUser_SignUp.Focus();

            }
            else if (TxtBoxPassword_Signup.Text != TxtBoxConPassword_Signup.Text)
            {
                MessageBox.Show("Password is not match !!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                SqlConnection con = new SqlConnection(cs);
                string query = "UPDATE PremiumPlayer SET name = @name, email = @email, password = @password WHERE email = @email1";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", TxtBoxUser_SignUp.Text);
                cmd.Parameters.AddWithValue("@email", TxtBoxEmail_SignUp.Text);
                cmd.Parameters.AddWithValue("@password", TxtBoxPassword_Signup.Text);
                cmd.Parameters.AddWithValue("@email1", email1);

                try
                {
                    con.Open();

                    int a = cmd.ExecuteNonQuery();
                    if (a > 0)
                    {
                        MessageBox.Show("Updated Successfully!!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MessageBox.Show("Your New Password is " + TxtBoxPassword_Signup.Text + "\n" + "Your New email is " + TxtBoxEmail_SignUp.Text, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        TxtBoxUser_SignUp.Clear();
                        TxtBoxEmail_SignUp.Clear() ;
                        TxtBoxPassword_Signup.Clear();
                        TxtBoxConPassword_Signup.Clear();
                        Txt_Username.Clear();
                        Txt_Pass.Clear();

                    }
                    else
                    {
                        MessageBox.Show("Update Failed!! No matching record found.", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    con.Close();
                }

            }


        }

        private void TxtBoxEmail_SignUp_Leave(object sender, EventArgs e)
        {
            if (Regex.IsMatch(TxtBoxEmail_SignUp.Text, emailPattern) == false)
            {
                TxtBoxEmail_SignUp.Focus();
                errorProvider3.SetError(this.TxtBoxEmail_SignUp, "Invalid Email !!");
            }
            else
            {
                errorProvider3.Clear();
            }
        }

        private void TxtBoxPassword_Signup_Leave(object sender, EventArgs e)
        {
            if (Regex.IsMatch(TxtBoxPassword_Signup.Text, PassPattern) == false)
            {
                TxtBoxPassword_Signup.Focus();
                errorProvider3.SetError(this.TxtBoxPassword_Signup, "Password should be include Uppercase,Lowercase,Numbers,Symbols !!");
            }
            else
            {
                errorProvider3.Clear();
            }
        }
    }
    }
    

