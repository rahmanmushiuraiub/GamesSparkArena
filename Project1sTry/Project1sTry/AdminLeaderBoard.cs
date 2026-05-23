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
    public partial class AdminLeaderBoard : Form
    {
        private readonly string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
        public AdminLeaderBoard()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.Text == "Car Racing")
            {

                SqlConnection con = new SqlConnection(cs);

                //open connection
                con.Open();

                string query = "SELECT TOP 10 user_name as 'User Name', CAST(score_value AS INT) as Scores \r\nFROM Leader_Board WHERE game_name = 'CarRacing'\r\nORDER BY CAST(score_value AS INT) DESC;";

                SqlCommand cmd = new SqlCommand(query, con);
                var reader = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(reader);

                dataGridView1.DataSource = dt;

                //close the connection
                con.Close();
            }
            if (comboBox1.Text == "Zombie Shooter")
            {

                SqlConnection con = new SqlConnection(cs);

                //open connection
                con.Open();

                string query = "SELECT TOP 10 user_name as 'User Name', CAST(score_value AS INT) as Scores \r\nFROM Leader_Board WHERE game_name = 'ZombieShooter'\r\nORDER BY CAST(score_value AS INT) DESC;";

                SqlCommand cmd = new SqlCommand(query, con);
                var reader = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(reader);

                dataGridView1.DataSource = dt;

                //close the connection
                con.Close();
            }
            /*
             Car Racing
Classical Snake Game



             */

            if (comboBox1.Text == "Classical Snake Game")
            {

                SqlConnection con = new SqlConnection(cs);

                //open connection
                con.Open();

                string query = "SELECT TOP 10 user_name as 'User Name', CAST(score_value AS INT) as Scores \r\nFROM Leader_Board WHERE game_name = 'ClassicSnake'\r\nORDER BY CAST(score_value AS INT) DESC;";

                SqlCommand cmd = new SqlCommand(query, con);
                var reader = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(reader);

                dataGridView1.DataSource = dt;

                //close the connection
                con.Close();
            }

            if (comboBox1.Text == "Helicopter Shooter")
            {

                SqlConnection con = new SqlConnection(cs);

                //open connection
                con.Open();

                string query = "SELECT TOP 10 user_name as 'User Name', CAST(score_value AS INT) as Scores \r\nFROM Leader_Board WHERE game_name = 'HelicopterShooter'\r\nORDER BY CAST(score_value AS INT) DESC;";

                SqlCommand cmd = new SqlCommand(query, con);
                var reader = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(reader);

                dataGridView1.DataSource = dt;

                //close the connection
                con.Close();
            }

            if (comboBox1.Text == "Save The Egg")
            {

                SqlConnection con = new SqlConnection(cs);

                //open connection
                con.Open();

                string query = "SELECT TOP 10 user_name as 'User Name', CAST(score_value AS INT) as Scores \r\nFROM Leader_Board WHERE game_name = 'SaveTheEgg'\r\nORDER BY CAST(score_value AS INT) DESC;";

                SqlCommand cmd = new SqlCommand(query, con);
                var reader = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(reader);

                dataGridView1.DataSource = dt;

                //close the connection
                con.Close();
            }
        }

        private void BackBtn_Click(object sender, EventArgs e)
        {
            Admin_Dash ad = new Admin_Dash();
            this.Hide();
            ad.Show();
        }
    }
}
