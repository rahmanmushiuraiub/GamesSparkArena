namespace Project1sTry
{
    partial class Payment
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
            this.label2 = new System.Windows.Forms.Label();
            this.BkashPanel = new System.Windows.Forms.Panel();
            this.VerifyButton = new System.Windows.Forms.Button();
            this.textTrx = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBkash = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.radioBkash = new System.Windows.Forms.RadioButton();
            this.radioCard = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.CardPanel = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.CardtextBox = new System.Windows.Forms.TextBox();
            this.CVVtextBox = new System.Windows.Forms.TextBox();
            this.VerifyButton2 = new System.Windows.Forms.Button();
            this.BkashPanel.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.CardPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Lucida Sans Unicode", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(243, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(320, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Pay 200 BDT for Subscription";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Lucida Sans Unicode", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(243, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "Select Payment Option : ";
            // 
            // BkashPanel
            // 
            this.BkashPanel.Controls.Add(this.VerifyButton);
            this.BkashPanel.Controls.Add(this.textTrx);
            this.BkashPanel.Controls.Add(this.label5);
            this.BkashPanel.Controls.Add(this.textBkash);
            this.BkashPanel.Controls.Add(this.label4);
            this.BkashPanel.Controls.Add(this.label3);
            this.BkashPanel.Location = new System.Drawing.Point(219, 230);
            this.BkashPanel.Name = "BkashPanel";
            this.BkashPanel.Size = new System.Drawing.Size(539, 214);
            this.BkashPanel.TabIndex = 2;
            this.BkashPanel.Visible = false;
            // 
            // VerifyButton
            // 
            this.VerifyButton.Font = new System.Drawing.Font("Lucida Sans Unicode", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.VerifyButton.Location = new System.Drawing.Point(290, 168);
            this.VerifyButton.Name = "VerifyButton";
            this.VerifyButton.Size = new System.Drawing.Size(161, 46);
            this.VerifyButton.TabIndex = 5;
            this.VerifyButton.Text = "Verify";
            this.VerifyButton.UseVisualStyleBackColor = true;
            this.VerifyButton.Click += new System.EventHandler(this.VerifyButton_Click);
            // 
            // textTrx
            // 
            this.textTrx.Font = new System.Drawing.Font("Lucida Sans Unicode", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textTrx.Location = new System.Drawing.Point(212, 89);
            this.textTrx.Name = "textTrx";
            this.textTrx.Size = new System.Drawing.Size(251, 27);
            this.textTrx.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Lucida Sans Unicode", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(3, 95);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 21);
            this.label5.TabIndex = 3;
            this.label5.Text = "TrxID : ";
            // 
            // textBkash
            // 
            this.textBkash.Font = new System.Drawing.Font("Lucida Sans Unicode", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBkash.Location = new System.Drawing.Point(212, 47);
            this.textBkash.Name = "textBkash";
            this.textBkash.Size = new System.Drawing.Size(251, 27);
            this.textBkash.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Lucida Sans Unicode", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(3, 53);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(191, 21);
            this.label4.TabIndex = 1;
            this.label4.Text = "Your bKash Number : ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Lucida Sans Unicode", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(3, 17);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(327, 21);
            this.label3.TabIndex = 0;
            this.label3.Text = "Admin bKash Number : 01756280758";
            // 
            // radioBkash
            // 
            this.radioBkash.AutoSize = true;
            this.radioBkash.Font = new System.Drawing.Font("Lucida Sans Unicode", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBkash.Location = new System.Drawing.Point(6, 11);
            this.radioBkash.Name = "radioBkash";
            this.radioBkash.Size = new System.Drawing.Size(81, 25);
            this.radioBkash.TabIndex = 3;
            this.radioBkash.Text = "bKash";
            this.radioBkash.UseVisualStyleBackColor = true;
            this.radioBkash.CheckedChanged += new System.EventHandler(this.radioBkash_CheckedChanged);
            // 
            // radioCard
            // 
            this.radioCard.AutoSize = true;
            this.radioCard.Font = new System.Drawing.Font("Lucida Sans Unicode", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioCard.Location = new System.Drawing.Point(139, 11);
            this.radioCard.Name = "radioCard";
            this.radioCard.Size = new System.Drawing.Size(113, 25);
            this.radioCard.TabIndex = 4;
            this.radioCard.Text = "VISA Card";
            this.radioCard.UseVisualStyleBackColor = true;
            this.radioCard.CheckedChanged += new System.EventHandler(this.radioCard_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioBkash);
            this.groupBox1.Controls.Add(this.radioCard);
            this.groupBox1.Location = new System.Drawing.Point(13, 117);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(617, 55);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            // 
            // CardPanel
            // 
            this.CardPanel.Controls.Add(this.VerifyButton2);
            this.CardPanel.Controls.Add(this.CVVtextBox);
            this.CardPanel.Controls.Add(this.CardtextBox);
            this.CardPanel.Controls.Add(this.label8);
            this.CardPanel.Controls.Add(this.label7);
            this.CardPanel.Controls.Add(this.label6);
            this.CardPanel.Location = new System.Drawing.Point(12, 199);
            this.CardPanel.Name = "CardPanel";
            this.CardPanel.Size = new System.Drawing.Size(180, 245);
            this.CardPanel.TabIndex = 6;
            this.CardPanel.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Lucida Sans Unicode", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(2, 14);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(387, 21);
            this.label6.TabIndex = 1;
            this.label6.Text = "Admin Card Number : 4270 3289 5247 6217";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Lucida Sans Unicode", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(3, 55);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(176, 21);
            this.label7.TabIndex = 2;
            this.label7.Text = "Your Card Number :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Lucida Sans Unicode", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(4, 96);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(54, 21);
            this.label8.TabIndex = 3;
            this.label8.Text = "CVV :";
            // 
            // CardtextBox
            // 
            this.CardtextBox.Font = new System.Drawing.Font("Lucida Sans Unicode", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CardtextBox.Location = new System.Drawing.Point(195, 55);
            this.CardtextBox.Name = "CardtextBox";
            this.CardtextBox.Size = new System.Drawing.Size(237, 27);
            this.CardtextBox.TabIndex = 4;
            // 
            // CVVtextBox
            // 
            this.CVVtextBox.Font = new System.Drawing.Font("Lucida Sans Unicode", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CVVtextBox.Location = new System.Drawing.Point(195, 96);
            this.CVVtextBox.Name = "CVVtextBox";
            this.CVVtextBox.Size = new System.Drawing.Size(237, 27);
            this.CVVtextBox.TabIndex = 5;
            // 
            // VerifyButton2
            // 
            this.VerifyButton2.Font = new System.Drawing.Font("Lucida Sans Unicode", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.VerifyButton2.Location = new System.Drawing.Point(320, 168);
            this.VerifyButton2.Name = "VerifyButton2";
            this.VerifyButton2.Size = new System.Drawing.Size(121, 47);
            this.VerifyButton2.TabIndex = 6;
            this.VerifyButton2.Text = "Verify";
            this.VerifyButton2.UseVisualStyleBackColor = true;
            this.VerifyButton2.Click += new System.EventHandler(this.VerifyButton2_Click);
            // 
            // Payment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(797, 489);
            this.Controls.Add(this.CardPanel);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.BkashPanel);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Payment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Payment";
            this.Load += new System.EventHandler(this.Payment_Load);
            this.BkashPanel.ResumeLayout(false);
            this.BkashPanel.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.CardPanel.ResumeLayout(false);
            this.CardPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel BkashPanel;
        private System.Windows.Forms.RadioButton radioBkash;
        private System.Windows.Forms.RadioButton radioCard;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button VerifyButton;
        private System.Windows.Forms.TextBox textTrx;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBkash;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Panel CardPanel;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox CVVtextBox;
        private System.Windows.Forms.TextBox CardtextBox;
        private System.Windows.Forms.Button VerifyButton2;
    }
}