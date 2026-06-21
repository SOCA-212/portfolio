
using System;

namespace AMOEMSUN
{
    partial class Contractor
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Contractor));
            this.OrgLabel = new System.Windows.Forms.Label();
            this.OrgTextBox = new System.Windows.Forms.TextBox();
            this.Addlabel = new System.Windows.Forms.Label();
            this.AddTextBox = new System.Windows.Forms.TextBox();
            this.AppNolabel = new System.Windows.Forms.Label();
            this.AppNotextBox = new System.Windows.Forms.TextBox();
            this.TypeComboBox = new System.Windows.Forms.ComboBox();
            this.TypeLabel = new System.Windows.Forms.Label();
            this.Scopelabel = new System.Windows.Forms.Label();
            this.scopetextBox = new System.Windows.Forms.TextBox();
            this.Contactlabel = new System.Windows.Forms.Label();
            this.ContacttextBox = new System.Windows.Forms.TextBox();
            this.ExpDateLabel = new System.Windows.Forms.Label();
            this.ExpDate = new System.Windows.Forms.DateTimePicker();
            this.StatusLabel = new System.Windows.Forms.Label();
            this.Status = new System.Windows.Forms.ComboBox();
            this.ReasonOfChangeToInvalidLabel = new System.Windows.Forms.Label();
            this.ReasonOfStatusChangedToInvalidTextBox = new System.Windows.Forms.TextBox();
            this.Issuedatelabel = new System.Windows.Forms.Label();
            this.Issdate = new System.Windows.Forms.DateTimePicker();
            this.InsertButton = new System.Windows.Forms.Button();
            this.UpdateButton = new System.Windows.Forms.Button();
            this.ShowAllDataButton = new System.Windows.Forms.Button();
            this.advancedDataGridView_EditAuthorizationForm = new ADGV.AdvancedDataGridView();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.advancedDataGridView_EditAuthorizationForm)).BeginInit();
            this.SuspendLayout();
            // 
            // OrgLabel
            // 
            this.OrgLabel.AutoSize = true;
            this.OrgLabel.Location = new System.Drawing.Point(34, 22);
            this.OrgLabel.Name = "OrgLabel";
            this.OrgLabel.Size = new System.Drawing.Size(99, 20);
            this.OrgLabel.TabIndex = 22;
            this.OrgLabel.Text = "Organisation";
            this.OrgLabel.Click += new System.EventHandler(this.StaffIDLabel_Click);
            // 
            // OrgTextBox
            // 
            this.OrgTextBox.Location = new System.Drawing.Point(37, 45);
            this.OrgTextBox.Name = "OrgTextBox";
            this.OrgTextBox.Size = new System.Drawing.Size(223, 26);
            this.OrgTextBox.TabIndex = 21;
            this.OrgTextBox.TextChanged += new System.EventHandler(this.OrgTextBox_TextChanged);
            // 
            // Addlabel
            // 
            this.Addlabel.AutoSize = true;
            this.Addlabel.Location = new System.Drawing.Point(386, 22);
            this.Addlabel.Name = "Addlabel";
            this.Addlabel.Size = new System.Drawing.Size(68, 20);
            this.Addlabel.TabIndex = 24;
            this.Addlabel.Text = "Address";
            // 
            // AddTextBox
            // 
            this.AddTextBox.Location = new System.Drawing.Point(389, 45);
            this.AddTextBox.Name = "AddTextBox";
            this.AddTextBox.Size = new System.Drawing.Size(223, 26);
            this.AddTextBox.TabIndex = 23;
            // 
            // AppNolabel
            // 
            this.AppNolabel.AutoSize = true;
            this.AppNolabel.Location = new System.Drawing.Point(750, 22);
            this.AppNolabel.Name = "AppNolabel";
            this.AppNolabel.Size = new System.Drawing.Size(99, 20);
            this.AppNolabel.TabIndex = 26;
            this.AppNolabel.Text = "Approval No.";
            // 
            // AppNotextBox
            // 
            this.AppNotextBox.Location = new System.Drawing.Point(753, 45);
            this.AppNotextBox.Name = "AppNotextBox";
            this.AppNotextBox.Size = new System.Drawing.Size(223, 26);
            this.AppNotextBox.TabIndex = 25;
            // 
            // TypeComboBox
            // 
            this.TypeComboBox.FormattingEnabled = true;
            this.TypeComboBox.Items.AddRange(new object[] {
            "Contractor",
            "Sub-Contractor",
            "Supplier Cat 2",
            "Calibration Agency"});
            this.TypeComboBox.Location = new System.Drawing.Point(1121, 43);
            this.TypeComboBox.Name = "TypeComboBox";
            this.TypeComboBox.Size = new System.Drawing.Size(223, 28);
            this.TypeComboBox.TabIndex = 34;
            // 
            // TypeLabel
            // 
            this.TypeLabel.AutoSize = true;
            this.TypeLabel.Location = new System.Drawing.Point(1116, 20);
            this.TypeLabel.Name = "TypeLabel";
            this.TypeLabel.Size = new System.Drawing.Size(43, 20);
            this.TypeLabel.TabIndex = 33;
            this.TypeLabel.Text = "Type";
            // 
            // Scopelabel
            // 
            this.Scopelabel.AutoSize = true;
            this.Scopelabel.Location = new System.Drawing.Point(1483, 22);
            this.Scopelabel.Name = "Scopelabel";
            this.Scopelabel.Size = new System.Drawing.Size(139, 20);
            this.Scopelabel.TabIndex = 36;
            this.Scopelabel.Text = "Scope of Approval";
            // 
            // scopetextBox
            // 
            this.scopetextBox.Location = new System.Drawing.Point(1486, 45);
            this.scopetextBox.Name = "scopetextBox";
            this.scopetextBox.Size = new System.Drawing.Size(260, 26);
            this.scopetextBox.TabIndex = 35;
            // 
            // Contactlabel
            // 
            this.Contactlabel.AutoSize = true;
            this.Contactlabel.Location = new System.Drawing.Point(34, 97);
            this.Contactlabel.Name = "Contactlabel";
            this.Contactlabel.Size = new System.Drawing.Size(65, 20);
            this.Contactlabel.TabIndex = 38;
            this.Contactlabel.Text = "Contact";
            // 
            // ContacttextBox
            // 
            this.ContacttextBox.Location = new System.Drawing.Point(37, 120);
            this.ContacttextBox.Name = "ContacttextBox";
            this.ContacttextBox.Size = new System.Drawing.Size(223, 26);
            this.ContacttextBox.TabIndex = 37;
            // 
            // ExpDateLabel
            // 
            this.ExpDateLabel.AutoSize = true;
            this.ExpDateLabel.Location = new System.Drawing.Point(750, 97);
            this.ExpDateLabel.Name = "ExpDateLabel";
            this.ExpDateLabel.Size = new System.Drawing.Size(90, 20);
            this.ExpDateLabel.TabIndex = 40;
            this.ExpDateLabel.Text = "Expiry Date";
            // 
            // ExpDate
            // 
            this.ExpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.ExpDate.Location = new System.Drawing.Point(753, 120);
            this.ExpDate.Name = "ExpDate";
            this.ExpDate.Size = new System.Drawing.Size(223, 26);
            this.ExpDate.TabIndex = 39;
            // 
            // StatusLabel
            // 
            this.StatusLabel.AutoSize = true;
            this.StatusLabel.Location = new System.Drawing.Point(1116, 95);
            this.StatusLabel.Name = "StatusLabel";
            this.StatusLabel.Size = new System.Drawing.Size(56, 20);
            this.StatusLabel.TabIndex = 42;
            this.StatusLabel.Text = "Status";
            // 
            // Status
            // 
            this.Status.FormattingEnabled = true;
            this.Status.Items.AddRange(new object[] {
            "Valid",
            "Invalid"});
            this.Status.Location = new System.Drawing.Point(1121, 118);
            this.Status.Name = "Status";
            this.Status.Size = new System.Drawing.Size(223, 28);
            this.Status.TabIndex = 41;
            // 
            // ReasonOfChangeToInvalidLabel
            // 
            this.ReasonOfChangeToInvalidLabel.AutoSize = true;
            this.ReasonOfChangeToInvalidLabel.Location = new System.Drawing.Point(1484, 97);
            this.ReasonOfChangeToInvalidLabel.Name = "ReasonOfChangeToInvalidLabel";
            this.ReasonOfChangeToInvalidLabel.Size = new System.Drawing.Size(135, 20);
            this.ReasonOfChangeToInvalidLabel.TabIndex = 44;
            this.ReasonOfChangeToInvalidLabel.Text = "Reason Of Invalid";
            // 
            // ReasonOfStatusChangedToInvalidTextBox
            // 
            this.ReasonOfStatusChangedToInvalidTextBox.Location = new System.Drawing.Point(1487, 120);
            this.ReasonOfStatusChangedToInvalidTextBox.Name = "ReasonOfStatusChangedToInvalidTextBox";
            this.ReasonOfStatusChangedToInvalidTextBox.Size = new System.Drawing.Size(259, 26);
            this.ReasonOfStatusChangedToInvalidTextBox.TabIndex = 43;
            // 
            // Issuedatelabel
            // 
            this.Issuedatelabel.AutoSize = true;
            this.Issuedatelabel.Location = new System.Drawing.Point(386, 97);
            this.Issuedatelabel.Name = "Issuedatelabel";
            this.Issuedatelabel.Size = new System.Drawing.Size(87, 20);
            this.Issuedatelabel.TabIndex = 46;
            this.Issuedatelabel.Text = "Issue Date";
            // 
            // Issdate
            // 
            this.Issdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.Issdate.Location = new System.Drawing.Point(389, 120);
            this.Issdate.Name = "Issdate";
            this.Issdate.Size = new System.Drawing.Size(223, 26);
            this.Issdate.TabIndex = 45;
            // 
            // InsertButton
            // 
            this.InsertButton.Location = new System.Drawing.Point(37, 187);
            this.InsertButton.Name = "InsertButton";
            this.InsertButton.Size = new System.Drawing.Size(222, 43);
            this.InsertButton.TabIndex = 47;
            this.InsertButton.Text = "Insert";
            this.InsertButton.UseVisualStyleBackColor = true;
            this.InsertButton.Click += new System.EventHandler(this.InsertButton_Click);
            // 
            // UpdateButton
            // 
            this.UpdateButton.Location = new System.Drawing.Point(390, 187);
            this.UpdateButton.Name = "UpdateButton";
            this.UpdateButton.Size = new System.Drawing.Size(222, 43);
            this.UpdateButton.TabIndex = 48;
            this.UpdateButton.Text = "Update";
            this.UpdateButton.UseVisualStyleBackColor = true;
            this.UpdateButton.Click += new System.EventHandler(this.UpdateButton_Click);
            // 
            // ShowAllDataButton
            // 
            this.ShowAllDataButton.Location = new System.Drawing.Point(754, 187);
            this.ShowAllDataButton.Name = "ShowAllDataButton";
            this.ShowAllDataButton.Size = new System.Drawing.Size(222, 43);
            this.ShowAllDataButton.TabIndex = 49;
            this.ShowAllDataButton.Text = "Show All Data";
            this.ShowAllDataButton.UseVisualStyleBackColor = true;
            this.ShowAllDataButton.Click += new System.EventHandler(this.ShowAllDataButton_Click);
            // 
            // advancedDataGridView_EditAuthorizationForm
            // 
            this.advancedDataGridView_EditAuthorizationForm.AllowUserToAddRows = false;
            this.advancedDataGridView_EditAuthorizationForm.AllowUserToDeleteRows = false;
            this.advancedDataGridView_EditAuthorizationForm.AllowUserToResizeRows = false;
            this.advancedDataGridView_EditAuthorizationForm.AutoGenerateContextFilters = true;
            this.advancedDataGridView_EditAuthorizationForm.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.advancedDataGridView_EditAuthorizationForm.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.advancedDataGridView_EditAuthorizationForm.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Gold;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.advancedDataGridView_EditAuthorizationForm.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.advancedDataGridView_EditAuthorizationForm.ColumnHeadersHeight = 4;
            this.advancedDataGridView_EditAuthorizationForm.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.advancedDataGridView_EditAuthorizationForm.DateWithTime = false;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.advancedDataGridView_EditAuthorizationForm.DefaultCellStyle = dataGridViewCellStyle2;
            this.advancedDataGridView_EditAuthorizationForm.EnableHeadersVisualStyles = false;
            this.advancedDataGridView_EditAuthorizationForm.Location = new System.Drawing.Point(12, 255);
            this.advancedDataGridView_EditAuthorizationForm.Name = "advancedDataGridView_EditAuthorizationForm";
            this.advancedDataGridView_EditAuthorizationForm.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.Desktop;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.advancedDataGridView_EditAuthorizationForm.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.advancedDataGridView_EditAuthorizationForm.RowHeadersVisible = false;
            this.advancedDataGridView_EditAuthorizationForm.RowHeadersWidth = 62;
            this.advancedDataGridView_EditAuthorizationForm.RowTemplate.Height = 28;
            this.advancedDataGridView_EditAuthorizationForm.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.advancedDataGridView_EditAuthorizationForm.Size = new System.Drawing.Size(1900, 891);
            this.advancedDataGridView_EditAuthorizationForm.TabIndex = 50;
            this.advancedDataGridView_EditAuthorizationForm.TimeFilter = false;
            this.advancedDataGridView_EditAuthorizationForm.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.advancedDataGridView_EditAuthorizationForm_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1117, 210);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 20);
            this.label1.TabIndex = 51;
            this.label1.Text = "Total Rows: ";
            // 
            // Contractor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 1170);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.advancedDataGridView_EditAuthorizationForm);
            this.Controls.Add(this.ShowAllDataButton);
            this.Controls.Add(this.UpdateButton);
            this.Controls.Add(this.InsertButton);
            this.Controls.Add(this.Issuedatelabel);
            this.Controls.Add(this.Issdate);
            this.Controls.Add(this.ReasonOfChangeToInvalidLabel);
            this.Controls.Add(this.ReasonOfStatusChangedToInvalidTextBox);
            this.Controls.Add(this.StatusLabel);
            this.Controls.Add(this.Status);
            this.Controls.Add(this.ExpDateLabel);
            this.Controls.Add(this.ExpDate);
            this.Controls.Add(this.Contactlabel);
            this.Controls.Add(this.ContacttextBox);
            this.Controls.Add(this.Scopelabel);
            this.Controls.Add(this.scopetextBox);
            this.Controls.Add(this.TypeComboBox);
            this.Controls.Add(this.TypeLabel);
            this.Controls.Add(this.AppNolabel);
            this.Controls.Add(this.AppNotextBox);
            this.Controls.Add(this.Addlabel);
            this.Controls.Add(this.AddTextBox);
            this.Controls.Add(this.OrgLabel);
            this.Controls.Add(this.OrgTextBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Contractor";
            this.Text = "Contractor/ Supplier/ Calibration Agency";
            this.Load += new System.EventHandler(this.Contractor_Load);
            ((System.ComponentModel.ISupportInitialize)(this.advancedDataGridView_EditAuthorizationForm)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void StaffIDLabel_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.Label OrgLabel;
        private System.Windows.Forms.TextBox OrgTextBox;
        private System.Windows.Forms.Label Addlabel;
        private System.Windows.Forms.TextBox AddTextBox;
        private System.Windows.Forms.Label AppNolabel;
        private System.Windows.Forms.TextBox AppNotextBox;
        private System.Windows.Forms.ComboBox TypeComboBox;
        private System.Windows.Forms.Label TypeLabel;
        private System.Windows.Forms.Label Scopelabel;
        private System.Windows.Forms.TextBox scopetextBox;
        private System.Windows.Forms.Label Contactlabel;
        private System.Windows.Forms.TextBox ContacttextBox;
        private System.Windows.Forms.Label ExpDateLabel;
        private System.Windows.Forms.DateTimePicker ExpDate;
        private System.Windows.Forms.Label StatusLabel;
        private System.Windows.Forms.ComboBox Status;
        private System.Windows.Forms.Label ReasonOfChangeToInvalidLabel;
        private System.Windows.Forms.TextBox ReasonOfStatusChangedToInvalidTextBox;
        private System.Windows.Forms.Label Issuedatelabel;
        private System.Windows.Forms.DateTimePicker Issdate;
        private System.Windows.Forms.Button InsertButton;
        private System.Windows.Forms.Button UpdateButton;
        private System.Windows.Forms.Button ShowAllDataButton;
        private ADGV.AdvancedDataGridView advancedDataGridView_EditAuthorizationForm;
        private System.Windows.Forms.Label label1;
    }
}