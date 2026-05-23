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


namespace Project1sTry
{
    public partial class Admin_Dash : Form
    {
        int id;
        int id2;
        string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
        public Admin_Dash()
        {
            InitializeComponent();
            
        }

        private void BackBtn_Click(object sender, EventArgs e)
        {
            LOGIN lg2 = new LOGIN();
            lg2.Show();
            this.Hide();
        }

        void BindGridView()
        {
            SqlConnection con = new SqlConnection(cs);
            string querey = "select * from Users";
            SqlDataAdapter sda = new SqlDataAdapter(querey, con);
            DataTable data = new DataTable();
            sda.Fill(data);
            UsersGridView1.DataSource = data;
        }
        void BindGridView1()
        {
            SqlConnection con = new SqlConnection(cs);
            string querey = "select * from PremiumPlayer";
            SqlDataAdapter sda = new SqlDataAdapter(querey, con);
            DataTable data = new DataTable();
            sda.Fill(data);
            dataGridView2.DataSource = data;
        }
        

       

        private void SearchBtn_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);
            string query = "select * from Users where name like @name + '%'";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            sda.SelectCommand.Parameters.AddWithValue("@name", SearchTb.Text.Trim());
            DataTable data = new DataTable();
            sda.Fill(data);

            if (data.Rows.Count > 0)
            {
                UsersGridView1.DataSource = data;
            }
            else
            {
                MessageBox.Show("No Results Found !!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UsersGridView1.DataSource = null;
            }
        }

        private void SearchTb_TextChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);
            string query = "select * from Users where name like @name + '%'";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            sda.SelectCommand.Parameters.AddWithValue("@name", SearchTb.Text.Trim());
            DataTable data = new DataTable();
            sda.Fill(data);

            if (data.Rows.Count > 0)
            {
                UsersGridView1.DataSource = data;
            }
            else
            {
                UsersGridView1.DataSource = null;
            }
        }

        private void PlayerRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (PlayerRadioButton.Checked) {
                PremiumPanel.Visible = false;
                BindGridView();
                PlayerPanel.Visible = true;
                PlayerPanel.Location = new Point(12, 129);
                PlayerPanel.Size = new Size(935, 558);
                

            }
        }

        private void PremiumRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (PremiumRadioButton.Checked)
            {
                BindGridView1();
                PlayerPanel.Visible = false;
                PremiumPanel.Visible = true;
                PremiumPanel.Location = new Point(12, 129);
                PremiumPanel.Size = new Size(935, 558);
                PlayerPanel.Visible = false;
            }
        }

        private void PrePlayerVeri_Click(object sender, EventArgs e)
        {
            PremiumPlayerVerification pv = new PremiumPlayerVerification();
            this.Hide();
            pv.Show();
        }

        private void dataGridView2_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            id2 = Convert.ToInt32(dataGridView2.SelectedRows[0].Cells[0].Value);
        }

        private void BackBtnPre_Click(object sender, EventArgs e)
        {
            LOGIN lg3 = new LOGIN();
            lg3.Show();
            this.Hide();
        }

        private void DeleteBtnPre_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);
            string query = "delete from PremiumPlayer  where id = @id";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", id2.ToString());
            con.Open();

            int a = cmd.ExecuteNonQuery();
            if (a > 0)
            {
                MessageBox.Show("Deleted Successfully!!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BindGridView1();
            }
            else
            {
                MessageBox.Show("Deletion Failed!!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            con.Close();
        }

        private void SearchBtnPre_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);
            string query = "select * from PremiumPlayer where name like @name + '%'";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            sda.SelectCommand.Parameters.AddWithValue("@name", SearchTxtPre.Text.Trim());
            DataTable data = new DataTable();
            sda.Fill(data);

            if (data.Rows.Count > 0)
            {
                dataGridView2.DataSource = data;
            }
            else
            {
                MessageBox.Show("No Results Found !!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dataGridView2.DataSource = null;
            }
        }

        private void SearchTxtPre_TextChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);
            string query = "select * from PremiumPlayer where name like @name + '%'";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            sda.SelectCommand.Parameters.AddWithValue("@name", SearchTxtPre.Text.Trim());
            DataTable data = new DataTable();
            sda.Fill(data);

            if (data.Rows.Count > 0)
            {
                dataGridView2.DataSource = data;
            }
            else
            {
                dataGridView2.DataSource = null;
            }
        }

        private void LeaderBtnPre_Click(object sender, EventArgs e)
        {
            AdminLeaderBoard al = new AdminLeaderBoard();
            this.Hide();
            al.Show();
        }

        private void LeaderboardBtn_Click(object sender, EventArgs e)
        {
            AdminLeaderBoard al = new AdminLeaderBoard();
            this.Hide();
            al.Show();
        }

        private void DeleteBtn_Click_1(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);
            string query = "delete from Users  where id = @id";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", id.ToString());
            con.Open();

            int a = cmd.ExecuteNonQuery();
            if (a > 0)
            {
                MessageBox.Show("Deleted Successfully!!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BindGridView();
            }
            else
            {
                MessageBox.Show("Deletion Failed!!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            con.Close();
        }

        private void UsersGridView1_MouseDoubleClick_1(object sender, MouseEventArgs e)
        {
            id = Convert.ToInt32(UsersGridView1.SelectedRows[0].Cells[0].Value);
        }

        private void BackBtn_Click_1(object sender, EventArgs e)
        {
            LOGIN lg3 = new LOGIN();
            lg3.Show();
            this.Hide();
        }
    }
}
