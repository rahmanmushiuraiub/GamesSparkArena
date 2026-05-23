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
    public partial class PremiumPlayerVerification : Form
    {
        private int id;
        private string name;
        private string email;
        private string password;    
        string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
        public PremiumPlayerVerification()
        {
            InitializeComponent();
            BindGridView();
        }
        void BindGridView()
        {
            SqlConnection con = new SqlConnection(cs);
            string querey = "select * from dummyPremiumPlayer";
            SqlDataAdapter sda = new SqlDataAdapter(querey, con);
            DataTable data = new DataTable();
            sda.Fill(data);
            dataGridView1.DataSource = data;
        }

        private void BackBtn_Click(object sender, EventArgs e)
        {
            Admin_Dash admin = new Admin_Dash();
            this.Hide();
            admin.Show();
        }

        private void dataGridView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
            name = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
            email = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
            password = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();
        }

        private void RejectBtn_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);
            string query = "delete from dummyPremiumPlayer where id = @id";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", id.ToString());
            con.Open();

            int a = cmd.ExecuteNonQuery();
            if (a > 0)
            {
                MessageBox.Show("Request Reject !!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BindGridView();
            }
            else
            {
                MessageBox.Show("Rejection Failed!!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            con.Close();
        }

        private void AcceptBtn_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);
            string query = "insert into PremiumPlayer values(@name,@email,@password)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@password", password);

            con.Open();
            int a = cmd.ExecuteNonQuery();
            if (a > 0)
            {
                con.Close();
                MessageBox.Show("Request Accepted !!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                SqlConnection con1 = new SqlConnection(cs);
                string query1 = "delete from dummyPremiumPlayer where id = @id";
                SqlCommand cmd1 = new SqlCommand(query1, con1);
                cmd1.Parameters.AddWithValue("@id", id.ToString());
                con1.Open();

                int a1 = cmd1.ExecuteNonQuery();
                BindGridView();
                con1.Close();

            }
            else
            {
                MessageBox.Show("Registration Failed!!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }


            

        }
    }
}
