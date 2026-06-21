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
    public partial class RosterUpdateForm : Form
    {
        public RosterUpdateForm()
        {
            InitializeComponent();
        }

        

        private void EditAuthorizationButton_Click(object sender, EventArgs e)
        {
            EditAuthorizationForm f = new EditAuthorizationForm();
            f.Show();
        }

        private void EditLicenceButton_Click(object sender, EventArgs e)
        {
            EditLicenceForm f = new EditLicenceForm();
            f.Show();
        }

        private void EditQualificationButton_Click(object sender, EventArgs e)
        {
            EditQualificationForm f = new EditQualificationForm();
            f.Show();
        }

        private void EditStampButton_Click(object sender, EventArgs e)
        {
            EditStampForm f = new EditStampForm();
            f.Show();
        }

        private void RosterUpdateForm_Load(object sender, EventArgs e)
        {
            this.ActiveControl = null;

        }

        private void EditStaffButton_Click(object sender, EventArgs e)
        {
            EditStaffForm f = new EditStaffForm();
            f.Show();
        }

        private void UpcomingExpiryButton_Click(object sender, EventArgs e)
        {
            ExpiryForm f = new ExpiryForm();
            f.Show();
        }

        private void EditQualifiedJobButton_Click(object sender, EventArgs e)
        {
            EditQualifiedJobForm f = new EditQualifiedJobForm();
            f.Show();
        }
    }
}
