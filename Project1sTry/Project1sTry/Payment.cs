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
    public partial class Payment : Form
    {
        private string name = "";
        private string email = "";
        private string password = "";
        public Payment(string name, string email,string password)
        {
            this.name = name;
            this.email = email;
            this.password = password;
            InitializeComponent();
        }

        private void Payment_Load(object sender, EventArgs e)
        {

        }

        
        private void radioBkash_CheckedChanged(object sender, EventArgs e)
        {
            if (radioBkash.Checked)
            {
                BkashPanel.Size = new Size(776, 277);
                BkashPanel.Location = new Point(12, 178);
                BkashPanel.Visible = true;
                CardPanel.Visible = false;
            }
        }

        private void radioCard_CheckedChanged(object sender, EventArgs e)
        {
            if (radioCard.Checked) {
                CardPanel.Size = new Size(773,245);
                CardPanel.Location = new Point(12,199);
                CardPanel.Visible = true;
                BkashPanel.Visible=false;
            }
        }

        private void VerifyButton2_Click(object sender, EventArgs e)
        {
            string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
            SqlConnection con = new SqlConnection(cs);

            
                string query = "insert into dummyPremiumPlayer values(@name,@email,@password,NULL,NULL,@cardNumber,@cvv)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@password", password);
                cmd.Parameters.AddWithValue("@cardNumber", CardtextBox.Text);
                cmd.Parameters.AddWithValue("@cvv", CVVtextBox.Text);


                con.Open();
                int a = cmd.ExecuteNonQuery();
                if (a > 0)
                {

                MessageBox.Show("Please wait verification is on process !!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
                LOGIN lgP = new LOGIN();
                lgP.Show();


                }
                else
                {
                    MessageBox.Show("Registration Failed!!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }


                con.Close();
            }

        private void VerifyButton_Click(object sender, EventArgs e)
        {
            string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
            SqlConnection con = new SqlConnection(cs);


            string query = "insert into dummyPremiumPlayer values(@name,@email,@password,@bkashNumber,@trxID,NULL,NULL)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@password", password);
            cmd.Parameters.AddWithValue("@bkashNumber", textBkash.Text);
            cmd.Parameters.AddWithValue("@trxID", textTrx.Text);


            con.Open();
            int a = cmd.ExecuteNonQuery();
            if (a > 0)
            {

                MessageBox.Show("Please wait verification is on process !!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
                LOGIN lgP = new LOGIN();
                lgP.Show();


            }
            else
            {
                MessageBox.Show("Registration Failed!!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }


            con.Close();
        }
    }
    }

