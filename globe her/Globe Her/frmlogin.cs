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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        // دالة صغيرة لإفراغ خانات تسجيل الدخول
        private void ResetLoginFields()
        {
            txtUsername.Text = string.Empty;
            txtPassword.Text = string.Empty;
        }

        // لو الفورم مربوط بهذا الحدث في الـDesigner
        private void MainForm_Load(object sender, EventArgs e)
        {
            ResetLoginFields();
        }

        // لو فيه حدث قديم اسمه frmlogin_Load في الـDesigner نخليه يستدعي نفس الشيء
        private void frmlogin_Load(object sender, EventArgs e)
        {
            ResetLoginFields();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // 1) التحقق من أن الحقول ليست فارغة
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("الرجاء إدخال اسم المستخدم وكلمة المرور.",
                                "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new GlibeHerDB1Entities()) // اسم الـ DbContext عندك
                {
                    // 2) البحث عن المستخدم في جدول Users
                    var user = db.Users
                                 .FirstOrDefault(u => u.Username == username
                                                   && u.PasswordHash == password); // حالياً بدون تشفير

                    if (user == null)
                    {
                        MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة.",
                                        "فشل تسجيل الدخول",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);

                        txtPassword.Clear();
                        txtPassword.Focus();
                        return;
                    }

                    // 3) حفظ بيانات المستخدم في CurrentUser
                    CurrentUser.UserID = user.UserID;
                    CurrentUser.Username = user.Username;
                    CurrentUser.Role = user.Role;

                    // لو عندك هذه الحقول في CurrentUser + Users فعّلها (هي اللي تخلي صفحة الملف الشخصي تمتلئ)
                    CurrentUser.FullName = user.FullName;
                    CurrentUser.Email = user.Email;
                    CurrentUser.Phone = user.Phone;
                    CurrentUser.EmergencyContact = user.EmergencyContact;
                    CurrentUser.CreatedAt = user.CreatedAt;

                    // 4) فتح الـ Dashboard
                    frmDashboard dashboard = new frmDashboard();
                    dashboard.Show();

                    // إخفاء شاشة الدخول
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء الاتصال بقاعدة البيانات.\n\n" + ex.Message,
                                "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureBox1_Click_3(object sender, EventArgs e)
        {
            // ممكن تتركه فاضي عادي
        }

        private void lblUsername_Click(object sender, EventArgs e)
        {
            // برضه يقدر يبقى فاضي
        }

        // حدث رابط "مستخدم جديد"
        private void lnkNewUser_LinkCliked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmRegister registerForm = new frmRegister();
            registerForm.ShowDialog();
        }
    }
}