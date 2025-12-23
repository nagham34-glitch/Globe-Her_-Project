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
    public partial class frmDashboard : Form
    {
        private string loggedInUsername;

        // 1) الباني الافتراضي
        public frmDashboard()
        {
            InitializeComponent();
        }

        // 2) الباني المخصّص لاستقبال اسم المستخدم (في حال استخدمناه من MainForm)
        public frmDashboard(string username) : this()
        {
            this.loggedInUsername = username;
            SetWelcomeMessage();
        }

        // دالة تقوم بتحديث رسالة الترحيب
        private void SetWelcomeMessage()
        {
            // نختار الاسم من CurrentUser لو متوفر، وإلا نستخدم loggedInUsername
            string nameToShow = "ضيفتنا";

            if (!string.IsNullOrEmpty(CurrentUser.FullName))
            {
                nameToShow = CurrentUser.FullName;
            }
            else if (!string.IsNullOrEmpty(this.loggedInUsername))
            {
                nameToShow = this.loggedInUsername;
            }

         
            try
            {
                lblWelcome.Text = "مرحبًا يا " + nameToShow;
            }
            catch
            {
                // لو ما في لابل بهذا الاسم نتجاهل بدون ما نكسر البرنامج
            }
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            // هذا الشرط يمنع تشغيل الكود وقت فتح النموذج في وضع التصميم
            // عشان ما يتصل بالقاعدة أو يستخدم CurrentUser داخل الـDesigner
            if (this.DesignMode)
                return;

            // نحدّث رسالة الترحيب عند تحميل الفورم
            SetWelcomeMessage();

            // هنا مستقبلاً ممكن نضيف كود يجلب إحصائيات بسيطة من قاعدة البيانات
            // مثل عدد الرحلات أو عدد حجوزات المستخدم الحالي
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnViewBooking_Click(object sender, EventArgs e)
        {

        }

        // **زر قائمة الرحلات**
        private void btnTripsList_Click(object sender, EventArgs e)
        {
            // فتح فورم قائمة الرحلات
            frmTripsList tripsForm = new frmTripsList();
            tripsForm.Show();

            // لو تحب تخلي الداشبورد مخفية أثناء عرض قائمة الرحلات:
            // this.Hide();
        }

        // **زر الملف الشخصي والحجوزات**
        private void btnProfileAndBookings_Click(object sender, EventArgs e)
        {
            // نفتح نموذج الملف الشخصي والحجوزات
           // using (var form = new frmProfileAndBookings())
            {
              //  form.StartPosition = FormStartPosition.CenterParent; // يخليها في النص
               // form.ShowDialog(this); // تفتح كنافذة منبثقة فوق الداشبورد
            }
        }

        // **زر من نحن وتواصلي معنا**
        private void btnContactUs_Click(object sender, EventArgs e)
        {
            frmContactAbout contactForm = new frmContactAbout();
            contactForm.Show(); // أو contactForm.ShowDialog();
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_2(object sender, EventArgs e)
        {

        }

        private void btnAdminTrip_Click(object sender, EventArgs e)
        {

        }
    }
}