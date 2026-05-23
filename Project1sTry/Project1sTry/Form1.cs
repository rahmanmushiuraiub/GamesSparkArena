using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Configuration;
using System.Data.SqlClient;

namespace Project1sTry
{
    public partial class LOGIN : Form
    {
        string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
        string userName = "";
        public LOGIN()
        {
            InitializeComponent();
        }

        private void Txt_Username_MouseClick(object sender, MouseEventArgs e)
        {
            if(Txt_Username.Text == "Email")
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

        private void Txt_Username_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Txt_Username.Text)) { 
                Txt_Username.Focus();
                errorProvider1.SetError(this.Txt_Username,"Please Fill the Username !!");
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

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SIGN_UP s1 = new SIGN_UP();
            s1.Show();
            this.Hide();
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
                errorProvider3.SetError(groupBox1, "Please select Admin,Player or Premium Player.");
                groupBox1.Focus();
            }
            else
            {
                // Clear the error message
                errorProvider3.Clear();
            }
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Forgot_Pass f1 = new Forgot_Pass();
            f1.Show();
            this.Hide();
        }

        private void CharLbl_Click(object sender, EventArgs e)
        {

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

        private void SignInBtn_Click(object sender, EventArgs e)
        {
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
            else { 
            if (AdminRadio.Checked)
            {
                    SqlConnection con = new SqlConnection(cs);
                    string query = "select * from Admin where email = @email and password = @password";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@email", Txt_Username.Text);
                    cmd.Parameters.AddWithValue("@password", Txt_Pass.Text);

                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows == true)
                    {
                        MessageBox.Show("Login Successful !!", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Admin_Dash a1 = new Admin_Dash();
                        a1.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Login Failed !!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    con.Close();
                }
            else if (UserRadio.Checked)
            {
                    SqlConnection con = new SqlConnection(cs);
                    string query = "select * from Users where email = @email and password = @password";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@email", Txt_Username.Text);
                    cmd.Parameters.AddWithValue("@password", Txt_Pass.Text);
                    

                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows == true)
                    {
                        MessageBox.Show("Login Successful !!", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        GetUserNameByEmail();
                        User_Dash u1 = new User_Dash(userName,1);
                        u1.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Login Failed !!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    con.Close();
                }
            else if (FeedBacker_Radio.Checked)
            {
                    SqlConnection con = new SqlConnection(cs);
                    string query = "select * from PremiumPlayer where email = @email and password = @password";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@email", Txt_Username.Text);
                    cmd.Parameters.AddWithValue("@password", Txt_Pass.Text);
                    

                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows == true)
                    {
                        MessageBox.Show("Login Successful !!", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        GetUserNameByEmail1();
                        User_Dash u1 = new User_Dash(userName, 2);
                        u1.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Login Failed !!", "FAILURE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    con.Close();
                }
            else
            {
                MessageBox.Show("Please Select a Character !!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        }

        private void GetUserNameByEmail()
        {
           

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT name FROM [Users] WHERE email = @email";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@email", Txt_Username.Text);

                    try
                    {
                        con.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            userName = result.ToString();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }
        private void GetUserNameByEmail1()
        {
            

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT name FROM [PremiumPlayer] WHERE email = @email";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@email", Txt_Username.Text);

                    try
                    {
                        con.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            userName = result.ToString();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void LOGIN_Load(object sender, EventArgs e)
        {

        }

        private void Txt_Username_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
