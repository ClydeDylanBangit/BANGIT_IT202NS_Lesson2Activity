using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BANGIT_IT202NS_Lesson2Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cboCourse.Items.Add("BS Aeronautical Engineering");
            cboCourse.Items.Add("BS Civil Engineering");
            cboCourse.Items.Add("BS Computer Engineering");
            cboCourse.Items.Add("BS Electrical Engineering");
            cboCourse.Items.Add("BS Electronics Engineering");
            cboCourse.Items.Add("BS Industrial Engineering");
            cboCourse.Items.Add("BS Mechanical Engineering");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label22_Click(object sender, EventArgs e)
        {

        }

        private void browse_btn_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();


            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {

                pictureBox1.Image = new Bitmap(openFileDialog.FileName);


                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox)
                {
                    ((TextBox)c).Clear();
                }
            }
            
            cboCourse.SelectedIndex = -1;
            DateEnr.Value = DateTime.Now;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //listbox
            listBox1.Items.Add(CourseNum.Text);
            listBox2.Items.Add(CourseCode.Text);
            listBox3.Items.Add(CourseDesc.Text);
            listBox4.Items.Add(UnitLec.Text);
            listBox5.Items.Add(UnitLab.Text);
            listBox6.Items.Add(Creds.Text);
            listBox7.Items.Add(Time.Text);
            listBox8.Items.Add(Day.Text);

            //compute
            double TuitionFeeRes = 0;
            double.TryParse(TuitionFee.Text, out TuitionFeeRes);
            double MiscFeeRes = 0;
            double.TryParse(MiscFee.Text, out MiscFeeRes);
            double UnitsRes = 0;
            double.TryParse(Units.Text, out UnitsRes);
            double TotalRes = 0;
            double.TryParse(Total.Text, out TotalRes);
            double LabRes = 0;
            double.TryParse(LabFee.Text, out LabRes);
            double CISCORes = 0;
            double.TryParse(Cisco.Text, out CISCORes);
            double BookletRes = 0;
            double.TryParse(Booklet.Text, out BookletRes);
            double OthersRes = LabRes + CISCORes + BookletRes;
            OthRes.Text = OthersRes.ToString("");

        }
    }
}
