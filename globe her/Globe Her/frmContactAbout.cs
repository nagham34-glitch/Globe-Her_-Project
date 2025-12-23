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
    public partial class frmContactAbout : Form
    {
        public frmContactAbout()
        {
            InitializeComponent();
        }

        // ====== محاذاة نص الرؤية/من نحن في الـRichTextBox إلى المنتصف ======
        private void rtxtVision_TextChanged(object sender, EventArgs e)
        {

            // 1. تحديد كل النص الموجود في الأداة
            rtxtVision.SelectAll();

            // 2. تطبيق محاذاة التوسيط (Center) على النص المحدد
            rtxtVision.SelectionAlignment = HorizontalAlignment.Center;

            // 3. إلغاء التحديد (اختياري)
            rtxtVision.DeselectAll();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        // هذا الحدث نخليه فاضي، ما نحط فيه منطق إرسال الرسالة
        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void splitContainer1_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }



        // ====== محاذاة نص الرؤية/من نحن في الـRichTextBox إلى المنتصف ======
        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            // تأكد من استخدام اسم أداة RichTextBox الصحيح، وهو هنا: rtxtVision

            // 1. تحديد كل النص الموجود في الأداة
            richTextBox1.SelectAll();

            // 2. تطبيق محاذاة التوسيط (Center) على النص المحدد
            richTextBox1.SelectionAlignment = HorizontalAlignment.Center;

            // 3. إلغاء التحديد (اختياري)
            richTextBox1.DeselectAll();
        }
    }
}
