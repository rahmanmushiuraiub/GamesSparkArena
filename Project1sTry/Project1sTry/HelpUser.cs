using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project1sTry
{
    public partial class HelpUser : Form
    {
        private string userName = "";
        private int id ;
        public HelpUser(string userName, int id)
        {
            InitializeComponent();
            this.userName = userName;
            this.id = id;
        }

        private void BackBtn_Click(object sender, EventArgs e)
        {
            User_Dash u2 = new User_Dash(userName,id);
            u2.Show();
            this.Hide();
        }
    }
}
