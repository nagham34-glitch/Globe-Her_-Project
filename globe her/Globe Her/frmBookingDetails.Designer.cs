namespace Globe_Her
{
    partial class frmBookingDetails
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
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.btnCancelBooking = new System.Windows.Forms.Button();
            this.btnUpdateBooking = new System.Windows.Forms.Button();
            this.lblTotalCost = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbPaymentStatus = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtEmergencyContact = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.nudSeats = new System.Windows.Forms.NumericUpDown();
            this.lblSeatsAvailable = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSeats)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.splitContainer2.Panel1.Controls.Add(this.btnCancelBooking);
            this.splitContainer2.Panel1.Controls.Add(this.btnUpdateBooking);
            this.splitContainer2.Panel1.Controls.Add(this.lblTotalCost);
            this.splitContainer2.Panel1.Controls.Add(this.label5);
            this.splitContainer2.Panel1.Controls.Add(this.cmbPaymentStatus);
            this.splitContainer2.Panel1.Controls.Add(this.label3);
            this.splitContainer2.Panel1.Controls.Add(this.txtEmergencyContact);
            this.splitContainer2.Panel1.Controls.Add(this.label2);
            this.splitContainer2.Panel1.Controls.Add(this.nudSeats);
            this.splitContainer2.Panel1.Controls.Add(this.lblSeatsAvailable);
            this.splitContainer2.Panel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.splitContainer2.Panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.splitContainer2_Panel1_Paint);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.splitContainer2.Panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.splitContainer2_Panel2_Paint);
            this.splitContainer2.Size = new System.Drawing.Size(939, 596);
            this.splitContainer2.SplitterDistance = 313;
            this.splitContainer2.TabIndex = 0;
            // 
            // btnCancelBooking
            // 
            this.btnCancelBooking.Location = new System.Drawing.Point(74, 393);
            this.btnCancelBooking.Name = "btnCancelBooking";
            this.btnCancelBooking.Size = new System.Drawing.Size(136, 48);
            this.btnCancelBooking.TabIndex = 10;
            this.btnCancelBooking.Text = "إلغاء الحجز";
            this.btnCancelBooking.UseVisualStyleBackColor = true;
            this.btnCancelBooking.Click += new System.EventHandler(this.btnCancelBooking_Click);
            // 
            // btnUpdateBooking
            // 
            this.btnUpdateBooking.Location = new System.Drawing.Point(74, 339);
            this.btnUpdateBooking.Name = "btnUpdateBooking";
            this.btnUpdateBooking.Size = new System.Drawing.Size(136, 48);
            this.btnUpdateBooking.TabIndex = 9;
            this.btnUpdateBooking.Text = "تعديل وتحديث";
            this.btnUpdateBooking.UseVisualStyleBackColor = true;
            this.btnUpdateBooking.Click += new System.EventHandler(this.btnUpdateBooking_Click);
            // 
            // lblTotalCost
            // 
            this.lblTotalCost.AutoSize = true;
            this.lblTotalCost.BackColor = System.Drawing.Color.White;
            this.lblTotalCost.Font = new System.Drawing.Font("Arial", 13F);
            this.lblTotalCost.ForeColor = System.Drawing.Color.Black;
            this.lblTotalCost.Location = new System.Drawing.Point(114, 244);
            this.lblTotalCost.Name = "lblTotalCost";
            this.lblTotalCost.Size = new System.Drawing.Size(24, 25);
            this.lblTotalCost.TabIndex = 8;
            this.lblTotalCost.Text = "0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 13F);
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(12, 244);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(110, 25);
            this.label5.TabIndex = 7;
            this.label5.Text = "إجمالي التكلفة";
            // 
            // cmbPaymentStatus
            // 
            this.cmbPaymentStatus.FormattingEnabled = true;
            this.cmbPaymentStatus.Items.AddRange(new object[] {
            "Pending ",
            "Paid",
            "Canceled"});
            this.cmbPaymentStatus.Location = new System.Drawing.Point(114, 182);
            this.cmbPaymentStatus.Name = "cmbPaymentStatus";
            this.cmbPaymentStatus.Size = new System.Drawing.Size(121, 24);
            this.cmbPaymentStatus.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 13F);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(12, 183);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 25);
            this.label3.TabIndex = 4;
            this.label3.Text = "حالة الدفع";
            // 
            // txtEmergencyContact
            // 
            this.txtEmergencyContact.Location = new System.Drawing.Point(114, 114);
            this.txtEmergencyContact.Name = "txtEmergencyContact";
            this.txtEmergencyContact.Size = new System.Drawing.Size(120, 24);
            this.txtEmergencyContact.TabIndex = 3;
            this.txtEmergencyContact.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 13F);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(12, 114);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "رقم الهاتف";
            // 
            // nudSeats
            // 
            this.nudSeats.Location = new System.Drawing.Point(114, 52);
            this.nudSeats.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudSeats.Name = "nudSeats";
            this.nudSeats.Size = new System.Drawing.Size(120, 24);
            this.nudSeats.TabIndex = 1;
            this.nudSeats.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudSeats.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // lblSeatsAvailable
            // 
            this.lblSeatsAvailable.AutoSize = true;
            this.lblSeatsAvailable.Font = new System.Drawing.Font("Arial", 13F);
            this.lblSeatsAvailable.ForeColor = System.Drawing.Color.White;
            this.lblSeatsAvailable.Location = new System.Drawing.Point(12, 52);
            this.lblSeatsAvailable.Name = "lblSeatsAvailable";
            this.lblSeatsAvailable.Size = new System.Drawing.Size(93, 25);
            this.lblSeatsAvailable.TabIndex = 0;
            this.lblSeatsAvailable.Text = "عدد المقاعد";
            // 
            // frmBookingDetails
            // 
            this.ClientSize = new System.Drawing.Size(939, 596);
            this.Controls.Add(this.splitContainer2);
            this.Name = "frmBookingDetails";
            this.RightToLeftLayout = true;
            this.Load += new System.EventHandler(this.frmBookingDetails_Load);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudSeats)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

     //  private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.Label lblSeatsAvailable;
        private System.Windows.Forms.TextBox txtEmergencyContact;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudSeats;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnCancelBooking;
        private System.Windows.Forms.Button btnUpdateBooking;
        private System.Windows.Forms.Label lblTotalCost;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbPaymentStatus;
    }
}