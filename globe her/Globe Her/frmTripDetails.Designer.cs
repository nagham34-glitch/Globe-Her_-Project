namespace Globe_Her
{
    partial class frmTripDetails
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.lblDates = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblSeatsAvailable = new System.Windows.Forms.Label();
            this.picTripImage = new System.Windows.Forms.PictureBox();
            this.rtxtDescription = new System.Windows.Forms.RichTextBox();
            this.rtxtItinerary = new System.Windows.Forms.RichTextBox();
            this.btnBookNow = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.fileSystemWatcher1 = new System.IO.FileSystemWatcher();
            this.lblTypeValue = new System.Windows.Forms.Label();
            this.lblDatesValue = new System.Windows.Forms.Label();
            this.lblPriceValue = new System.Windows.Forms.Label();
            this.lblSeatsValue = new System.Windows.Forms.Label();
            this.lblTitleValue = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picTripImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 18F);
            this.lblTitle.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblTitle.Location = new System.Drawing.Point(291, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(137, 29);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "عنوان الرحلة";
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblType.Location = new System.Drawing.Point(584, 56);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(56, 13);
            this.lblType.TabIndex = 1;
            this.lblType.Text = "نوع الرحلة ";
            // 
            // lblDates
            // 
            this.lblDates.AutoSize = true;
            this.lblDates.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblDates.Location = new System.Drawing.Point(606, 102);
            this.lblDates.Name = "lblDates";
            this.lblDates.Size = new System.Drawing.Size(35, 13);
            this.lblDates.TabIndex = 2;
            this.lblDates.Text = "التاريخ";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblPrice.Location = new System.Drawing.Point(606, 136);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(36, 13);
            this.lblPrice.TabIndex = 3;
            this.lblPrice.Text = "السعر";
            this.lblPrice.Click += new System.EventHandler(this.lblPrice_Click);
            // 
            // lblSeatsAvailable
            // 
            this.lblSeatsAvailable.AutoSize = true;
            this.lblSeatsAvailable.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblSeatsAvailable.Location = new System.Drawing.Point(560, 174);
            this.lblSeatsAvailable.Name = "lblSeatsAvailable";
            this.lblSeatsAvailable.Size = new System.Drawing.Size(78, 13);
            this.lblSeatsAvailable.TabIndex = 4;
            this.lblSeatsAvailable.Text = "المقاعد المتاحة";
            // 
            // picTripImage
            // 
            this.picTripImage.Location = new System.Drawing.Point(-2, 0);
            this.picTripImage.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picTripImage.Name = "picTripImage";
            this.picTripImage.Size = new System.Drawing.Size(147, 136);
            this.picTripImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picTripImage.TabIndex = 5;
            this.picTripImage.TabStop = false;
            this.picTripImage.Click += new System.EventHandler(this.picTripImage_Click);
            // 
            // rtxtDescription
            // 
            this.rtxtDescription.Location = new System.Drawing.Point(280, 171);
            this.rtxtDescription.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rtxtDescription.Name = "rtxtDescription";
            this.rtxtDescription.Size = new System.Drawing.Size(192, 56);
            this.rtxtDescription.TabIndex = 6;
            this.rtxtDescription.Text = "";
            // 
            // rtxtItinerary
            // 
            this.rtxtItinerary.Location = new System.Drawing.Point(280, 249);
            this.rtxtItinerary.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rtxtItinerary.Name = "rtxtItinerary";
            this.rtxtItinerary.Size = new System.Drawing.Size(192, 52);
            this.rtxtItinerary.TabIndex = 7;
            this.rtxtItinerary.Text = "";
            // 
            // btnBookNow
            // 
            this.btnBookNow.Location = new System.Drawing.Point(573, 258);
            this.btnBookNow.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnBookNow.Name = "btnBookNow";
            this.btnBookNow.Size = new System.Drawing.Size(81, 31);
            this.btnBookNow.TabIndex = 8;
            this.btnBookNow.Text = "احجزي الان";
            this.btnBookNow.UseVisualStyleBackColor = true;
            this.btnBookNow.Click += new System.EventHandler(this.btnBookNow_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(582, 313);
            this.btnBack.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(73, 30);
            this.btnBack.TabIndex = 9;
            this.btnBack.Text = "رجوع";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // fileSystemWatcher1
            // 
            this.fileSystemWatcher1.EnableRaisingEvents = true;
            this.fileSystemWatcher1.SynchronizingObject = this;
            // 
            // lblTypeValue
            // 
            this.lblTypeValue.Location = new System.Drawing.Point(573, 78);
            this.lblTypeValue.Name = "lblTypeValue";
            this.lblTypeValue.Size = new System.Drawing.Size(59, 14);
            this.lblTypeValue.TabIndex = 10;
            this.lblTypeValue.Text = "\"-\"";
            // 
            // lblDatesValue
            // 
            this.lblDatesValue.Location = new System.Drawing.Point(498, 122);
            this.lblDatesValue.Name = "lblDatesValue";
            this.lblDatesValue.Size = new System.Drawing.Size(135, 14);
            this.lblDatesValue.TabIndex = 12;
            this.lblDatesValue.Text = "\"-\"";
            // 
            // lblPriceValue
            // 
            this.lblPriceValue.Location = new System.Drawing.Point(562, 160);
            this.lblPriceValue.Name = "lblPriceValue";
            this.lblPriceValue.Size = new System.Drawing.Size(75, 14);
            this.lblPriceValue.TabIndex = 13;
            this.lblPriceValue.Text = "\"-\"";
            // 
            // lblSeatsValue
            // 
            this.lblSeatsValue.Location = new System.Drawing.Point(586, 196);
            this.lblSeatsValue.Name = "lblSeatsValue";
            this.lblSeatsValue.Size = new System.Drawing.Size(46, 14);
            this.lblSeatsValue.TabIndex = 14;
            this.lblSeatsValue.Text = "\"-\"";
            // 
            // lblTitleValue
            // 
            this.lblTitleValue.Font = new System.Drawing.Font("Tahoma", 14F);
            this.lblTitleValue.Location = new System.Drawing.Point(225, 56);
            this.lblTitleValue.Name = "lblTitleValue";
            this.lblTitleValue.Size = new System.Drawing.Size(183, 24);
            this.lblTitleValue.TabIndex = 15;
            this.lblTitleValue.Text = "\"-\"";
            this.lblTitleValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(391, 233);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 13);
            this.label1.TabIndex = 16;
            this.label1.Text = "البرنامج اليومي";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label2.Location = new System.Drawing.Point(405, 155);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 13);
            this.label2.TabIndex = 17;
            this.label2.Text = "وصف الرحلة";
            // 
            // frmTripDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(869, 437);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblTitleValue);
            this.Controls.Add(this.lblSeatsValue);
            this.Controls.Add(this.lblPriceValue);
            this.Controls.Add(this.lblDatesValue);
            this.Controls.Add(this.lblTypeValue);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnBookNow);
            this.Controls.Add(this.rtxtItinerary);
            this.Controls.Add(this.rtxtDescription);
            this.Controls.Add(this.picTripImage);
            this.Controls.Add(this.lblSeatsAvailable);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.lblDates);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.lblTitle);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frmTripDetails";
            this.Text = "frmTripDetails";
            this.Load += new System.EventHandler(this.frmTripDetails_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picTripImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblDates;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblSeatsAvailable;
        private System.Windows.Forms.PictureBox picTripImage;
        private System.Windows.Forms.RichTextBox rtxtDescription;
        private System.Windows.Forms.RichTextBox rtxtItinerary;
        private System.Windows.Forms.Button btnBookNow;
        private System.Windows.Forms.Button btnBack;
        private System.IO.FileSystemWatcher fileSystemWatcher1;
        private System.Windows.Forms.Label lblPriceValue;
        private System.Windows.Forms.Label lblDatesValue;
        private System.Windows.Forms.Label lblTypeValue;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTitleValue;
        private System.Windows.Forms.Label lblSeatsValue;
    }
}