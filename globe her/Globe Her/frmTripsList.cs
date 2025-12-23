using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Globe_Her
{
    public partial class frmTripsList : Form
    {
        private PictureBox pictureBox2;
        private Panel panel2;
        private Label label7;
        private RichTextBox richTextBox3;
        private Label label8;
        private Label label9;
        private Label label10;
        private FlowLayoutPanel flowLayoutPanel2;
        private PictureBox pictureBox13;
        private PictureBox pictureBox14;
        private PictureBox pictureBox15;
        private PictureBox pictureBox16;
        private PictureBox pictureBox17;
        private PictureBox pictureBox18;
        private Label label2;
        private RichTextBox richTextBox2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Panel panel1;
        private FlowLayoutPanel flpTripsContainer;
        private PictureBox pictureBox8;
        private PictureBox pictureBox9;
        private PictureBox pictureBox10;
        private PictureBox pictureBox11;
        private PictureBox pictureBox12;
        private Panel pnlHeader;
        private Label label1;
        private PictureBox pictureBox1;
        private TextBox textBox1;
        private FlowLayoutPanel flpMainFilters;
        private FlowLayoutPanel flpRatpingSatars;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private PictureBox pictureBox6;
        private PictureBox pictureBox7;
        private Label label6;
        private RichTextBox richTextBox1;
        private Label lblRating;
        private Label lblPrice;
        private Label label11;
        private PictureBox pictureBox19;
        private Panel pnlCardTemplate;
        private Button btnActivity;
        private Button btnExplore;
        private Button btnReligious;
        

        // ====== كلاس بيانات الرحلة (نستخدمه لتغذية الكروت) ======
        private class TripData
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Type { get; set; }
            public decimal Price { get; set; }
            public string Rating { get; set; }
            public string ImagePath { get; set; }
        }

        public frmTripsList()
        {
           InitializeComponent();
            if (!this.DesignMode)

            // ربط الأحداث هنا عشان نضمن أنها شغالة حتى لو الـDesigner لخبط
                this.Load += frmTripsList_Load;

            // أزرار الفلترة في يمين الفورم (الكل – استكشافية – ترفيهية – دينية)
           
            btnExplore.Click += btnExplore_Click;
            btnActivity.Click += btnFun_Click;
            btnReligious.Click += btnReligious_Click;
        }

        // ====== دالة جلب الرحلات من قاعدة البيانات مع الفلترة ======
        private List<TripData> GetTripsData(string filterType)
        {
            try
            {
                using (var db = new GlibeHerDB1Entities())
                {
                    var query = db.Trips.AsQueryable();

                    // لو فيه فلترة بنوع الرحلة
                    if (!string.IsNullOrEmpty(filterType) && filterType != "الكل")
                    {
                        query = query.Where(t => t.Type == filterType);
                    }

                    // تحويل نتائج Trips إلى TripData
                    var trips = query
                        .Select(t => new TripData
                        {
                            Id = t.TripID,
                            Title = t.Title,
                            Type = t.Type,
                            Price = t.Price,
                            Rating = "",            // حالياً بدون تقييم
                            ImagePath = t.ImagePath // تأكد المسار موجود في القاعدة
                        })
                        .ToList();

                    return trips;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء جلب الرحلات من قاعدة البيانات.\n\n" + ex.Message,
                                "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new List<TripData>();
            }
        }

        // ====== دالة عرض الرحلات على شكل كروت ======
        private void LoadAndDisplayTrips(string filterType)
        {


            FlowLayoutPanel container = flpTripsContainer;


        


            List<TripData> trips = GetTripsData(filterType);

            foreach (var trip in trips)
            {
                // == بانيل الكرت ==
                Panel card = new Panel
                {
                    Width = 250,
                    Height = 350,
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(10)
                };

                // == صورة الرحلة ==
                PictureBox pic = new PictureBox
                {
                    Size = new Size(250, 200),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Dock = DockStyle.Top
                };

                if (!string.IsNullOrEmpty(trip.ImagePath))
                {
                    try
                    {
                        pic.ImageLocation = trip.ImagePath;
                    }
                    catch
                    {
                        // لو في مشكلة في الصورة نتجاهل بدون كسر البرنامج
                    }
                }
                card.Controls.Add(pic);

                // == عنوان الرحلة ==
                Label title = new Label
                {
                    Text = trip.Title,
                    Font = new Font("Tahoma", 12, FontStyle.Bold),
                    AutoSize = false,
                    Width = 230,
                    Height = 40,
                    Location = new Point(10, 210),
                    TextAlign = ContentAlignment.MiddleRight
                };
                card.Controls.Add(title);

                // == نوع الرحلة ==
                Label typeLbl = new Label
                {
                    Text = "النوع: " + trip.Type,
                    Font = new Font("Tahoma", 10),
                    Location = new Point(10, 250),
                    AutoSize = true
                };
                card.Controls.Add(typeLbl);

                // == السعر ==
                Label price = new Label
                {
                    Text = "السعر: " + trip.Price.ToString("0.00") + " $",
                    Font = new Font("Tahoma", 10),
                    Location = new Point(10, 270),
                    AutoSize = true
                };
                card.Controls.Add(price);

                // == (اختياري) التقييم ==
                if (!string.IsNullOrEmpty(trip.Rating))
                {
                    Label rate = new Label
                    {
                        Text = "التقييم: " + trip.Rating,
                        Font = new Font("Tahoma", 10),
                        Location = new Point(10, 290),
                        AutoSize = true
                    };
                    card.Controls.Add(rate);
                }

                // == زر التفاصيل ==
                Button btnDetails = new Button
                {
                    Text = "تفاصيل",
                    Tag = trip.Id,   // نخزن TripID في الـTag
                    Width = 80,
                    Height = 30,
                    Location = new Point(150, 310)
                };
                btnDetails.Click += BtnDetails_Click;
                card.Controls.Add(btnDetails);

            
                // إضافة الكرت للحاوية
                flpTripsContainer.Controls.Add(card);
            }
        }

       
        
            // ====== زر تفاصيل الرحلة (لكل كرت ديناميكياً) ======
            private void BtnDetails_Click(object sender, EventArgs e)
            {

                // التأكد من أن الكائن الذي ضُغط هو زر
                Button clickedButton = sender as Button;

                // التأكد من أن الزر يحتوي على رقم الرحلة في خاصية Tag
                if (clickedButton != null && clickedButton.Tag is int tripId)
                {
                    // 1. فتح نموذج تفاصيل الرحلة (frmTripDetails)
                    frmTripDetails detailsForm = new frmTripDetails(tripId);

                    // 2. عرض النموذج كصندوق حوار (يمنع التفاعل مع القائمة حتى يتم إغلاقه)
                    detailsForm.ShowDialog();
                }
            }
        

        // ====== حدث تحميل الفورم ======
        private void frmTripsList_Load(object sender, EventArgs e)
        {

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            // عند فتح الصفحة نعرض كل الرحلات
           // LoadAndDisplayTrips("الكل");
        }

        // ====== أحداث أزرار الفلترة ======

        private void btnAll_Click(object sender, EventArgs e)
        {
           // MessageBox.Show("Hello");
            LoadAndDisplayTrips("الكل");

        }

        private void btnExplore_Click(object sender, EventArgs e)
        {
            LoadAndDisplayTrips("استكشافية");
        }

        private void btnFun_Click(object sender, EventArgs e)
        {
            LoadAndDisplayTrips("ترفيهية");
        }

        private void btnReligious_Click(object sender, EventArgs e)
        {
            LoadAndDisplayTrips("دينية");
        }

        // ====== باقي الأحداث الفارغة اللي أنشأها الـDesigner نخليها فاضية ======

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void btnDetailsMakkah_Click(object sender, EventArgs e)
        {

        }

        private void btnDetailsBali_Click(object sender, EventArgs e)
        {

        }

        private void btnDetailsSocotra_Click(object sender, EventArgs e)
        {

        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTripsList));
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.richTextBox3 = new System.Windows.Forms.RichTextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            this.pictureBox13 = new System.Windows.Forms.PictureBox();
            this.pictureBox14 = new System.Windows.Forms.PictureBox();
            this.pictureBox15 = new System.Windows.Forms.PictureBox();
            this.pictureBox16 = new System.Windows.Forms.PictureBox();
            this.pictureBox17 = new System.Windows.Forms.PictureBox();
            this.pictureBox18 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.richTextBox2 = new System.Windows.Forms.RichTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.flpTripsContainer = new System.Windows.Forms.FlowLayoutPanel();
            this.pictureBox8 = new System.Windows.Forms.PictureBox();
            this.pictureBox9 = new System.Windows.Forms.PictureBox();
            this.pictureBox10 = new System.Windows.Forms.PictureBox();
            this.pictureBox11 = new System.Windows.Forms.PictureBox();
            this.pictureBox12 = new System.Windows.Forms.PictureBox();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.flpMainFilters = new System.Windows.Forms.FlowLayoutPanel();
            this.flpRatpingSatars = new System.Windows.Forms.FlowLayoutPanel();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.pictureBox7 = new System.Windows.Forms.PictureBox();
            this.label6 = new System.Windows.Forms.Label();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.lblRating = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.pictureBox19 = new System.Windows.Forms.PictureBox();
            this.pnlCardTemplate = new System.Windows.Forms.Panel();
            this.btnActivity = new System.Windows.Forms.Button();
            this.btnExplore = new System.Windows.Forms.Button();
            this.btnReligious = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel2.SuspendLayout();
            this.flowLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox13)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox14)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox15)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox16)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox17)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox18)).BeginInit();
            this.panel1.SuspendLayout();
            this.flpTripsContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox12)).BeginInit();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.flpRatpingSatars.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox19)).BeginInit();
            this.pnlCardTemplate.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(3, 3);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(244, 194);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 0;
            this.pictureBox2.TabStop = false;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Snow;
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.richTextBox3);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.flowLayoutPanel2);
            this.panel2.Controls.Add(this.pictureBox18);
            this.panel2.Location = new System.Drawing.Point(53, 202);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(250, 421);
            this.panel2.TabIndex = 18;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.Purple;
            this.label7.Location = new System.Drawing.Point(106, 306);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(33, 19);
            this.label7.TabIndex = 13;
            this.label7.Text = "دينية";
            // 
            // richTextBox3
            // 
            this.richTextBox3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.richTextBox3.Location = new System.Drawing.Point(-3, 217);
            this.richTextBox3.Name = "richTextBox3";
            this.richTextBox3.Size = new System.Drawing.Size(250, 86);
            this.richTextBox3.TabIndex = 12;
            this.richTextBox3.Text = "مكة: مدينة مقدسة في غرب السعودية، تضم الكعبة والمسجد الحرام، وهي مهد الإسلام ومرك" +
    "ز الحج والعمرة.";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(122, 325);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(0, 13);
            this.label8.TabIndex = 11;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label9.Location = new System.Drawing.Point(85, 328);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(71, 13);
            this.label9.TabIndex = 10;
            this.label9.Text = "Price =1800$";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label10.Location = new System.Drawing.Point(75, 200);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(75, 19);
            this.label10.TabIndex = 9;
            this.label10.Text = "مكة المكرمة";
            // 
            // flowLayoutPanel2
            // 
            this.flowLayoutPanel2.AutoSize = true;
            this.flowLayoutPanel2.Controls.Add(this.pictureBox13);
            this.flowLayoutPanel2.Controls.Add(this.pictureBox14);
            this.flowLayoutPanel2.Controls.Add(this.pictureBox15);
            this.flowLayoutPanel2.Controls.Add(this.pictureBox16);
            this.flowLayoutPanel2.Controls.Add(this.pictureBox17);
            this.flowLayoutPanel2.Location = new System.Drawing.Point(6, 344);
            this.flowLayoutPanel2.Name = "flowLayoutPanel2";
            this.flowLayoutPanel2.Size = new System.Drawing.Size(244, 44);
            this.flowLayoutPanel2.TabIndex = 8;
            this.flowLayoutPanel2.WrapContents = false;
            // 
            // pictureBox13
            // 
            this.pictureBox13.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox13.Image")));
            this.pictureBox13.Location = new System.Drawing.Point(3, 3);
            this.pictureBox13.Name = "pictureBox13";
            this.pictureBox13.Size = new System.Drawing.Size(38, 38);
            this.pictureBox13.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox13.TabIndex = 13;
            this.pictureBox13.TabStop = false;
            // 
            // pictureBox14
            // 
            this.pictureBox14.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox14.Image")));
            this.pictureBox14.Location = new System.Drawing.Point(47, 3);
            this.pictureBox14.Name = "pictureBox14";
            this.pictureBox14.Size = new System.Drawing.Size(44, 38);
            this.pictureBox14.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox14.TabIndex = 14;
            this.pictureBox14.TabStop = false;
            // 
            // pictureBox15
            // 
            this.pictureBox15.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox15.Image")));
            this.pictureBox15.Location = new System.Drawing.Point(97, 3);
            this.pictureBox15.Name = "pictureBox15";
            this.pictureBox15.Size = new System.Drawing.Size(44, 38);
            this.pictureBox15.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox15.TabIndex = 15;
            this.pictureBox15.TabStop = false;
            // 
            // pictureBox16
            // 
            this.pictureBox16.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox16.Image")));
            this.pictureBox16.Location = new System.Drawing.Point(147, 3);
            this.pictureBox16.Name = "pictureBox16";
            this.pictureBox16.Size = new System.Drawing.Size(44, 38);
            this.pictureBox16.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox16.TabIndex = 16;
            this.pictureBox16.TabStop = false;
            // 
            // pictureBox17
            // 
            this.pictureBox17.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox17.Image")));
            this.pictureBox17.Location = new System.Drawing.Point(197, 3);
            this.pictureBox17.Name = "pictureBox17";
            this.pictureBox17.Size = new System.Drawing.Size(44, 38);
            this.pictureBox17.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox17.TabIndex = 17;
            this.pictureBox17.TabStop = false;
            // 
            // pictureBox18
            // 
            this.pictureBox18.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox18.Image")));
            this.pictureBox18.Location = new System.Drawing.Point(3, 3);
            this.pictureBox18.Name = "pictureBox18";
            this.pictureBox18.Size = new System.Drawing.Size(244, 194);
            this.pictureBox18.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox18.TabIndex = 0;
            this.pictureBox18.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Purple;
            this.label2.Location = new System.Drawing.Point(106, 306);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 19);
            this.label2.TabIndex = 13;
            this.label2.Text = "ترفيهية";
            // 
            // richTextBox2
            // 
            this.richTextBox2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.richTextBox2.Location = new System.Drawing.Point(3, 217);
            this.richTextBox2.Name = "richTextBox2";
            this.richTextBox2.Size = new System.Drawing.Size(250, 86);
            this.richTextBox2.TabIndex = 12;
            this.richTextBox2.Text = "بالي: جزيرة إندونيسية استوائية تتميز بشواطئها الذهبية، وغاباتها الخضراء، ومدرّجات" +
    " الأرز الشهيرة، وهي وجهة مثالية للاسترخاء والطبيعة والهدوء.";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(122, 325);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 13);
            this.label3.TabIndex = 11;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label4.Location = new System.Drawing.Point(85, 325);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(74, 13);
            this.label4.TabIndex = 10;
            this.label4.Text = "Price = 3000$";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label5.Location = new System.Drawing.Point(75, 200);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(105, 19);
            this.label5.TabIndex = 9;
            this.label5.Text = "جزيرة بالي الخلابة";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Snow;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.richTextBox2);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.flpTripsContainer);
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Location = new System.Drawing.Point(393, 202);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(250, 421);
            this.panel1.TabIndex = 17;
            // 
            // flpTripsContainer
            // 
            this.flpTripsContainer.AutoSize = true;
            this.flpTripsContainer.Controls.Add(this.pictureBox8);
            this.flpTripsContainer.Controls.Add(this.pictureBox9);
            this.flpTripsContainer.Controls.Add(this.pictureBox10);
            this.flpTripsContainer.Controls.Add(this.pictureBox11);
            this.flpTripsContainer.Controls.Add(this.pictureBox12);
            this.flpTripsContainer.Location = new System.Drawing.Point(6, 344);
            this.flpTripsContainer.Name = "flpTripsContainer";
            this.flpTripsContainer.Size = new System.Drawing.Size(244, 44);
            this.flpTripsContainer.TabIndex = 8;
            this.flpTripsContainer.WrapContents = false;
            // 
            // pictureBox8
            // 
            this.pictureBox8.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox8.Image")));
            this.pictureBox8.Location = new System.Drawing.Point(3, 3);
            this.pictureBox8.Name = "pictureBox8";
            this.pictureBox8.Size = new System.Drawing.Size(38, 38);
            this.pictureBox8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox8.TabIndex = 13;
            this.pictureBox8.TabStop = false;
            // 
            // pictureBox9
            // 
            this.pictureBox9.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox9.Image")));
            this.pictureBox9.Location = new System.Drawing.Point(47, 3);
            this.pictureBox9.Name = "pictureBox9";
            this.pictureBox9.Size = new System.Drawing.Size(44, 38);
            this.pictureBox9.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox9.TabIndex = 14;
            this.pictureBox9.TabStop = false;
            // 
            // pictureBox10
            // 
            this.pictureBox10.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox10.Image")));
            this.pictureBox10.Location = new System.Drawing.Point(97, 3);
            this.pictureBox10.Name = "pictureBox10";
            this.pictureBox10.Size = new System.Drawing.Size(44, 38);
            this.pictureBox10.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox10.TabIndex = 15;
            this.pictureBox10.TabStop = false;
            // 
            // pictureBox11
            // 
            this.pictureBox11.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox11.Image")));
            this.pictureBox11.Location = new System.Drawing.Point(147, 3);
            this.pictureBox11.Name = "pictureBox11";
            this.pictureBox11.Size = new System.Drawing.Size(44, 38);
            this.pictureBox11.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox11.TabIndex = 16;
            this.pictureBox11.TabStop = false;
            // 
            // pictureBox12
            // 
            this.pictureBox12.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox12.Image")));
            this.pictureBox12.Location = new System.Drawing.Point(197, 3);
            this.pictureBox12.Name = "pictureBox12";
            this.pictureBox12.Size = new System.Drawing.Size(44, 38);
            this.pictureBox12.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox12.TabIndex = 17;
            this.pictureBox12.TabStop = false;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.pnlHeader.Controls.Add(this.label1);
            this.pnlHeader.Controls.Add(this.pictureBox1);
            this.pnlHeader.Controls.Add(this.textBox1);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1119, 77);
            this.pnlHeader.TabIndex = 14;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 23F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(411, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(175, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = " اكتشفي رحلاتنا";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(247, 54);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(20, 20);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // textBox1
            // 
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox1.Location = new System.Drawing.Point(12, 54);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(240, 20);
            this.textBox1.TabIndex = 1;
            // 
            // flpMainFilters
            // 
            this.flpMainFilters.AutoSize = true;
            this.flpMainFilters.BackColor = System.Drawing.Color.Transparent;
            this.flpMainFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpMainFilters.Location = new System.Drawing.Point(0, 0);
            this.flpMainFilters.Name = "flpMainFilters";
            this.flpMainFilters.Size = new System.Drawing.Size(1119, 0);
            this.flpMainFilters.TabIndex = 15;
            // 
            // flpRatpingSatars
            // 
            this.flpRatpingSatars.AutoSize = true;
            this.flpRatpingSatars.Controls.Add(this.pictureBox3);
            this.flpRatpingSatars.Controls.Add(this.pictureBox4);
            this.flpRatpingSatars.Controls.Add(this.pictureBox5);
            this.flpRatpingSatars.Controls.Add(this.pictureBox6);
            this.flpRatpingSatars.Controls.Add(this.pictureBox7);
            this.flpRatpingSatars.Location = new System.Drawing.Point(6, 344);
            this.flpRatpingSatars.Name = "flpRatpingSatars";
            this.flpRatpingSatars.Size = new System.Drawing.Size(244, 44);
            this.flpRatpingSatars.TabIndex = 7;
            this.flpRatpingSatars.WrapContents = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(3, 3);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(38, 38);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 13;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(47, 3);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(44, 38);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 14;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox5
            // 
            this.pictureBox5.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox5.Image")));
            this.pictureBox5.Location = new System.Drawing.Point(97, 3);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(44, 38);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox5.TabIndex = 15;
            this.pictureBox5.TabStop = false;
            // 
            // pictureBox6
            // 
            this.pictureBox6.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox6.Image")));
            this.pictureBox6.Location = new System.Drawing.Point(147, 3);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(44, 38);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox6.TabIndex = 16;
            this.pictureBox6.TabStop = false;
            // 
            // pictureBox7
            // 
            this.pictureBox7.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox7.Image")));
            this.pictureBox7.Location = new System.Drawing.Point(197, 3);
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.Size = new System.Drawing.Size(44, 38);
            this.pictureBox7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox7.TabIndex = 17;
            this.pictureBox7.TabStop = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.Purple;
            this.label6.Location = new System.Drawing.Point(106, 306);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(63, 19);
            this.label6.TabIndex = 6;
            this.label6.Text = "استكشافية";
            // 
            // richTextBox1
            // 
            this.richTextBox1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.richTextBox1.Location = new System.Drawing.Point(0, 220);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(250, 86);
            this.richTextBox1.TabIndex = 5;
            this.richTextBox1.Text = " سقطرى: جزيرة يمنية ساحرة، تجمع جبالًا صخرية مميزة وبحارًا فيروزية وشواطئ طبيعية " +
    "نادرة الجمال.";
            // 
            // lblRating
            // 
            this.lblRating.AutoSize = true;
            this.lblRating.Location = new System.Drawing.Point(122, 328);
            this.lblRating.Name = "lblRating";
            this.lblRating.Size = new System.Drawing.Size(0, 13);
            this.lblRating.TabIndex = 4;
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.lblPrice.Location = new System.Drawing.Point(87, 325);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(74, 13);
            this.lblPrice.TabIndex = 2;
            this.lblPrice.Text = "Price = 2500$";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label11.Location = new System.Drawing.Point(56, 200);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(135, 19);
            this.label11.TabIndex = 1;
            this.label11.Text = "مغامرة سقطرى الساحرة";
            // 
            // pictureBox19
            // 
            this.pictureBox19.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox19.Image")));
            this.pictureBox19.Location = new System.Drawing.Point(3, 3);
            this.pictureBox19.Name = "pictureBox19";
            this.pictureBox19.Size = new System.Drawing.Size(244, 194);
            this.pictureBox19.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox19.TabIndex = 0;
            this.pictureBox19.TabStop = false;
            // 
            // pnlCardTemplate
            // 
            this.pnlCardTemplate.BackColor = System.Drawing.Color.Snow;
            this.pnlCardTemplate.Controls.Add(this.flpRatpingSatars);
            this.pnlCardTemplate.Controls.Add(this.label6);
            this.pnlCardTemplate.Controls.Add(this.richTextBox1);
            this.pnlCardTemplate.Controls.Add(this.lblRating);
            this.pnlCardTemplate.Controls.Add(this.lblPrice);
            this.pnlCardTemplate.Controls.Add(this.label11);
            this.pnlCardTemplate.Controls.Add(this.pictureBox19);
            this.pnlCardTemplate.Location = new System.Drawing.Point(705, 202);
            this.pnlCardTemplate.Name = "pnlCardTemplate";
            this.pnlCardTemplate.Size = new System.Drawing.Size(250, 421);
            this.pnlCardTemplate.TabIndex = 16;
            // 
            // btnActivity
            // 
            this.btnActivity.BackColor = System.Drawing.Color.Snow;
            this.btnActivity.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActivity.Location = new System.Drawing.Point(773, 83);
            this.btnActivity.Name = "btnActivity";
            this.btnActivity.Size = new System.Drawing.Size(79, 36);
            this.btnActivity.TabIndex = 9;
            this.btnActivity.Text = "ترفيهية";
            this.btnActivity.UseVisualStyleBackColor = false;
            this.btnActivity.Click += new System.EventHandler(this.btnDetailsBali_Click);
            // 
            // btnExplore
            // 
            this.btnExplore.BackColor = System.Drawing.Color.Snow;
            this.btnExplore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExplore.Location = new System.Drawing.Point(858, 83);
            this.btnExplore.Name = "btnExplore";
            this.btnExplore.Size = new System.Drawing.Size(78, 36);
            this.btnExplore.TabIndex = 8;
            this.btnExplore.Text = "استكشافية";
            this.btnExplore.UseVisualStyleBackColor = false;
            this.btnExplore.Click += new System.EventHandler(this.btnDetailsSocotra_Click);
            // 
            // btnReligious
            // 
            this.btnReligious.BackColor = System.Drawing.Color.Snow;
            this.btnReligious.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReligious.Location = new System.Drawing.Point(686, 83);
            this.btnReligious.Name = "btnReligious";
            this.btnReligious.Size = new System.Drawing.Size(81, 36);
            this.btnReligious.TabIndex = 10;
            this.btnReligious.Text = "دينية";
            this.btnReligious.UseVisualStyleBackColor = false;
            this.btnReligious.Click += new System.EventHandler(this.btnDetailsMakkah_Click);
            // 
            // frmTripsList
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(1119, 647);
            this.Controls.Add(this.btnExplore);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.btnActivity);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnReligious);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.flpMainFilters);
            this.Controls.Add(this.pnlCardTemplate);
            this.Name = "frmTripsList";
            this.Load += new System.EventHandler(this.frmTripsList_Load_1);
            this.Click += new System.EventHandler(this.frmTripsList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.flowLayoutPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox13)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox14)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox15)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox16)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox17)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox18)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.flpTripsContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox12)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.flpRatpingSatars.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox19)).EndInit();
            this.pnlCardTemplate.ResumeLayout(false);
            this.pnlCardTemplate.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void frmTripsList_Load_1(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        public override bool Equals(object obj)
        {
            return obj is frmTripsList list &&
                   EqualityComparer<FlowLayoutPanel>.Default.Equals(flpTripsContainer, list.flpTripsContainer);
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            
        }
    }
}