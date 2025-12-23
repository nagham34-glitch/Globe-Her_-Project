using System;
using System.Windows.Forms;

namespace Globe_Her
{
    // تعريف الكلاس جزئياً (Partial Class)
    public partial class frmRegister : Form
    {
        // المنشئ (Constructor)
        public frmRegister()
        {
            InitializeComponent();
        }

        // معالج حدث تحميل الفورم (Form Load Event Handler)
        private void frmRegister_Load(object sender, EventArgs e)
        {
            // هذا الكود يتنفذ عند تحميل الفورم بنجاح
            // يمكنك إضافة أي كود تهيئة هنا، مثل ملء الـ ComboBox الافتراضي.
        }

        // معالج حدث الضغط على الصورة (pictureBox1 Click Event Handler)
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // هذا الكود يتنفذ عند الضغط على الصورة
            MessageBox.Show("تم الضغط على الصورة!");
        }

    }
}