namespace Globe_Her
{
    partial class frmTripsList
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.Container components = null;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTripsList));
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.picSearchIcon = new System.Windows.Forms.PictureBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.flpMainFilters = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAll = new System.Windows.Forms.Button();
            this.btnExplore = new System.Windows.Forms.Button();
            this.btnActivity = new System.Windows.Forms.Button();
            this.btnReligious = new System.Windows.Forms.Button();
            this.FlpTripsContainer = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSearchIcon)).BeginInit();
            this.flpMainFilters.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.pnlHeader.Controls.Add(this.lblPageTitle);
            this.pnlHeader.Controls.Add(this.picSearchIcon);
            this.pnlHeader.Controls.Add(this.txtSearch);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1215, 77);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Click += new System.EventHandler(this.frmTripsList_Load);
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Arial", 23F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.White;
            this.lblPageTitle.Location = new System.Drawing.Point(585, 9);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(175, 36);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = " اكتشفي رحلاتنا";
            // 
            // picSearchIcon
            // 
            this.picSearchIcon.BackColor = System.Drawing.Color.Transparent;
            this.picSearchIcon.Image = ((System.Drawing.Image)(resources.GetObject("picSearchIcon.Image")));
            this.picSearchIcon.Location = new System.Drawing.Point(237, 54);
            this.picSearchIcon.Name = "picSearchIcon";
            this.picSearchIcon.Size = new System.Drawing.Size(20, 20);
            this.picSearchIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSearchIcon.TabIndex = 2;
            this.picSearchIcon.TabStop = false;
            this.picSearchIcon.Click += new System.EventHandler(this.picSearchIcon_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Location = new System.Drawing.Point(1, 54);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(240, 20);
            this.txtSearch.TabIndex = 1;
            // 
            // flpMainFilters
            // 
            this.flpMainFilters.AutoSize = true;
            this.flpMainFilters.BackColor = System.Drawing.Color.Transparent;
            this.flpMainFilters.Controls.Add(this.btnAll);
            this.flpMainFilters.Controls.Add(this.btnExplore);
            this.flpMainFilters.Controls.Add(this.btnActivity);
            this.flpMainFilters.Controls.Add(this.btnReligious);
            this.flpMainFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpMainFilters.Location = new System.Drawing.Point(0, 77);
            this.flpMainFilters.Name = "flpMainFilters";
            this.flpMainFilters.Size = new System.Drawing.Size(1215, 42);
            this.flpMainFilters.TabIndex = 10;
            this.flpMainFilters.Paint += new System.Windows.Forms.PaintEventHandler(this.flpMainFilters_Paint);
            // 
            // btnAll
            // 
            this.btnAll.BackColor = System.Drawing.Color.Snow;
            this.btnAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAll.Location = new System.Drawing.Point(1133, 3);
            this.btnAll.Name = "btnAll";
            this.btnAll.Size = new System.Drawing.Size(79, 36);
            this.btnAll.TabIndex = 7;
            this.btnAll.Text = "الكل";
            this.btnAll.UseVisualStyleBackColor = false;
            this.btnAll.Click += new System.EventHandler(this.btnAll_Click);
            // 
            // btnExplore
            // 
            this.btnExplore.BackColor = System.Drawing.Color.Snow;
            this.btnExplore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExplore.Location = new System.Drawing.Point(998, 3);
            this.btnExplore.Name = "btnExplore";
            this.btnExplore.Size = new System.Drawing.Size(129, 36);
            this.btnExplore.TabIndex = 8;
            this.btnExplore.Text = "استكشافية";
            this.btnExplore.UseVisualStyleBackColor = false;
            this.btnExplore.Click += new System.EventHandler(this.btnExplore_Click);
            // 
            // btnActivity
            // 
            this.btnActivity.BackColor = System.Drawing.Color.Snow;
            this.btnActivity.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActivity.Location = new System.Drawing.Point(913, 3);
            this.btnActivity.Name = "btnActivity";
            this.btnActivity.Size = new System.Drawing.Size(79, 36);
            this.btnActivity.TabIndex = 9;
            this.btnActivity.Text = "ترفيهية";
            this.btnActivity.UseVisualStyleBackColor = false;
            this.btnActivity.Click += new System.EventHandler(this.btnFun_Click);
            // 
            // btnReligious
            // 
            this.btnReligious.BackColor = System.Drawing.Color.Snow;
            this.btnReligious.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReligious.Location = new System.Drawing.Point(826, 3);
            this.btnReligious.Name = "btnReligious";
            this.btnReligious.Size = new System.Drawing.Size(81, 36);
            this.btnReligious.TabIndex = 10;
            this.btnReligious.Text = "دينية";
            this.btnReligious.UseVisualStyleBackColor = false;
            this.btnReligious.Click += new System.EventHandler(this.btnReligious_Click);
            // 
            // flpTripsContainer
            // 
            this.FlpTripsContainer.BackColor = System.Drawing.Color.Purple;
            this.FlpTripsContainer.Location = new System.Drawing.Point(12, 122);
            this.FlpTripsContainer.Name = "flpTripsContainer";
            this.FlpTripsContainer.Size = new System.Drawing.Size(1200, 615);
            this.FlpTripsContainer.TabIndex = 15;
            // 
            // frmTripsList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(1215, 749);
            this.Controls.Add(this.FlpTripsContainer);
            this.Controls.Add(this.flpMainFilters);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.Name = "frmTripsList";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Text = "frmTripsList";
            this.Load += new System.EventHandler(this.frmTripsList_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSearchIcon)).EndInit();
            this.flpMainFilters.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.PictureBox picSearchIcon;
        private System.Windows.Forms.FlowLayoutPanel flpMainFilters;
        private System.Windows.Forms.Button btnExplore;
        private System.Windows.Forms.Button btnActivity;
        private System.Windows.Forms.Button btnReligious;
       

        public System.Windows.Forms.FlowLayoutPanel FlpTripsContainer { get => flpTripsContainer; set => flpTripsContainer = value; }
    }
}
// دالة عرض الرحلات على شكل كروت كروت
private List<TripData> LoadAndDisplayTrips(string filterType)
{
    // حماية إضافية وقت التصميم
    if (LicenseManager.UsageMode == LicenseUsageMode.DesignTime)
        return new List<TripData>();

    // في التصميم flpTripsContainer
    FlowLayoutPanel container = flpTripsContainer;

    // 💡💡💡 ابدأ الإضافة من هنا 💡💡💡
    if (container == null)
    {
        // منع الخطأ والرجوع في حال لم يتم تهيئة الكائن بعد
        return new List<TripData>();
    }
    // 💡💡💡 انتهت الإضافة 💡💡💡

   
    List<TripData> trips = GetTripData();

    foreach (var trip in trips)
    {
        // ... باقي الكود
    }

    return trips;
}