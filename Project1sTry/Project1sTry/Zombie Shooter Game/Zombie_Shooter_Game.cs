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

namespace Project1sTry.Zombie_Shooter_Game
{
    public partial class Zombie_Shooter_Game : Form
    {
        bool goLeft, goRight, goUp, goDown, gameOver;
        string facing = "up";
        int playerHealth = 100;
        int speed = 10;
        int ammo = 10;
        int zombieSpeed = 3;
        int score;
        private string userName = "";
        private int id;
        Random randNum = new Random();

        List<PictureBox>zombiesList = new List<PictureBox>();


        public Zombie_Shooter_Game(string userName, int id)
        {
            InitializeComponent();
            RestartGame();
            this.userName = userName;
            this.id = id;


        }

        private void MainTimerEvent(object sender, EventArgs e)
        {
            if (playerHealth > 1)
            {
                healthBar.Value = playerHealth; 

            }
            else
            {
                gameOver = true;
                player.Image = Properties.Resources.dead;
                
                GameTimer.Stop();
                SaveScore(userName, score);
            }
            txtAmmo.Text = "Ammo: " + ammo;
            txtScore.Text = "Kills: "+score;


            if(goLeft == true && player.Left > 0)
            {
                player.Left -= speed; 
            }
            if(goRight == true && player.Left + player.Width < this.ClientSize.Width)
            {
                player.Left += speed; 
            }
            if (goUp == true && player.Top>44)
            {
                player.Top -= speed;
            }
            if (goDown == true && player.Top + player.Height < this.ClientSize.Height)
            {
                player.Top += speed;
            }


            foreach(Control x in this.Controls)
            {
                if(x is PictureBox && (string )x.Tag == "ammo")
                {
                    if (player.Bounds.IntersectsWith(x.Bounds))
                    {
                        this.Controls.Remove(x);
                        ((PictureBox)x).Dispose();
                        ammo += 5;
                    }
                }


                if(x is PictureBox && (string )x.Tag == "zombie")
                {

                    if (player.Bounds.IntersectsWith(x.Bounds))
                    {
                        playerHealth -= 1;

                    }



                    if (x.Left > player.Left)
                    {
                        x.Left -= zombieSpeed;
                        ((PictureBox)x).Image = Properties.Resources.zleft;
                    }

                    if (x.Left < player.Left)
                    {
                        x.Left += zombieSpeed;
                        ((PictureBox)x).Image = Properties.Resources.zright;
                    }

                    if (x.Top > player.Top)
                    {
                        x.Top -= zombieSpeed;
                        ((PictureBox)x).Image = Properties.Resources.zup;
                    }

                    if (x.Top < player.Top)
                    {
                        x.Top += zombieSpeed;
                        ((PictureBox)x).Image = Properties.Resources.zdown;
                    }
                }


                foreach (Control j in this.Controls)
                {
                    if (j is PictureBox && (string)j.Tag == "bullet")
                    {
                        foreach (Control zombieControl in this.Controls) // Renamed `x` to `zombieControl`
                        {
                            if (zombieControl is PictureBox && (string)zombieControl.Tag == "zombie")
                            {
                                if (zombieControl.Bounds.IntersectsWith(j.Bounds))
                                {
                                    score++;

                                    // Remove bullet and zombie from the form
                                    this.Controls.Remove(j);
                                    ((PictureBox)j).Dispose();

                                    this.Controls.Remove(zombieControl);
                                    ((PictureBox)zombieControl).Dispose();

                                    // Remove zombie from the zombies list
                                    zombiesList.Remove((PictureBox)zombieControl);

                                    // Call MakeZombies method
                                    MakeZombies();

                                    // Break out of the inner loop to avoid modifying the collection during iteration
                                    break;
                                }
                            }
                        }
                    }
                }





            }


        }

        private void KeyIsDown(object sender, KeyEventArgs e)
        {
            if(gameOver == true)
            {
                return;
            }



            if(e.KeyCode == Keys.Left)
            {
                goLeft = true;
                facing = "left";
                player.Image = Properties.Resources.left;
            }

            if (e.KeyCode == Keys.Right)
            {
                goRight = true;
                facing = "right";
                player.Image = Properties.Resources.right;
            }

            if (e.KeyCode == Keys.Up)
            {
                goUp = true;
                facing = "up";
                player.Image = Properties.Resources.up;
            }

            if (e.KeyCode == Keys.Down)
            {
                goDown = true;
                facing = "down";
                player.Image = Properties.Resources.down;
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

            if (e.KeyCode == Keys.Up)
            {
                goUp = false;

            }

            if (e.KeyCode == Keys.Down)
            {
                goDown = false;

            }

            if (e.KeyCode == Keys.Space && ammo>0 && gameOver == false)
            {
                ammo--;
                ShootBullet(facing);

                if(ammo < 1)
                {
                    DropAmmo();
                }
  
            }
            if (e.KeyCode == Keys.Enter && gameOver == true) { 

                
                RestartGame();
            }

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            User_Dash u1 = new User_Dash(userName, id);
            this.Hide();
            u1.Show();
            GameTimer.Stop();
        }

        private void ShootBullet(string direction)
        {
            Bullet shootBullet = new Bullet();
            shootBullet.direction = direction;
            shootBullet.bulletLeft = player.Left + (player.Width/2);
            shootBullet.bulletTop = player.Top + (player.Height/2);
            shootBullet.MakeBullet(this);
        }

        private void MakeZombies()
        {
            PictureBox zombie = new PictureBox();
            zombie.Tag = "zombie";
            zombie.Image = Properties.Resources.zdown;
            zombie.Left = randNum.Next(0, 900);
            zombie.Top = randNum.Next(0, 800);
            zombie.SizeMode = PictureBoxSizeMode.AutoSize;
            zombiesList.Add(zombie);
            this.Controls.Add(zombie);
            player.BringToFront();
        }

        public void DropAmmo()
        {
            PictureBox ammo = new PictureBox();
            ammo.Image = Properties.Resources.ammo_Image;
            ammo.SizeMode = PictureBoxSizeMode.AutoSize;
            ammo.Left = randNum.Next(10,this.ClientSize.Width - ammo.Width);
            ammo.Top = randNum.Next(60, this.ClientSize.Height - ammo.Height);
            ammo.Tag = "ammo";
            this.Controls.Add(ammo);

            ammo.BringToFront();
            player.BringToFront();
        }


        private void RestartGame()
        {
            player.Image = Properties.Resources.up;

            foreach (PictureBox i in zombiesList) { 
                this.Controls.Remove(i);
            }

            zombiesList.Clear();

            for(int i = 0; i < 3; i++)
            {
                MakeZombies();
            }

            goUp = false;
            goDown = false;
            goLeft = false;
            goRight = false;
            gameOver = false;

            playerHealth = 100;
            score = 0;
            ammo = 10;

            GameTimer.Start();

        }

        private void SaveScore(string userName, int score)
        {
            string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
            //esblish connection;
            SqlConnection con = new SqlConnection(cs);

            //open connection
            con.Open();
            string game_name = "ZombieShooter";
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
