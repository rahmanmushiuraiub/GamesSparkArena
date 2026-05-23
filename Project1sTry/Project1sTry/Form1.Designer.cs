namespace Project1sTry
{
    partial class LOGIN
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
            this.components = new System.ComponentModel.Container();
            this.loginLbl = new System.Windows.Forms.Label();
            this.Txt_Username = new System.Windows.Forms.TextBox();
            this.PanelUser = new System.Windows.Forms.Panel();
            this.Txt_Pass = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.SignInBtn = new System.Windows.Forms.Button();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.errorProvider2 = new System.Windows.Forms.ErrorProvider(this.components);
            this.CharLbl = new System.Windows.Forms.Label();
            this.AdminRadio = new System.Windows.Forms.RadioButton();
            this.UserRadio = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.FeedBacker_Radio = new System.Windows.Forms.RadioButton();
            this.errorProvider3 = new System.Windows.Forms.ErrorProvider(this.components);
            this.linkLabel2 = new System.Windows.Forms.LinkLabel();
            this.ShowCheck = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider2)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider3)).BeginInit();
            this.SuspendLayout();
            // 
            // loginLbl
            // 
            this.loginLbl.AutoSize = true;
            this.loginLbl.Font = new System.Drawing.Font("Lucida Sans Unicode", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loginLbl.Location = new System.Drawing.Point(383, 80);
            this.loginLbl.Name = "loginLbl";
            this.loginLbl.Size = new System.Drawing.Size(365, 28);
            this.loginLbl.TabIndex = 0;
            this.loginLbl.Text = "Please Login to Your Account";
            // 
            // Txt_Username
            // 
            this.Txt_Username.BackColor = System.Drawing.SystemColors.Control;
            this.Txt_Username.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Txt_Username.Font = new System.Drawing.Font("Lucida Sans Unicode", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txt_Username.Location = new System.Drawing.Point(388, 166);
            this.Txt_Username.Name = "Txt_Username";
            this.Txt_Username.Size = new System.Drawing.Size(351, 36);
            this.Txt_Username.TabIndex = 0;
            this.Txt_Username.Text = "Email";
            this.Txt_Username.MouseClick += new System.Windows.Forms.MouseEventHandler(this.Txt_Username_MouseClick);
            this.Txt_Username.TextChanged += new System.EventHandler(this.Txt_Username_TextChanged);
            this.Txt_Username.Leave += new System.EventHandler(this.Txt_Username_Leave);
            // 
            // PanelUser
            // 
            this.PanelUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.PanelUser.Location = new System.Drawing.Point(388, 198);
            this.PanelUser.Name = "PanelUser";
            this.PanelUser.Size = new System.Drawing.Size(351, 10);
            this.PanelUser.TabIndex = 2;
            // 
            // Txt_Pass
            // 
            this.Txt_Pass.BackColor = System.Drawing.SystemColors.Control;
            this.Txt_Pass.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Txt_Pass.Font = new System.Drawing.Font("Lucida Sans Unicode", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txt_Pass.Location = new System.Drawing.Point(388, 270);
            this.Txt_Pass.Name = "Txt_Pass";
            this.Txt_Pass.Size = new System.Drawing.Size(351, 36);
            this.Txt_Pass.TabIndex = 1;
            this.Txt_Pass.Text = "Password";
            this.Txt_Pass.MouseClick += new System.Windows.Forms.MouseEventHandler(this.Txt_Pass_MouseClick);
            this.Txt_Pass.Leave += new System.EventHandler(this.Txt_Pass_Leave);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.panel2.Location = new System.Drawing.Point(388, 296);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(351, 10);
            this.panel2.TabIndex = 4;
            // 
            // SignInBtn
            // 
            this.SignInBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.SignInBtn.Font = new System.Drawing.Font("Lucida Sans Unicode", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SignInBtn.Location = new System.Drawing.Point(388, 488);
            this.SignInBtn.Name = "SignInBtn";
            this.SignInBtn.Size = new System.Drawing.Size(351, 58);
            this.SignInBtn.TabIndex = 3;
            this.SignInBtn.Text = "SIGN IN";
            this.SignInBtn.UseVisualStyleBackColor = false;
            this.SignInBtn.Click += new System.EventHandler(this.SignInBtn_Click);
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Font = new System.Drawing.Font("Lucida Sans Unicode", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel1.LinkColor = System.Drawing.Color.Blue;
            this.linkLabel1.Location = new System.Drawing.Point(384, 569);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(356, 21);
            this.linkLabel1.TabIndex = 6;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Not A Game Spark Arena User? Click Here";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // errorProvider2
            // 
            this.errorProvider2.ContainerControl = this;
            // 
            // CharLbl
            // 
            this.CharLbl.AutoSize = true;
            this.CharLbl.Font = new System.Drawing.Font("Lucida Sans Unicode", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CharLbl.Location = new System.Drawing.Point(383, 371);
            this.CharLbl.Name = "CharLbl";
            this.CharLbl.Size = new System.Drawing.Size(143, 28);
            this.CharLbl.TabIndex = 7;
            this.CharLbl.Text = "Login as a ";
            this.CharLbl.Click += new System.EventHandler(this.CharLbl_Click);
            // 
            // AdminRadio
            // 
            this.AdminRadio.AutoSize = true;
            this.AdminRadio.Font = new System.Drawing.Font("Lucida Sans Unicode", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminRadio.Location = new System.Drawing.Point(6, 21);
            this.AdminRadio.Name = "AdminRadio";
            this.AdminRadio.Size = new System.Drawing.Size(85, 25);
            this.AdminRadio.TabIndex = 8;
            this.AdminRadio.TabStop = true;
            this.AdminRadio.Text = "Admin";
            this.AdminRadio.UseVisualStyleBackColor = true;
            // 
            // UserRadio
            // 
            this.UserRadio.AutoSize = true;
            this.UserRadio.Font = new System.Drawing.Font("Lucida Sans Unicode", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UserRadio.Location = new System.Drawing.Point(125, 21);
            this.UserRadio.Name = "UserRadio";
            this.UserRadio.Size = new System.Drawing.Size(81, 25);
            this.UserRadio.TabIndex = 9;
            this.UserRadio.TabStop = true;
            this.UserRadio.Text = "Player";
            this.UserRadio.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.FeedBacker_Radio);
            this.groupBox1.Controls.Add(this.AdminRadio);
            this.groupBox1.Controls.Add(this.UserRadio);
            this.groupBox1.Location = new System.Drawing.Point(388, 402);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(423, 56);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Leave += new System.EventHandler(this.groupBox1_Leave);
            // 
            // FeedBacker_Radio
            // 
            this.FeedBacker_Radio.AutoSize = true;
            this.FeedBacker_Radio.Font = new System.Drawing.Font("Lucida Sans Unicode", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FeedBacker_Radio.Location = new System.Drawing.Point(223, 21);
            this.FeedBacker_Radio.Name = "FeedBacker_Radio";
            this.FeedBacker_Radio.Size = new System.Drawing.Size(159, 25);
            this.FeedBacker_Radio.TabIndex = 10;
            this.FeedBacker_Radio.TabStop = true;
            this.FeedBacker_Radio.Text = "Premium Player";
            this.FeedBacker_Radio.UseVisualStyleBackColor = true;
            // 
            // errorProvider3
            // 
            this.errorProvider3.ContainerControl = this;
            // 
            // linkLabel2
            // 
            this.linkLabel2.AutoSize = true;
            this.linkLabel2.Font = new System.Drawing.Font("Lucida Sans Unicode", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel2.LinkColor = System.Drawing.Color.Blue;
            this.linkLabel2.Location = new System.Drawing.Point(384, 340);
            this.linkLabel2.Name = "linkLabel2";
            this.linkLabel2.Size = new System.Drawing.Size(245, 21);
            this.linkLabel2.TabIndex = 8;
            this.linkLabel2.TabStop = true;
            this.linkLabel2.Text = "Forgot Password? Click Here";
            this.linkLabel2.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel2_LinkClicked);
            // 
            // ShowCheck
            // 
            this.ShowCheck.AutoSize = true;
            this.ShowCheck.Font = new System.Drawing.Font("Lucida Sans Unicode", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ShowCheck.Location = new System.Drawing.Point(388, 313);
            this.ShowCheck.Name = "ShowCheck";
            this.ShowCheck.Size = new System.Drawing.Size(143, 22);
            this.ShowCheck.TabIndex = 9;
            this.ShowCheck.Text = "Show Password";
            this.ShowCheck.UseVisualStyleBackColor = true;
            this.ShowCheck.CheckedChanged += new System.EventHandler(this.ShowCheck_CheckedChanged);
            // 
            // LOGIN
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(933, 668);
            this.Controls.Add(this.ShowCheck);
            this.Controls.Add(this.linkLabel2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.CharLbl);
            this.Controls.Add(this.linkLabel1);
            this.Controls.Add(this.SignInBtn);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.Txt_Pass);
            this.Controls.Add(this.PanelUser);
            this.Controls.Add(this.Txt_Username);
            this.Controls.Add(this.loginLbl);
            this.Name = "LOGIN";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LOGIN";
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider2)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label loginLbl;
        private System.Windows.Forms.TextBox Txt_Username;
        private System.Windows.Forms.Panel PanelUser;
        private System.Windows.Forms.TextBox Txt_Pass;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button SignInBtn;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.ErrorProvider errorProvider2;
        private System.Windows.Forms.Label CharLbl;
        private System.Windows.Forms.RadioButton UserRadio;
        private System.Windows.Forms.RadioButton AdminRadio;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ErrorProvider errorProvider3;
        private System.Windows.Forms.RadioButton FeedBacker_Radio;
        private System.Windows.Forms.LinkLabel linkLabel2;
        private System.Windows.Forms.CheckBox ShowCheck;
    }
}

