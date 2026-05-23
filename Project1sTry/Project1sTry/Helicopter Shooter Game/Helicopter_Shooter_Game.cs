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

namespace Project1sTry.Helicopter_Shooter_Game
{
    public partial class Helicopter_Shooter_Game : Form
    {
        private readonly string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
        bool goUp, goDown, shot, gameOver;
        int score = 0;
        int speed = 8;
        int UFOspeed = 10;
        private string userName = "";
        private int id;

        Random rand = new Random();

        int playerSpeed = 7;
        int index = 0;




        public Helicopter_Shooter_Game(string userName, int id)
        {
            InitializeComponent();
            this.userName = userName;
            this.id = id;
        }

        private void MainTimerEvent(object sender, EventArgs e)
        {
            txtScore.Text = "Score: " + score;

            if(goUp == true && player.Top>0)
            {
                player.Top -= playerSpeed;
            }
            if(goDown == true && player.Height < this.ClientSize.Height)
            {
                player.Top += playerSpeed;
            }


            ufo.Left -= UFOspeed;

            if(ufo.Left + ufo.Width <0)
            {
                ChangeUFO();
            }

            foreach(Control x in this.Controls)
            {
                if(x is PictureBox && (string)x.Tag == "pillar")
                {
                    x.Left -= speed;

                    if (x.Left < -200)
                    {
                        x.Left = 1000;
                    }

                    if (player.Bounds.IntersectsWith(x.Bounds))
                    {
                        GameOver();
                    }
                }



                if (x is PictureBox && (string)x.Tag == "bullet")
                {
                    x.Left += 25;

                    if (x.Left > 900)
                    {
                        RemoveBullet(((PictureBox)x));
                    }

                    if (ufo.Bounds.IntersectsWith(x.Bounds))
                    {
                        RemoveBullet(((PictureBox)x));
                        score += 1;
                        ChangeUFO() ;
                    }
                }
            }

            if (player.Bounds.IntersectsWith(ufo.Bounds))
            {
                GameOver();
            }

            if(score > 10)
            {
                speed = 12;
                UFOspeed = 18;
            }
        }

        private void KeyIsDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Up)
            {
                goUp = true;
            }
            if (e.KeyCode == Keys.Down)
            {
                goDown = true;
            }

            if (e.KeyCode == Keys.Space && shot == false)
            {
                MakeBullet();
                shot = true;
            }

        }

        private void KeyIsUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up)
            {
                goUp = false;
            }
            if (e.KeyCode == Keys.Down)
            {
                goDown = false;
            }

            if (shot == true)
            {
                shot = false;
            }

            if(e.KeyCode == Keys.Enter && gameOver == true)
            {
                RestartGame();
            }


        }

        private void RestartGame()
        {

            goUp = false;
            goDown = false;
            shot = false;
            gameOver = false;
            score = 0;
            speed = 8;
            UFOspeed = 10;

            txtScore.Text = "Score: "+ score;
            ChangeUFO();

            player.Top = 119;
            pillar1.Left = 579;
            pillar2.Left = 253;

            GameTimer.Start();
        }

        private void GameOver()
        {
            GameTimer.Stop();
            
            SaveScore(userName, score);
            txtScore.Text = "Score: " + score + "Game over, press enter to retry !!";
            gameOver = true;

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            User_Dash u2 = new User_Dash(userName,id);
            this.Hide();
            u2.Show();
            GameTimer.Stop();
        }

        private void RemoveBullet(PictureBox bullet)
        {
            this.Controls.Remove(bullet);
            bullet.Dispose();

        }

        private void MakeBullet()
        {
            PictureBox bullet = new PictureBox();
            bullet.BackColor = Color.Maroon;
            bullet.Height = 5; bullet.Width = 10;

            bullet.Left = player.Left + player.Width;
            bullet.Top = player.Top + player.Height/2;

            bullet.Tag = "bullet";
            this.Controls.Add(bullet);
        }

        private void ChangeUFO()
        {
            if (index > 3)
            {
                index = 1;
            }
            else
            {
                index += 1;
            }

            switch (index)
            {
                case 1:
                    ufo.Image = Properties.Resources.alien1;
                    break;
                case 2:
                    ufo.Image = Properties.Resources.alien2;
                    break;
                case 3:
                    ufo.Image = Properties.Resources.alien3;
                    break;

            }

            ufo.Left = 1000;
            ufo.Top = rand.Next(20,this.ClientSize.Height - ufo.Height);
        }

        private void SaveScore(string userName, int score)
        {

            //esblish connection;
            SqlConnection con = new SqlConnection(cs);

            //open connection
            con.Open();
            string game_name = "HelicopterShooter";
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
