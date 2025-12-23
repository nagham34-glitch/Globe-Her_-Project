using System;

namespace Globe_Her
{
    partial class frmDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDashboard));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnViewBooking = new System.Windows.Forms.Button();
            this.btnBrowseTrip = new System.Windows.Forms.Button();
            this.lblWelcome = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(960, 609);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click_2);
            // 
            // btnViewBooking
            // 
            this.btnViewBooking.BackColor = System.Drawing.Color.RosyBrown;
            this.btnViewBooking.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewBooking.Font = new System.Drawing.Font("Tahoma", 11F);
            this.btnViewBooking.ForeColor = System.Drawing.Color.Maroon;
            this.btnViewBooking.Location = new System.Drawing.Point(347, 484);
            this.btnViewBooking.Name = "btnViewBooking";
            this.btnViewBooking.Size = new System.Drawing.Size(266, 36);
            this.btnViewBooking.TabIndex = 7;
            this.btnViewBooking.Text = "من نحن_تواصل معنا";
            this.btnViewBooking.UseVisualStyleBackColor = false;
            this.btnViewBooking.Click += new System.EventHandler(this.btnContactUs_Click);
            // 
            // btnBrowseTrip
            // 
            this.btnBrowseTrip.BackColor = System.Drawing.Color.RosyBrown;
            this.btnBrowseTrip.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowseTrip.Font = new System.Drawing.Font("Tahoma", 11F);
            this.btnBrowseTrip.ForeColor = System.Drawing.Color.Maroon;
            this.btnBrowseTrip.Location = new System.Drawing.Point(347, 342);
            this.btnBrowseTrip.Name = "btnBrowseTrip";
            this.btnBrowseTrip.Size = new System.Drawing.Size(266, 39);
            this.btnBrowseTrip.TabIndex = 5;
            this.btnBrowseTrip.Text = " قائمة الرحلات";
            this.btnBrowseTrip.UseVisualStyleBackColor = false;
            this.btnBrowseTrip.Click += new System.EventHandler(this.btnTripsList_Click);
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblWelcome.Font = new System.Drawing.Font("Arial", 40F);
            this.lblWelcome.ForeColor = System.Drawing.Color.Maroon;
            this.lblWelcome.Location = new System.Drawing.Point(347, 230);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(128, 61);
            this.lblWelcome.TabIndex = 4;
            this.lblWelcome.Text = "مرحباً";
            // 
            // frmDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 609);
            this.Controls.Add(this.btnViewBooking);
            this.Controls.Add(this.btnBrowseTrip);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.pictureBox1);
            this.Name = "frmDashboard";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Text = "اللوحة الرئيسية_العالم لها";
            this.Load += new System.EventHandler(this.frmDashboard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void btnBrowseTrip_Click(object sender, EventArgs e)
        {
          
        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnViewBooking;
        private System.Windows.Forms.Button btnBrowseTrip;
        private System.Windows.Forms.Label lblWelcome;
    }
}