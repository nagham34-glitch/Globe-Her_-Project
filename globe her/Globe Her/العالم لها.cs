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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FunTripPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void HeaderPanel_Paint(object sender, PaintEventArgs e)
        {
          
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_2(object sender, EventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_3(object sender, EventArgs e)
        {

        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // التحقق من اسم المستخدم وكلمة المرور
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("الرجاء إدخال اسم المستخدم وكلمة المرور.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

        
            bool loginSuccess = (username == "admin" && password == "1234");
           
            if (loginSuccess)
            {
                // إنشاء نسخة جديدة من نموذج اللوحة الرئيسية
                frmDashboard dashboardForm = new frmDashboard(username); // مررنا اسم المستخدم

                // 2. إظهار النموذج الجديد
                dashboardForm.Show();

                // 3. إخفاء شاشة الدخول الحالية
                this.Hide();
            }
            else
            {
                MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة.", "خطأ في الدخول", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void lblUsername_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

       
            private void btnLogin_Click(object sender, EventArgs e)
            {
                // التحقق من اسم المستخدم وكلمة المرور
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text.Trim();

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("الرجاء إدخال اسم المستخدم وكلمة المرور.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // مثال تحقق (استبدلي هذا بالتحقق من قاعدة البيانات إذا عندك)
                bool loginSuccess = (username == "admin" && password == "1234");

                if (loginSuccess)
                {
                    // إنشاء نسخة جديدة من نموذج اللوحة الرئيسية
                    frmDashboard dashboardForm = new frmDashboard();

                    // إظهار النموذج الجديد
                    dashboardForm.Show();

                    // إخفاء شاشة الدخول
                    this.Hide(); // أو this.Close() إذا تريدين إغلاق النموذج بالكامل
                }
                else
                {
                    MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة.", "خطأ في الدخول", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
        
     
