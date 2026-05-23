using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Configuration;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;
using System.Xml.Linq;
using System.Diagnostics.Eventing.Reader;

namespace Project1sTry
{
    public partial class SIGN_UP : Form
    {
        private readonly string emailPattern = "^([0-9a-zA-Z]([-\\.\\w]*[0-9a-zA-Z])*@([0-9a-zA-Z][-\\w]*[0-9a-zA-Z]\\.)+[a-zA-Z]{2,9})$";
        private readonly string PassPattern = "(?=^.{8,}$)((?=.*\\d)|(?=.*\\W+))(?![.\\n])(?=.*[A-Z])(?=.*[a-z]).*$";

        public SIGN_UP()
        {
            InitializeComponent();
        }

        private void TxtBoxUser_SignUp_MouseClick(object sender, MouseEventArgs e)
        {
            if(TxtBoxUser_SignUp.Text == "Username")
            {
                TxtBoxUser_SignUp.Clear();
            }
        }

        private void TxtBoxEmail_SignUp_MouseClick(object sender, MouseEventArgs e)
        {
            if(TxtBoxEmail_SignUp.Text == "Email")
            {
                TxtBoxEmail_SignUp.Clear();
            }
        }

        private void TxtBoxPassword_Signup_MouseClick(object sender, MouseEventArgs e)
        {
            if(TxtBoxPassword_Signup.Text == "Password")
            {
                TxtBoxPassword_Signup.Clear();
            }
        }

        private void TxtBoxConPassword_Signup_MouseClick(object sender, MouseEventArgs e)
        {
            if(TxtBoxConPassword_Signup.Text =="Confirm Password")
            {
                TxtBoxConPassword_Signup.Clear();
            }
        }  

        private void TxtBoxUser_SignUp_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtBoxUser_SignUp.Text))
            {
                TxtBoxUser_SignUp.Focus();
                errorProvider1.SetError(this.TxtBoxUser_SignUp, "Please Fill the Username !!");
            }
            else
            {
                errorProvider1.Clear();
            }
        }
        
        private void TxtBoxEmail_SignUp_Leave(object sender, EventArgs e)
        {
            if (Regex.IsMatch(TxtBoxEmail_SignUp.Text, emailPattern) == false) {
                TxtBoxEmail_SignUp.Focus();
                errorProvider2.SetError(this.TxtBoxEmail_SignUp, "Invalid Email !!");
            }
            else
            {
                errorProvider2.Clear();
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


        private void TxtBoxConPassword_Signup_Leave(object sender, EventArgs e)
        {
            if (TxtBoxPassword_Signup.Text != TxtBoxConPassword_Signup.Text)
            {
                TxtBoxConPassword_Signup.Focus();
                errorProvider4.SetError(this.TxtBoxConPassword_Signup, "Password is not match!!");
            }
            else
            {
                errorProvider4.Clear();
            }
        }

        private void button_signup_Click(object sender, EventArgs e)
        {
            if (radioPlayer.Checked)
            {
                if (string.IsNullOrEmpty(TxtBoxUser_SignUp.Text))
                {
                    TxtBoxUser_SignUp.Focus();
                    errorProvider1.SetError(this.TxtBoxUser_SignUp, "Please Fill the Username !!");
                }
                else if (Regex.IsMatch(TxtBoxEmail_SignUp.Text, emailPattern) == false)
                {
                    TxtBoxEmail_SignUp.Focus();
                    errorProvider2.SetError(this.TxtBoxEmail_SignUp, "Invalid Email !!");
                }
                else if (Regex.IsMatch(TxtBoxPassword_Signup.Text, PassPattern) == false)
                {
                    TxtBoxPassword_Signup.Focus();
                    errorProvider3.SetError(this.TxtBoxPassword_Signup, "Password should be include Uppercase,Lowercase,Numbers,Symbols !!");
                }
                else if (TxtBoxPassword_Signup.Text != TxtBoxConPassword_Signup.Text)
                {
                    TxtBoxConPassword_Signup.Focus();
                    errorProvider4.SetError(this.TxtBoxConPassword_Signup, "Password is not match !!");
                }
                else
                {
                    string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
                    SqlConnection con = new SqlConnection(cs);

                    string query2 = "select  * from Users where email = @email";
                    SqlCommand cmd2 = new SqlCommand(query2, con);
                    cmd2.Parameters.AddWithValue("@email", TxtBoxEmail_SignUp.Text);
                    con.Open();
                    SqlDataReader rd = cmd2.ExecuteReader();
                    if (rd.HasRows == true)
                    {
                        MessageBox.Show(TxtBoxEmail_SignUp.Text + " Email already existed !!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        con.Close();
                    }
                    else
                    {
                        con.Close();
                        string query = "insert into Users values(@name,@email,@password)";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@name", TxtBoxUser_SignUp.Text);
                        cmd.Parameters.AddWithValue("@email", TxtBoxEmail_SignUp.Text);
                        cmd.Parameters.AddWithValue("@password", TxtBoxPassword_Signup.Text);

                        con.Open();
                        int a = cmd.ExecuteNonQuery();
                        if (a > 0)
                        {
                            MessageBox.Show("Registered Successfully as a Player !!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            MessageBox.Show("Your Password is " + TxtBoxPassword_Signup.Text + "\n" + "Your email is " + TxtBoxEmail_SignUp.Text, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Hide();
                            LOGIN lg = new LOGIN();
                            lg.Show();

                        }
                        else
                        {
                            MessageBox.Show("Registration Failed!!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        }


                        con.Close();
                    }
                }
            }
            
                if (radioPremiumPlayer.Checked)
                {
                if (string.IsNullOrEmpty(TxtBoxUser_SignUp.Text))
                {
                    TxtBoxUser_SignUp.Focus();
                    errorProvider1.SetError(this.TxtBoxUser_SignUp, "Please Fill the Username !!");
                }
                else if (Regex.IsMatch(TxtBoxEmail_SignUp.Text, emailPattern) == false)
                {
                    TxtBoxEmail_SignUp.Focus();
                    errorProvider2.SetError(this.TxtBoxEmail_SignUp, "Invalid Email !!");
                }
                else if (Regex.IsMatch(TxtBoxPassword_Signup.Text, PassPattern) == false)
                {
                    TxtBoxPassword_Signup.Focus();
                    errorProvider3.SetError(this.TxtBoxPassword_Signup, "Password should be include Uppercase,Lowercase,Numbers,Symbols !!");
                }
                else if (TxtBoxPassword_Signup.Text != TxtBoxConPassword_Signup.Text)
                {
                    TxtBoxConPassword_Signup.Focus();
                    errorProvider4.SetError(this.TxtBoxConPassword_Signup, "Password is not match !!");
                }
                else {
                    string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
                    SqlConnection con = new SqlConnection(cs);

                    string query2 = "select  * from dummyPremiumPlayer where email = @email";
                    SqlCommand cmd2 = new SqlCommand(query2, con);
                    cmd2.Parameters.AddWithValue("@email", TxtBoxEmail_SignUp.Text);
                    con.Open();
                    SqlDataReader rd = cmd2.ExecuteReader();
                    if (rd.HasRows == true)
                    {
                        MessageBox.Show(TxtBoxEmail_SignUp.Text + " Email already existed !!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        con.Close();
                    }
                    else
                    {
                        
                            string name = TxtBoxUser_SignUp.Text;
                            string email = TxtBoxEmail_SignUp.Text;
                            string password = TxtBoxPassword_Signup.Text;



                            Payment pay = new Payment(name, email, password);
                            this.Hide();
                            pay.Show();

                    }
                }

            }
            

        }

        private void groupBox1_Leave(object sender, EventArgs e)
        {
            
                // Flag to check if any RadioButton is selected
                bool isSelected = false;

                // Iterate through all controls inside the groupBox1
                foreach (Control control in groupBox1.Controls)
                {
                    // Check if the control is a RadioButton and is selected
                    if (control is System.Windows.Forms.RadioButton radioButton && radioButton.Checked)
                    {
                        isSelected = true;
                        break;
                    }
                }

                // Validate the selection and set ErrorProvider
                if (!isSelected)
                {
                    // Display error message on groupBox1
                    errorProvider5.SetError(groupBox1, "Please select Player or Premium Player");
                    groupBox1.Focus();
                }
                else
                {
                    // Clear the error message
                    errorProvider3.Clear();
                }
            }

        private void TxtBoxUser_SignUp_TextChanged(object sender, EventArgs e)
        {

        }
    }
    }

