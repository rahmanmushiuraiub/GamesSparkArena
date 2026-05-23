namespace Project1sTry
{
    partial class Admin_Dash
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.PlayerPanel = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.SearchBtn = new System.Windows.Forms.Button();
            this.SearchTb = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.UsersGridView1 = new System.Windows.Forms.DataGridView();
            this.LeaderboardBtn = new System.Windows.Forms.Button();
            this.DeleteBtn = new System.Windows.Forms.Button();
            this.BackBtn = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.PremiumRadioButton = new System.Windows.Forms.RadioButton();
            this.PlayerRadioButton = new System.Windows.Forms.RadioButton();
            this.PremiumPanel = new System.Windows.Forms.Panel();
            this.PrePlayerVeri = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.SearchBtnPre = new System.Windows.Forms.Button();
            this.SearchTxtPre = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.LeaderBtnPre = new System.Windows.Forms.Button();
            this.DeleteBtnPre = new System.Windows.Forms.Button();
            this.BackBtnPre = new System.Windows.Forms.Button();
            this.PlayerPanel.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.UsersGridView1)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.PremiumPanel.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Lucida Sans Unicode", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(323, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(273, 34);
            this.label1.TabIndex = 3;
            this.label1.Text = "Admin Dashboard";
            // 
            // PlayerPanel
            // 
            this.PlayerPanel.Controls.Add(this.groupBox1);
            this.PlayerPanel.Controls.Add(this.label2);
            this.PlayerPanel.Controls.Add(this.UsersGridView1);
            this.PlayerPanel.Controls.Add(this.LeaderboardBtn);
            this.PlayerPanel.Controls.Add(this.DeleteBtn);
            this.PlayerPanel.Controls.Add(this.BackBtn);
            this.PlayerPanel.Location = new System.Drawing.Point(13, 129);
            this.PlayerPanel.Name = "PlayerPanel";
            this.PlayerPanel.Size = new System.Drawing.Size(898, 571);
            this.PlayerPanel.TabIndex = 4;
            this.PlayerPanel.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.SearchBtn);
            this.groupBox1.Controls.Add(this.SearchTb);
            this.groupBox1.Font = new System.Drawing.Font("Lucida Sans Unicode", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(303, 31);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(625, 65);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Search Player";
            // 
            // SearchBtn
            // 
            this.SearchBtn.Font = new System.Drawing.Font("Lucida Sans Unicode", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchBtn.Location = new System.Drawing.Point(452, 22);
            this.SearchBtn.Name = "SearchBtn";
            this.SearchBtn.Size = new System.Drawing.Size(130, 38);
            this.SearchBtn.TabIndex = 3;
            this.SearchBtn.Text = "Search";
            this.SearchBtn.UseVisualStyleBackColor = true;
            // 
            // SearchTb
            // 
            this.SearchTb.Font = new System.Drawing.Font("Lucida Sans Unicode", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchTb.Location = new System.Drawing.Point(152, 22);
            this.SearchTb.Name = "SearchTb";
            this.SearchTb.Size = new System.Drawing.Size(294, 38);
            this.SearchTb.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Lucida Sans Unicode", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(297, 99);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(177, 34);
            this.label2.TabIndex = 13;
            this.label2.Text = "Players List";
            // 
            // UsersGridView1
            // 
            this.UsersGridView1.AllowUserToAddRows = false;
            this.UsersGridView1.AllowUserToDeleteRows = false;
            this.UsersGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.UsersGridView1.Location = new System.Drawing.Point(303, 136);
            this.UsersGridView1.Name = "UsersGridView1";
            this.UsersGridView1.ReadOnly = true;
            this.UsersGridView1.RowHeadersWidth = 51;
            this.UsersGridView1.RowTemplate.Height = 24;
            this.UsersGridView1.Size = new System.Drawing.Size(582, 392);
            this.UsersGridView1.TabIndex = 12;
            this.UsersGridView1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.UsersGridView1_MouseDoubleClick_1);
            // 
            // LeaderboardBtn
            // 
            this.LeaderboardBtn.Font = new System.Drawing.Font("Lucida Sans Unicode", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LeaderboardBtn.Location = new System.Drawing.Point(7, 184);
            this.LeaderboardBtn.Name = "LeaderboardBtn";
            this.LeaderboardBtn.Size = new System.Drawing.Size(188, 42);
            this.LeaderboardBtn.TabIndex = 11;
            this.LeaderboardBtn.Text = "Leaderboard";
            this.LeaderboardBtn.UseVisualStyleBackColor = true;
            this.LeaderboardBtn.Click += new System.EventHandler(this.LeaderboardBtn_Click);
            // 
            // DeleteBtn
            // 
            this.DeleteBtn.Font = new System.Drawing.Font("Lucida Sans Unicode", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DeleteBtn.Location = new System.Drawing.Point(7, 136);
            this.DeleteBtn.Name = "DeleteBtn";
            this.DeleteBtn.Size = new System.Drawing.Size(188, 42);
            this.DeleteBtn.TabIndex = 10;
            this.DeleteBtn.Text = "Delete Player";
            this.DeleteBtn.UseVisualStyleBackColor = true;
            this.DeleteBtn.Click += new System.EventHandler(this.DeleteBtn_Click_1);
            // 
            // BackBtn
            // 
            this.BackBtn.Font = new System.Drawing.Font("Lucida Sans Unicode", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BackBtn.Location = new System.Drawing.Point(7, 232);
            this.BackBtn.Name = "BackBtn";
            this.BackBtn.Size = new System.Drawing.Size(188, 42);
            this.BackBtn.TabIndex = 9;
            this.BackBtn.Text = "Log Out";
            this.BackBtn.UseVisualStyleBackColor = true;
            this.BackBtn.Click += new System.EventHandler(this.BackBtn_Click_1);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.PremiumRadioButton);
            this.groupBox2.Controls.Add(this.PlayerRadioButton);
            this.groupBox2.Font = new System.Drawing.Font("Lucida Sans Unicode", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(13, 67);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(927, 56);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "SELECT ONE";
            // 
            // PremiumRadioButton
            // 
            this.PremiumRadioButton.AutoSize = true;
            this.PremiumRadioButton.Font = new System.Drawing.Font("Lucida Sans Unicode", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PremiumRadioButton.Location = new System.Drawing.Point(355, 24);
            this.PremiumRadioButton.Name = "PremiumRadioButton";
            this.PremiumRadioButton.Size = new System.Drawing.Size(180, 27);
            this.PremiumRadioButton.TabIndex = 1;
            this.PremiumRadioButton.Text = "Premium Player";
            this.PremiumRadioButton.UseVisualStyleBackColor = true;
            this.PremiumRadioButton.CheckedChanged += new System.EventHandler(this.PremiumRadioButton_CheckedChanged);
            // 
            // PlayerRadioButton
            // 
            this.PlayerRadioButton.AutoSize = true;
            this.PlayerRadioButton.Font = new System.Drawing.Font("Lucida Sans Unicode", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PlayerRadioButton.Location = new System.Drawing.Point(201, 24);
            this.PlayerRadioButton.Name = "PlayerRadioButton";
            this.PlayerRadioButton.Size = new System.Drawing.Size(88, 27);
            this.PlayerRadioButton.TabIndex = 0;
            this.PlayerRadioButton.Text = "Player";
            this.PlayerRadioButton.UseVisualStyleBackColor = true;
            this.PlayerRadioButton.CheckedChanged += new System.EventHandler(this.PlayerRadioButton_CheckedChanged);
            // 
            // PremiumPanel
            // 
            this.PremiumPanel.Controls.Add(this.PrePlayerVeri);
            this.PremiumPanel.Controls.Add(this.groupBox3);
            this.PremiumPanel.Controls.Add(this.label3);
            this.PremiumPanel.Controls.Add(this.dataGridView2);
            this.PremiumPanel.Controls.Add(this.LeaderBtnPre);
            this.PremiumPanel.Controls.Add(this.DeleteBtnPre);
            this.PremiumPanel.Controls.Add(this.BackBtnPre);
            this.PremiumPanel.Location = new System.Drawing.Point(815, 28);
            this.PremiumPanel.Name = "PremiumPanel";
            this.PremiumPanel.Size = new System.Drawing.Size(27, 33);
            this.PremiumPanel.TabIndex = 6;
            this.PremiumPanel.Visible = false;
            // 
            // PrePlayerVeri
            // 
            this.PrePlayerVeri.Font = new System.Drawing.Font("Lucida Sans Unicode", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PrePlayerVeri.Location = new System.Drawing.Point(3, 258);
            this.PrePlayerVeri.Name = "PrePlayerVeri";
            this.PrePlayerVeri.Size = new System.Drawing.Size(188, 104);
            this.PrePlayerVeri.TabIndex = 21;
            this.PrePlayerVeri.Text = "Premium Player Verification";
            this.PrePlayerVeri.UseVisualStyleBackColor = true;
            this.PrePlayerVeri.Click += new System.EventHandler(this.PrePlayerVeri_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.SearchBtnPre);
            this.groupBox3.Controls.Add(this.SearchTxtPre);
            this.groupBox3.Font = new System.Drawing.Font("Lucida Sans Unicode", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(303, 31);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(625, 65);
            this.groupBox3.TabIndex = 20;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Search Player";
            // 
            // SearchBtnPre
            // 
            this.SearchBtnPre.Font = new System.Drawing.Font("Lucida Sans Unicode", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchBtnPre.Location = new System.Drawing.Point(452, 21);
            this.SearchBtnPre.Name = "SearchBtnPre";
            this.SearchBtnPre.Size = new System.Drawing.Size(130, 38);
            this.SearchBtnPre.TabIndex = 3;
            this.SearchBtnPre.Text = "Search";
            this.SearchBtnPre.UseVisualStyleBackColor = true;
            this.SearchBtnPre.Click += new System.EventHandler(this.SearchBtnPre_Click);
            // 
            // SearchTxtPre
            // 
            this.SearchTxtPre.Font = new System.Drawing.Font("Lucida Sans Unicode", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchTxtPre.Location = new System.Drawing.Point(165, 22);
            this.SearchTxtPre.Name = "SearchTxtPre";
            this.SearchTxtPre.Size = new System.Drawing.Size(281, 38);
            this.SearchTxtPre.TabIndex = 0;
            this.SearchTxtPre.TextChanged += new System.EventHandler(this.SearchTxtPre_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Lucida Sans Unicode", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(297, 99);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(313, 34);
            this.label3.TabIndex = 19;
            this.label3.Text = "Premium Players List";
            // 
            // dataGridView2
            // 
            this.dataGridView2.AllowUserToAddRows = false;
            this.dataGridView2.AllowUserToDeleteRows = false;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(303, 136);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.ReadOnly = true;
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(582, 392);
            this.dataGridView2.TabIndex = 18;
            this.dataGridView2.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.dataGridView2_MouseDoubleClick);
            // 
            // LeaderBtnPre
            // 
            this.LeaderBtnPre.Font = new System.Drawing.Font("Lucida Sans Unicode", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LeaderBtnPre.Location = new System.Drawing.Point(3, 194);
            this.LeaderBtnPre.Name = "LeaderBtnPre";
            this.LeaderBtnPre.Size = new System.Drawing.Size(188, 58);
            this.LeaderBtnPre.TabIndex = 17;
            this.LeaderBtnPre.Text = "Leaderboard";
            this.LeaderBtnPre.UseVisualStyleBackColor = true;
            this.LeaderBtnPre.Click += new System.EventHandler(this.LeaderBtnPre_Click);
            // 
            // DeleteBtnPre
            // 
            this.DeleteBtnPre.Font = new System.Drawing.Font("Lucida Sans Unicode", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DeleteBtnPre.Location = new System.Drawing.Point(3, 136);
            this.DeleteBtnPre.Name = "DeleteBtnPre";
            this.DeleteBtnPre.Size = new System.Drawing.Size(188, 52);
            this.DeleteBtnPre.TabIndex = 16;
            this.DeleteBtnPre.Text = "Delete Player";
            this.DeleteBtnPre.UseVisualStyleBackColor = true;
            this.DeleteBtnPre.Click += new System.EventHandler(this.DeleteBtnPre_Click);
            // 
            // BackBtnPre
            // 
            this.BackBtnPre.Font = new System.Drawing.Font("Lucida Sans Unicode", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BackBtnPre.Location = new System.Drawing.Point(3, 368);
            this.BackBtnPre.Name = "BackBtnPre";
            this.BackBtnPre.Size = new System.Drawing.Size(188, 53);
            this.BackBtnPre.TabIndex = 15;
            this.BackBtnPre.Text = "Log Out";
            this.BackBtnPre.UseVisualStyleBackColor = true;
            this.BackBtnPre.Click += new System.EventHandler(this.BackBtnPre_Click);
            // 
            // Admin_Dash
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(962, 712);
            this.Controls.Add(this.PremiumPanel);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.PlayerPanel);
            this.Controls.Add(this.label1);
            this.Name = "Admin_Dash";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin DashBoard";
            this.PlayerPanel.ResumeLayout(false);
            this.PlayerPanel.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.UsersGridView1)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.PremiumPanel.ResumeLayout(false);
            this.PremiumPanel.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel PlayerPanel;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button SearchBtn;
        private System.Windows.Forms.TextBox SearchTb;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView UsersGridView1;
        private System.Windows.Forms.Button LeaderboardBtn;
        private System.Windows.Forms.Button DeleteBtn;
        private System.Windows.Forms.Button BackBtn;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton PlayerRadioButton;
        private System.Windows.Forms.RadioButton PremiumRadioButton;
        private System.Windows.Forms.Panel PremiumPanel;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button SearchBtnPre;
        private System.Windows.Forms.TextBox SearchTxtPre;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Button LeaderBtnPre;
        private System.Windows.Forms.Button DeleteBtnPre;
        private System.Windows.Forms.Button BackBtnPre;
        private System.Windows.Forms.Button PrePlayerVeri;
    }
}