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
    public partial class frmBookingDetails : Form
    {
        // رقم الرحلة التي نعرض تفاصيلها
        private int _tripId;

        // رقم الحجز الحالي (لو جايين نعدل حجز قديم)
        public int? CurrentBookingID { get; private set; }

        // الباني الافتراضي (مطلوب للـDesigner)
        public frmBookingDetails()
        {
            InitializeComponent();
        }

        // باني مخصص لاستقبال رقم الرحلة فقط (حجز جديد)
        public frmBookingDetails(int tripId) : this()
        {
            _tripId = tripId;
        }

        // باني مخصص لاستقبال رقم الرحلة + رقم الحجز (تعديل حجز)
        public frmBookingDetails(int tripId, int bookingId) : this()
        {
            _tripId = tripId;
            CurrentBookingID = bookingId;
        }

        private void frmBookingDetails_Load(object sender, EventArgs e)
        {
            if (this.DesignMode)
                return;

            // تعبئة تفاصيل الرحلة
            LoadTripData();

            // لو عندنا BookingID نحمّل بيانات الحجز للتعديل
            if (CurrentBookingID.HasValue)
            {
                LoadBookingData();
            }
        }

        // ====== دالة جلب تفاصيل الرحلة من جدول Trips ======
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


                    try
                    {
                        
                        // مقاعد متاحة
                        lblSeatsAvailable.Text = "المقاعد المتاحة: " + trip.SeatsAvailable;
                    }
                    catch
                    {
                        // لو بعض اللابلات غير موجودة، تجاهل بدون كسر البرنامج
                    }

                    // ضبط أقل وأعلى قيمة لعدد المقاعد
                    try
                    {
                        if (trip.SeatsAvailable > 0)
                        {
                            nudSeats.Minimum = 1;
                            nudSeats.Maximum = trip.SeatsAvailable;
                        }
                        else
                        {
                            nudSeats.Minimum = 0;
                            nudSeats.Maximum = 0;
                        }
                    }
                    catch { }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحميل بيانات الرحلة.\n\n" + ex.Message,
                                "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====== دالة جلب بيانات الحجز (لو نعدل حجز موجود) ======
        private void LoadBookingData()
        {
            if (!CurrentBookingID.HasValue)
                return;

            try
            {
                using (var db = new GlibeHerDB1Entities())
                {
                    var booking = db.Bookings.FirstOrDefault(b => b.BookingID == CurrentBookingID.Value);
                    if (booking == null)
                    {
                        MessageBox.Show("لم يتم العثور على بيانات هذا الحجز.",
                                        "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // تعبئة الحقول العامة
                    try
                    {
                        nudSeats.Value = booking.SeatsBooked;
                    }
                    catch { }

                    try
                    {
                        cmbPaymentStatus.Text = booking.PaymentStatus;  // Paid / Unpaid
                    }
                    catch { }

                   
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحميل بيانات الحجز.\n\n" + ex.Message,
                                "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====== زر تأكيد / تحديث الحجز ======
        private void btnUpdateBooking_Click(object sender, EventArgs e)
        {
            try
            {
                int seatsWanted = 0;
                try
                {
                    seatsWanted = (int)nudSeats.Value;
                }
                catch
                {
                    MessageBox.Show("الرجاء إدخال عدد المقاعد بشكل صحيح.",
                                    "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string paymentStatus = "";
                try
                {
                    paymentStatus = cmbPaymentStatus.Text;
                }
                catch { }

                string notes = "";
               

                if (seatsWanted <= 0)
                {
                    MessageBox.Show("عدد المقاعد يجب أن يكون أكبر من صفر.",
                                    "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var db = new  GlibeHerDB1Entities())
                {
                    var trip = db.Trips.FirstOrDefault(t => t.TripID == _tripId);
                    if (trip == null)
                    {
                        MessageBox.Show("لم يتم العثور على بيانات الرحلة.",
                                        "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // لو حجز جديد
                    if (!CurrentBookingID.HasValue)
                    {
                        if (seatsWanted > trip.SeatsAvailable)
                        {
                            MessageBox.Show("عدد المقاعد المطلوبة أكبر من المقاعد المتاحة.",
                                            "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        var booking = new Bookings
                        {
                            UserID = CurrentUser.UserID,   // من المستخدم الحالي
                            TripID = _tripId,
                            SeatsBooked = seatsWanted,
                            BookingDate = DateTime.Now,
                            Status = "Pending",
                            PaymentStatus = string.IsNullOrEmpty(paymentStatus) ? "Unpaid" : paymentStatus,
                            Notes = notes
                        };

                        db.Bookings.Add(booking);
                        trip.SeatsAvailable -= seatsWanted;

                        db.SaveChanges();

                        CurrentBookingID = booking.BookingID; // عشان لو نعدل بعدين

                        MessageBox.Show("تم إنشاء الحجز بنجاح.",
                                        "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else // تعديل حجز موجود
                    {
                        var booking = db.Bookings.FirstOrDefault(b => b.BookingID == CurrentBookingID.Value);
                        if (booking == null)
                        {
                            MessageBox.Show("لم يتم العثور على بيانات الحجز.",
                                            "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // نحسب الفرق في عدد المقاعد
                        int oldSeats = booking.SeatsBooked;
                        int diff = seatsWanted - oldSeats;

                        if (diff > 0 && diff > trip.SeatsAvailable)
                        {
                            MessageBox.Show("عدد المقاعد الإضافية المطلوبة أكبر من المتاح.",
                                            "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // نحدث بيانات الحجز
                        booking.SeatsBooked = seatsWanted;
                        booking.PaymentStatus = string.IsNullOrEmpty(paymentStatus) ? booking.PaymentStatus : paymentStatus;
                        booking.Notes = notes;

                        // نحدث المقاعد المتاحة في الرحلة
                        trip.SeatsAvailable -= diff; // لو diff سالب, يزيد المقاعد

                        db.SaveChanges();

                        MessageBox.Show("تم تحديث بيانات الحجز بنجاح.",
                                        "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    // نحدّث عرض المقاعد المتاحة في اللابل
                    try
                    {
                        lblSeatsAvailable.Text = "المقاعد المتاحة: " + trip.SeatsAvailable;
                    }
                    catch { }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء حفظ بيانات الحجز.\n\n" + ex.Message,
                                "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // الأحداث الإضافية اللي أنشأها الـDesigner نخليها فاضية
        private void splitContainer2_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void splitContainer2_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnCancelBooking_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}