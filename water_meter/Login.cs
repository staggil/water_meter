using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace water_meter
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            //MessageBox.Show("รันจาก: " + Application.StartupPath); //for debug

            if (username == "admin" && password == "12345")
            {
                MessageBox.Show("เข้าสู่ระบบสำเร็จ");

               
                CaptureForm main = new CaptureForm();
                main.Show();

                this.Hide();  
            }
            else
            {
                MessageBox.Show("ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง");
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}
