using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AMOEM
{
    public partial class NewHomeForm : Form
    {
        public NewHomeForm()
        {
            InitializeComponent();
            // Đặt form ra giữa màn hình khi mở
            this.StartPosition = FormStartPosition.CenterScreen;

            // Không mở full màn hình
            this.WindowState = FormWindowState.Normal;

            // Cố định kích thước phù hợp
            this.Size = new Size(1153, 944);
        }


        private void button1_Click(object sender, EventArgs e)
        {
            StaffInfoForm f = new StaffInfoForm();
            f.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ReviewAuthForm f = new ReviewAuthForm();
            f.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ExpiryForm f = new ExpiryForm();
            f.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AllDataForm f = new AllDataForm();
            f.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            EditStaffForm f = new EditStaffForm();
            f.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            EditAuthorizationForm f = new EditAuthorizationForm();
            f.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            EditQualifiedJobForm f = new EditQualifiedJobForm();
            f.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            EditLicenceForm f = new EditLicenceForm();
            f.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            EditQualificationForm f = new EditQualificationForm();
            f.Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            EditStampForm f = new EditStampForm();
            f.Show();
        }

        private void button11_Click(object sender, EventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)
        {
            EditCourseForm f = new EditCourseForm();
            f.Show();
        }

        private void button13_Click(object sender, EventArgs e)
        {

        }

        private void Contractorbutton_Click(object sender, EventArgs e)
        {
            AMOEMSUN.Contractor f = new AMOEMSUN.Contractor();
            f.Show();
        }
        
        private void NewHomeForm_Load(object sender, EventArgs e)
        {
            button18.Visible = true;
        }

        private void CARbutton_Click(object sender, EventArgs e)
        {
            AMOEMSUN.CAR f = new AMOEMSUN.CAR();
            f.Show();
        }

        private void button14_Click_1(object sender, EventArgs e)
        {
            AMOEMSUN.IRform f = new AMOEMSUN.IRform();
            f.Show();
        }

        private void button11_Click_1(object sender, EventArgs e)
        {
            AMOEMSUN.MORform f = new AMOEMSUN.MORform();
            f.Show();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            AMOEMSUN.QNform f = new AMOEMSUN.QNform();
            f.Show();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            AMOEMSUN.Concessionform f = new AMOEMSUN.Concessionform();
            f.Show();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            AMOEMSUN.ChangeManagementform f = new AMOEMSUN.ChangeManagementform();
            f.Show();
        }


        private void button18_Click(object sender, EventArgs e)
        {
            AMOEMSUN.HIRAform f = new AMOEMSUN.HIRAform();
            f.Show();
        }

        private void button13_Click_1(object sender, EventArgs e)
        {

            AMOEMSUN.TrainingListForm f = new AMOEMSUN.TrainingListForm();
            f.Show(); 
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            AMOEMSUN.TrainingRequest f = new AMOEMSUN.TrainingRequest();
            f.Show();
        }
    }
}
