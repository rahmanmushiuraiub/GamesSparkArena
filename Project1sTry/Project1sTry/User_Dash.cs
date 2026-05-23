using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Project1sTry.Car_Racing;
using Project1sTry.Classic_Snakes_Game;
using Project1sTry.Save_The_Egg;
using Project1sTry.Helicopter_Shooter_Game;
using Project1sTry.Zombie_Shooter_Game;


namespace Project1sTry
{
    
    public partial class User_Dash : Form
    {
        private string userName = "";
        private int id;
        public User_Dash(string userName,int id)
        {
            InitializeComponent();
            this.userName = userName;
            this.id = id;

            if(id == 2)
            {
                NormalPanel.Visible = false; 
                PremiumPanel.Visible = true;
                PremiumPanel.Location = new Point(12,12);
                PremiumPanel.Size = new Size(1021, 614);
                label1.Text = "Welcome, " + userName;
            }
            if (id == 1)
            {
                PremiumPanel.Visible= false;
                NormalPanel.Visible = true;
                NormalPanel.Location = new Point(12, 12);
                NormalPanel.Size = new Size(1021, 614);
                labelNormal.Text = "Welcome, " + userName;
            }
        }

       /* private void LogoutBtn_Click(object sender, EventArgs e)
        {
            
        }

        private void SettingBtn_Click(object sender, EventArgs e)
        {
            
        }

        private void HelpBtn_Click(object sender, EventArgs e)
        {
            
        }*/

        private void LeaderboardBtn_Click(object sender, EventArgs e)
        {
            LeaderBoard l1 = new LeaderBoard(userName,id);
            this.Hide();
            l1.Show();
        }

        private void SettingBtn_Click_1(object sender, EventArgs e)
        {
            Settings s1 = new Settings(userName, id);
            s1.Show();
            this.Hide();
        }

        private void LogoutBtn_Click_1(object sender, EventArgs e)
        {
            LOGIN lg1 = new LOGIN();
            lg1.Show();
            this.Hide();
        }

        private void HelpBtn_Click_1(object sender, EventArgs e)
        {
            HelpUser h1 = new HelpUser(userName, id);
            h1.Show();
            this.Hide();
        }

        private void CarRacingpictureBox_Click(object sender, EventArgs e)
        {
            Project1sTry.Car_Racing.Top_Down_Car_Racing_Game rc1 = new Project1sTry.Car_Racing.Top_Down_Car_Racing_Game(userName,id);
            this.Hide();
            rc1.Show();
        }

        private void ClassicSnakepictureBox_Click(object sender, EventArgs e)
        {
            Project1sTry.Classic_Snakes_Game.Classic_Snakes_Game s1 = new Project1sTry.Classic_Snakes_Game.Classic_Snakes_Game(userName,id);
            this.Hide();
            s1.Show();
        }

        private void SaveTheEggpictureBox_Click(object sender, EventArgs e)
        {
            Project1sTry.Save_The_Egg.Save_The_Egg e1 = new Project1sTry.Save_The_Egg.Save_The_Egg(userName,id);
            this.Hide();
            e1.Show();
        }

        private void HelicopterShooterpictureBox_Click(object sender, EventArgs e)
        {
            Project1sTry.Helicopter_Shooter_Game.Helicopter_Shooter_Game h1 = new Project1sTry.Helicopter_Shooter_Game.Helicopter_Shooter_Game(userName, id);
            this.Hide(); h1.Show();
        }

        private void ZoombiepictureBox_Click(object sender, EventArgs e)
        {
            Project1sTry.Zombie_Shooter_Game.Zombie_Shooter_Game z1 = new Project1sTry.Zombie_Shooter_Game.Zombie_Shooter_Game(userName,id);
            this.Hide(); z1.Show();
        }

        private void LeaderBoardNormalBtn_Click(object sender, EventArgs e)
        {
            LeaderBoard l1 = new LeaderBoard(userName,id);
            this.Hide();
            l1.Show();
        }

        private void HelpNormalBtn_Click(object sender, EventArgs e)
        {
            HelpUser h1 = new HelpUser(userName, id);
            h1.Show();
            this.Hide();
        }

        private void LogOutNormalBtn_Click(object sender, EventArgs e)
        {
            LOGIN lg1 = new LOGIN();
            lg1.Show();
            this.Hide();
        }

        private void ClassicSnakeNormalpictureBox_Click(object sender, EventArgs e)
        {
            Project1sTry.Classic_Snakes_Game.Classic_Snakes_Game s1 = new Project1sTry.Classic_Snakes_Game.Classic_Snakes_Game(userName, id);
            this.Hide();
            s1.Show();
        }

        private void SavetheEggNormalpictureBox_Click(object sender, EventArgs e)
        {
            Project1sTry.Save_The_Egg.Save_The_Egg e1 = new Project1sTry.Save_The_Egg.Save_The_Egg(userName, id);
            this.Hide();
            e1.Show();
        }

        private void CarRacingNormalpictureBox_Click(object sender, EventArgs e)
        {
            MessageBox.Show("If you want to play this game"+"\n"+ "You have to Register as a Premium Player!" ,"Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void HelicopterShooterNormalpictureBox_Click(object sender, EventArgs e)
        {
            MessageBox.Show("If you want to play this game" + "\n" + "You have to Register as a Premium Player!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ZoombieNormalpictureBox_Click(object sender, EventArgs e)
        {
            MessageBox.Show("If you want to play this game" + "\n" + "You have to Register as a Premium Player!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void NormalUserLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SIGN_UP s1 = new SIGN_UP();
            this.Hide();
            s1.Show();  
        }

        private void labelNormal_Click(object sender, EventArgs e)
        {

        }
    }
}
