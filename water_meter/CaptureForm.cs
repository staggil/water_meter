using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using Tesseract;

namespace water_meter
{
    public partial class CaptureForm : Form
    {

        // เส้นทางภาพ
        string beforeImagePath = null;
        string currentImagePath = null;

        // ตัวเลขที่ได้จาก OCR
        int beforeReading = -1;
        int currentReading = -1;

        // อัตราค่าน้ำต่อหน่วย
        const double ratePerUnit = 8.50;




        public CaptureForm()
        {
            InitializeComponent();
            this.FormClosed += CaptureForm_FormClosed;
        }


        private void CaptureForm_Load(object sender, EventArgs e)
        {
            txtBefore.ReadOnly = true;  

            //MessageBox.Show("รันจาก: " + Application.StartupPath); //for debug
        }

        private void CaptureForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Login login = new Login();
            login.Show();
        }


        private void before_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (open.ShowDialog() == DialogResult.OK)
            {
                beforeImagePath = open.FileName;
                pictureBox1.Image = new Bitmap(beforeImagePath);
            }
        }


        private void after_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (open.ShowDialog() == DialogResult.OK)
            {
                currentImagePath = open.FileName;
                pictureBox2.Image = new Bitmap(currentImagePath);
            }
        }

        private void start_Click(object sender, EventArgs e)
        {

            
            if (string.IsNullOrEmpty(currentImagePath))
            {
                MessageBox.Show("กรุณาอัปโหลดภาพปัจจุบัน");
                return;
            }

            
            currentReading = ExtractNumberFromImage(currentImagePath);
            txtCurrent.Text = currentReading != -1 ? currentReading.ToString() : "ไม่พบเลข";

            
            if (!string.IsNullOrEmpty(beforeImagePath))
            {
                beforeReading = ExtractNumberFromImage(beforeImagePath);
                txtBefore.ReadOnly = true;
            }
            else
            {
                txtBefore.ReadOnly = false; 
                if (!int.TryParse(txtBefore.Text.Trim(), out beforeReading))
                {
                    MessageBox.Show("กรุณาใส่เลขครั้งก่อนให้ถูกต้อง");
                    return;
                }
            }

            txtBefore.Text = beforeReading.ToString();
            MessageBox.Show($"ก่อนหน้า: {beforeReading}, ปัจจุบัน: {currentReading}"); //for debug


            int usage = currentReading - beforeReading;
            if (usage < 0)
            {
                MessageBox.Show("เลขปัจจุบันน้อยกว่าครั้งก่อน กรุณาตรวจสอบ");
                return;
            }

            double cost = usage * ratePerUnit;

            txtUsage.Text = usage.ToString();
            txtCost.Text = $"{cost:0.00}";
        }




        private int ExtractNumberFromImage(string imagePath)
        {
            try
            {
                using (var engine = new TesseractEngine(@"./tessdata", "eng", EngineMode.Default))
                {
                    using (var img = Pix.LoadFromFile(imagePath))
                    {
                        using (var page = engine.Process(img))
                        {
                            string text = page.GetText();
                           // MessageBox.Show("OCR Text:\n" + text);

                            
                            MatchCollection matches = Regex.Matches(text, @"\d+");
                            if (matches.Count > 0)
                            {
                                return int.Parse(matches[0].Value);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("OCR ผิดพลาด: " + ex.Message);
            }
            return -1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            pictureBox1.Image = null;
            pictureBox2.Image = null;

            
            beforeImagePath = null;
            currentImagePath = null;

            
            beforeReading = -1;
            currentReading = -1;

          
            txtBefore.Text = "";
            txtCurrent.Text = "";
            txtUsage.Text = "";
            txtCost.Text = "";

            
            txtBefore.ReadOnly = true;
        }
    }
    }
