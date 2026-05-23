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

namespace Project1sTry.Car_Racing
{
    public partial class Top_Down_Car_Racing_Game : Form
    {
        private string userName;
        private int id;
        int roadSpeed;
        int trafficSpeed;
        int playerSpeed = 12;
        int score;
        int carImage;

        Random rand = new Random();
        Random carPosition = new Random();

        bool goLeft, goRight;
        public Top_Down_Car_Racing_Game(string userName, int id)
        {
            InitializeComponent();
            ResetGame();
            this.userName = userName;
            this.id = id;
        }

        private void roadTrack2_Click(object sender, EventArgs e)
        {

        }

        private void KeyIsDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                goLeft = true;
            }
            if(e.KeyCode == Keys.Right)
            {
                goRight = true;
            }
        }

        private void KeyIsUp(object sender, KeyEventArgs e) { 
        
            if (e.KeyCode == Keys.Left)
            {
                goLeft = false;
            }
            if(e.KeyCode == Keys.Right)
            {
                goRight = false;
            }

        }

        private void GameTimerEvent(object sender, EventArgs e)
        {

            txtScore.Text = "Score: " + score;
            score++;



            if(goLeft == true && player.Left > 12.5)
            {
                player.Left -= playerSpeed;
            }
            if(goRight == true && player.Right < 344)
            {
                player.Left += playerSpeed;
            }


            roadTrack1.Top += roadSpeed;
            roadTrack2.Top += roadSpeed;

            if(roadTrack2.Top > 450)
            {
                roadTrack2.Top = -450;
            }
            if(roadTrack1.Top > 450)
            {
                roadTrack1.Top = -450;
            }

            AI1.Top += trafficSpeed;
            AI2.Top += trafficSpeed;

            if(AI1.Top > 467.7)
            {
                ChangeAIcars(AI1);
            }
            if (AI2.Top > 467.7)
            {
                ChangeAIcars(AI2);
            }

            if(player.Bounds.IntersectsWith(AI1.Bounds)|| player.Bounds.IntersectsWith(AI2.Bounds))
            {
                gameOver();
            }

            if(score>40 && score < 500)
            {
                award.Image = Properties.Resources.bronze;
            }

            if (score > 500 && score < 2000)
            {
                award.Image = Properties.Resources.silver;
                roadSpeed = 20;
                trafficSpeed = 22;
            }

            if (score > 2000 )
            {
                award.Image = Properties.Resources.gold;
                roadSpeed = 25;
                trafficSpeed = 27;
            }


        }

        private void ChangeAIcars(PictureBox tempCar)
        {
            carImage = rand.Next(1, 9);

            switch (carImage) {

                case 1:
                    tempCar.Image = Properties.Resources.ambulance;
                    break;
                case 2:
                    tempCar.Image = Properties.Resources.carGreen;
                    break;
                case 3:
                    tempCar.Image = Properties.Resources.carGrey;
                    break;
                case 4:
                    tempCar.Image = Properties.Resources.carOrange;
                    break;
                case 5:
                    tempCar.Image = Properties.Resources.carPink;
                    break;
                case 6:
                    tempCar.Image = Properties.Resources.CarRed;
                    break;
                case 7:
                    tempCar.Image = Properties.Resources.carYellow;
                    break;
                case 8:
                    tempCar.Image = Properties.Resources.TruckBlue;
                    break;
                case 9:
                    tempCar.Image = Properties.Resources.TruckWhite;
                    break;
            }

            tempCar.Top = carPosition.Next(100, 400)*-1;

            if((string)tempCar.Tag == "carLeft")
            {
                tempCar.Left = carPosition.Next(5, 158);
            }
            if((string)tempCar.Tag == "carRight")
            {
                tempCar.Left = carPosition.Next(220, 315);
            }


        }

        private void gameOver()
        {

            PlaySound();
            gameTimer.Stop();
            explosion.Visible = true;
            player.Controls.Add(explosion);
            explosion.Location = new Point(-8, 5);
            explosion.BackColor = Color.Transparent;

            award.Visible = true;
            award.BringToFront();
            SaveScore(userName,score);


            StartBtn.Enabled = true;
            button1.Enabled = true;

        }

        private void ResetGame()
        {
            button1.Enabled = false;
            StartBtn.Enabled = false;
            explosion.Visible = false;
            award.Visible = false;
            goLeft = false ;
            goRight = false ;
            score = 0 ;
            award.Image = Properties.Resources.bronze;

            roadSpeed = 12 ;
            trafficSpeed = 15 ;

            AI1.Top = carPosition.Next(200, 500) * -1;
            AI1.Left = carPosition.Next(5, 150);

            AI2.Top = carPosition.Next(200, 500) * -1;
            AI2.Left = carPosition.Next(245, 390);


            gameTimer.Start();




        }

        private void RestartGame(object sender, EventArgs e)
        {
            ResetGame();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            User_Dash us = new User_Dash(userName,id);
            this.Hide();
            us.Show();
        }

        private void PlaySound()
        {
            System.Media.SoundPlayer playCrash = new System.Media.SoundPlayer(Properties.Resources.hit);
            playCrash.Play();



        }

        private void SaveScore(string userName, int score)
        {
            string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
            //esblish connection;
            SqlConnection con = new SqlConnection(cs);

            //open connection
            con.Open();
            string game_name = "CarRacing";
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
