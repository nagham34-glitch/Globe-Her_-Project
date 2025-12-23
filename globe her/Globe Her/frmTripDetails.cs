using System;
using System.Linq;
using System.Windows.Forms;

namespace Globe_Her
{
    public partial class frmTripDetails : Form
    {
        private int _tripId;

        // الباني الأساسي (الافتراضي) — مهم للتصميم
        public frmTripDetails()
        {
            InitializeComponent();
        }

        // الباني الذي يستقبل رقم الرحلة من قائمة الرحلات
        public frmTripDetails(int tripId) : this()
        {
            _tripId = tripId;   // هنا كان الخطأ، الآن صح
        }

        // تحميل البيانات عند فتح الفورم
        private void frmTripDetails_Load(object sender, EventArgs e)
        {
            if (this.DesignMode)
                return;

            LoadTripData();
        }

        // دالة تحميل بيانات الرحلة من قاعدة البيانات
        private void LoadTripData()
        {
            try
            {
                using (var db = new GlibeHerDB1Entities())
                {
                    var trip = db.Trips.FirstOrDefault(t => t.TripID == _tripId);

                    if (trip == null)
                    {
                        MessageBox.Show("لم يتم العثور على بيانات هذه الرحلة.",
                                        "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.Close();
                        return;
                    }

                    // تعبئة الحقول
                    lblTitleValue.Text = trip.Title;                        // عنوان الرحلة
                    lblTypeValue.Text = trip.Type;                          // نوع الرحلة

                    lblDatesValue.Text = trip.StartDate.ToShortDateString()
                                  + " - "
                                  + trip.EndDate.ToShortDateString();   // من / إلى

                    lblPriceValue.Text = trip.Price.ToString("0.00") + " $"; // السعر
                    lblSeatsValue.Text = trip.SeatsAvailable.ToString(); // المقاعد المتاحة

                    rtxtDescription.Text = trip.Description;           // الوصف
                    rtxtItinerary.Text = trip.Itinerary;               // برنامج الرحلة

                    // تحميل الصورة إذا متوفرة
                    if (!string.IsNullOrEmpty(trip.ImagePath))
                    {
                        try
                        {
                            picTripImage.ImageLocation = trip.ImagePath;
                        }
                        catch
                        {
                            // نتجاهل أي خطأ في تحميل الصورة
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحميل بيانات الرحلة.\n\n" + ex.Message,
                                "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // زر "احجزي الآن" — يفتح شاشة الحجز مع نفس رقم الرحلة
        private void btnBookNow_Click(object sender, EventArgs e)
        {
            var bookingForm = new frmBookingDetails(_tripId);
            bookingForm.Show();
        }

        // زر "رجوع"
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // الأحداث اللي أنشأها الـDesigner — نخليها فاضية عشان ما يطلع خطأ

        private void lblPrice_Click(object sender, EventArgs e)
        {
            // لا شيء هنا، بس عشان الـDesigner ما يزعل
        }

        private void picTripImage_Click(object sender, EventArgs e)
        {
            // لا شيء هنا، بس عشان الـDesigner ما يزعل
        }
    }
}