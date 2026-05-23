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

namespace Project1sTry.Save_The_Egg
{
    public partial class Save_The_Egg : Form
    {
        
        bool goLeft,goRight;
        int speed = 8;
        int score = 0;
        int missed = 0;
        private string userName = "";
        private int id;

        Random randX = new Random();
        Random randY = new Random();

        PictureBox splash = new PictureBox();



        public Save_The_Egg(string userName, int id)
        {
            InitializeComponent();
            RestartGame();
           
            this.userName = userName;
            this.id = id;
        }

        private void MainGameTimerEvent(object sender, EventArgs e)
        {
            txtScore.Text = "Saved: " + score;
            txtMiss.Text = "Missed: "+missed;

            if (goLeft == true && player.Left>0)
            {
                player.Left -= 12;
                player.Image = Properties.Resources.chicken_normal2;
            }
            if(goRight == true && player.Left + player.Width < this.ClientSize.Width)
            {
                player.Left += 12;
                player.Image = Properties.Resources.chicken_normal;
            }

            foreach (Control x in this.Controls)
            {

                if(x is PictureBox && (string)x.Tag == "eggs")
                {
                    x.Top += speed;

                    if(x.Top + x.Height > this.ClientSize.Height)
                    {
                        splash.Image = Properties.Resources.splash;
                        splash.Location = x.Location;
                        splash.Height = 60;
                        splash.Width = 60;
                        splash.BackColor = Color.Transparent;

                        this.Controls.Add(splash);



                        x.Top = randY.Next(80,300)*-1;
                        x.Left = randX.Next(5,this.ClientSize.Width - x.Width);
                        missed += 1;
                        player.Image = Properties.Resources.chicken_hurt;
                    }

                    if (player.Bounds.IntersectsWith(x.Bounds))
                    {
                        x.Top = randY.Next(80, 300) * -1;
                        x.Left = randX.Next(5, this.ClientSize.Width - x.Width);
                        score += 1;
                    }
                 }

            }

            if (score>10)
            {
                speed = 12;
            }
            if (score > 20)
            {
                speed = 14;
            }
            if (missed > 5)
            {
                GameTimer.Stop();
                SaveScore(userName,score);
                MessageBox.Show("Game Over!! We lost good Eggs" + "\r\n" + "Click OK to restart");
                
                RestartGame();
            }


        }

        private void KeyIsDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                goLeft = true;

            }
            if (e.KeyCode == Keys.Right)
            {
                goRight = true;

            }

        }

        private void KeyIsUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                goLeft = false;

            }
            if (e.KeyCode == Keys.Right)
            {
                goRight = false;

            }
        }

       

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            GameTimer.Stop();
            User_Dash us1 = new User_Dash(userName, id);
            this.Hide();
            us1.Show();
        }

        private void RestartGame()
        {
            foreach (Control x in this.Controls)
            {
                if(x is PictureBox && (string)x.Tag == "eggs")
                {
                    x.Top = randY.Next(80, 300) * -1;
                    x.Left = randX.Next(5, this.ClientSize.Width - x.Width);
                }
            }

            player.Left = this.ClientSize.Width / 2;
            player.Image = Properties.Resources.chicken_normal;

            score = 0;
            missed = 0;
            speed = 8;

            goLeft = false;
            goRight = false;

            GameTimer.Start();
        }

        private void SaveScore(string userName, int score)
        {
            string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
            //esblish connection;
            SqlConnection con = new SqlConnection(cs);

            //open connection
            con.Open();
            string game_name = "SaveTheEgg";
            string user_name = userName;
            string score1 = score.ToString();
            string query = "INSERT INTO Leader_Board (game_name, user_name, score_value) VALUES ('" + game_name + "', '" + user_name + "', '" + score1 + "')";
            SqlCommand cmd = new SqlCommand(query, con);

            //string deleteQueary = "DELETE FROM Leader_Board WHERE game_name = 'SnakeGame' AND score_value NOT IN (SELECT TOP 10 score_value FROM Leader_Board  WHERE game_name = 'SnakeGame' ORDER BY CAST(score_value AS INT) DESC)";
            //SqlCommand cmd1 = new SqlCommand(deleteQueary, con);
            //cmd1.ExecuteNonQuery();


            //exucute Query
            cmd.ExecuteNonQuery();




            //close the connection
            con.Close();


        }
    }
}
