
using System;

namespace AMOEMSUN
{
    partial class QNform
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(QNform));
            this.RSboxdate = new System.Windows.Forms.DateTimePicker();
            this.SubjecttextBox = new System.Windows.Forms.TextBox();
            this.Issdate = new System.Windows.Forms.DateTimePicker();
            this.StatusBox = new System.Windows.Forms.ComboBox();
            this.ApplicabilitytextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ADGVQN = new ADGV.AdvancedDataGridView();
            this.ShowAllDataButton = new System.Windows.Forms.Button();
            this.UpdateButton = new System.Windows.Forms.Button();
            this.InsertButton = new System.Windows.Forms.Button();
            this.RSDeadline = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();
            this.ApplicabilityLabel = new System.Windows.Forms.Label();
            this.Isslabel = new System.Windows.Forms.Label();
            this.Subjectlabel = new System.Windows.Forms.Label();
            this.QNnumber = new System.Windows.Forms.Label();
            this.QNnumberTextBox = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.ADGVQN)).BeginInit();
            this.SuspendLayout();
            // 
            // RSboxdate
            // 
            this.RSboxdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.RSboxdate.Location = new System.Drawing.Point(376, 105);
            this.RSboxdate.Name = "RSboxdate";
            this.RSboxdate.Size = new System.Drawing.Size(226, 26);
            this.RSboxdate.TabIndex = 160;
            // 
            // SubjecttextBox
            // 
            this.SubjecttextBox.Location = new System.Drawing.Point(376, 28);
            this.SubjecttextBox.Name = "SubjecttextBox";
            this.SubjecttextBox.Size = new System.Drawing.Size(226, 26);
            this.SubjecttextBox.TabIndex = 159;
            // 
            // Issdate
            // 
            this.Issdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.Issdate.Location = new System.Drawing.Point(47, 105);
            this.Issdate.Name = "Issdate";
            this.Issdate.Size = new System.Drawing.Size(226, 26);
            this.Issdate.TabIndex = 158;
            // 
            // StatusBox
            // 
            this.StatusBox.FormattingEnabled = true;
            this.StatusBox.Items.AddRange(new object[] {
            "Opening",
            "Closed"});
            this.StatusBox.Location = new System.Drawing.Point(707, 101);
            this.StatusBox.Name = "StatusBox";
            this.StatusBox.Size = new System.Drawing.Size(226, 28);
            this.StatusBox.TabIndex = 155;
            // 
            // ApplicabilitytextBox
            // 
            this.ApplicabilitytextBox.Location = new System.Drawing.Point(705, 28);
            this.ApplicabilitytextBox.Name = "ApplicabilitytextBox";
            this.ApplicabilitytextBox.Size = new System.Drawing.Size(227, 26);
            this.ApplicabilitytextBox.TabIndex = 153;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1016, 189);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 20);
            this.label1.TabIndex = 152;
            this.label1.Text = "Total Rows: ";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // ADGVQN
            // 
            this.ADGVQN.AllowUserToAddRows = false;
            this.ADGVQN.AllowUserToDeleteRows = false;
            this.ADGVQN.AllowUserToResizeRows = false;
            this.ADGVQN.AutoGenerateContextFilters = true;
            this.ADGVQN.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.ADGVQN.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.ADGVQN.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Gold;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ADGVQN.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.ADGVQN.ColumnHeadersHeight = 4;
            this.ADGVQN.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.ADGVQN.DateWithTime = false;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.ADGVQN.DefaultCellStyle = dataGridViewCellStyle2;
            this.ADGVQN.EnableHeadersVisualStyles = false;
            this.ADGVQN.Location = new System.Drawing.Point(12, 234);
            this.ADGVQN.Name = "ADGVQN";
            this.ADGVQN.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.Desktop;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ADGVQN.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.ADGVQN.RowHeadersVisible = false;
            this.ADGVQN.RowHeadersWidth = 62;
            this.ADGVQN.RowTemplate.Height = 28;
            this.ADGVQN.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.ADGVQN.Size = new System.Drawing.Size(1154, 509);
            this.ADGVQN.TabIndex = 151;
            this.ADGVQN.TimeFilter = false;
            this.ADGVQN.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ADGVQN_CellContentClick);
            // 
            // ShowAllDataButton
            // 
            this.ShowAllDataButton.Location = new System.Drawing.Point(707, 161);
            this.ShowAllDataButton.Name = "ShowAllDataButton";
            this.ShowAllDataButton.Size = new System.Drawing.Size(225, 48);
            this.ShowAllDataButton.TabIndex = 150;
            this.ShowAllDataButton.Text = "Show All Data";
            this.ShowAllDataButton.UseVisualStyleBackColor = true;
            this.ShowAllDataButton.Click += new System.EventHandler(this.ShowAllDataButton_Click);
            // 
            // UpdateButton
            // 
            this.UpdateButton.Location = new System.Drawing.Point(376, 161);
            this.UpdateButton.Name = "UpdateButton";
            this.UpdateButton.Size = new System.Drawing.Size(225, 48);
            this.UpdateButton.TabIndex = 149;
            this.UpdateButton.Text = "Update";
            this.UpdateButton.UseVisualStyleBackColor = true;
            this.UpdateButton.Click += new System.EventHandler(this.UpdateButton_Click);
            // 
            // InsertButton
            // 
            this.InsertButton.Location = new System.Drawing.Point(51, 161);
            this.InsertButton.Name = "InsertButton";
            this.InsertButton.Size = new System.Drawing.Size(225, 48);
            this.InsertButton.TabIndex = 148;
            this.InsertButton.Text = "Insert";
            this.InsertButton.UseVisualStyleBackColor = true;
            this.InsertButton.Click += new System.EventHandler(this.InsertButton_Click);
            // 
            // RSDeadline
            // 
            this.RSDeadline.AutoSize = true;
            this.RSDeadline.Location = new System.Drawing.Point(377, 80);
            this.RSDeadline.Name = "RSDeadline";
            this.RSDeadline.Size = new System.Drawing.Size(182, 20);
            this.RSDeadline.TabIndex = 147;
            this.RSDeadline.Text = "Read and Sign Deadline";
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Location = new System.Drawing.Point(707, 76);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(56, 20);
            this.statusLabel.TabIndex = 146;
            this.statusLabel.Text = "Status";
            // 
            // ApplicabilityLabel
            // 
            this.ApplicabilityLabel.AutoSize = true;
            this.ApplicabilityLabel.Location = new System.Drawing.Point(704, 3);
            this.ApplicabilityLabel.Name = "ApplicabilityLabel";
            this.ApplicabilityLabel.Size = new System.Drawing.Size(91, 20);
            this.ApplicabilityLabel.TabIndex = 144;
            this.ApplicabilityLabel.Text = "Applicability";
            // 
            // Isslabel
            // 
            this.Isslabel.AutoSize = true;
            this.Isslabel.Location = new System.Drawing.Point(47, 82);
            this.Isslabel.Name = "Isslabel";
            this.Isslabel.Size = new System.Drawing.Size(87, 20);
            this.Isslabel.TabIndex = 143;
            this.Isslabel.Text = "Issue Date";
            // 
            // Subjectlabel
            // 
            this.Subjectlabel.AutoSize = true;
            this.Subjectlabel.Location = new System.Drawing.Point(374, 5);
            this.Subjectlabel.Name = "Subjectlabel";
            this.Subjectlabel.Size = new System.Drawing.Size(63, 20);
            this.Subjectlabel.TabIndex = 142;
            this.Subjectlabel.Text = "Subject";
            // 
            // QNnumber
            // 
            this.QNnumber.AutoSize = true;
            this.QNnumber.Location = new System.Drawing.Point(51, 5);
            this.QNnumber.Name = "QNnumber";
            this.QNnumber.Size = new System.Drawing.Size(166, 20);
            this.QNnumber.TabIndex = 141;
            this.QNnumber.Text = "Quality Notice Number";
            // 
            // QNnumberTextBox
            // 
            this.QNnumberTextBox.Location = new System.Drawing.Point(51, 28);
            this.QNnumberTextBox.Name = "QNnumberTextBox";
            this.QNnumberTextBox.Size = new System.Drawing.Size(226, 26);
            this.QNnumberTextBox.TabIndex = 140;
            // 
            // QNform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1178, 744);
            this.Controls.Add(this.RSboxdate);
            this.Controls.Add(this.SubjecttextBox);
            this.Controls.Add(this.Issdate);
            this.Controls.Add(this.StatusBox);
            this.Controls.Add(this.ApplicabilitytextBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ADGVQN);
            this.Controls.Add(this.ShowAllDataButton);
            this.Controls.Add(this.UpdateButton);
            this.Controls.Add(this.InsertButton);
            this.Controls.Add(this.RSDeadline);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.ApplicabilityLabel);
            this.Controls.Add(this.Isslabel);
            this.Controls.Add(this.Subjectlabel);
            this.Controls.Add(this.QNnumber);
            this.Controls.Add(this.QNnumberTextBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "QNform";
            this.Text = "Quality Notice";
            this.Load += new System.EventHandler(this.QNform_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ADGVQN)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void label1_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.DateTimePicker RSboxdate;
        private System.Windows.Forms.TextBox SubjecttextBox;
        private System.Windows.Forms.DateTimePicker Issdate;
        private System.Windows.Forms.ComboBox StatusBox;
        private System.Windows.Forms.TextBox ApplicabilitytextBox;
        private System.Windows.Forms.Label label1;
        private ADGV.AdvancedDataGridView ADGVQN;
        private System.Windows.Forms.Button ShowAllDataButton;
        private System.Windows.Forms.Button UpdateButton;
        private System.Windows.Forms.Button InsertButton;
        private System.Windows.Forms.Label RSDeadline;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Label ApplicabilityLabel;
        private System.Windows.Forms.Label Isslabel;
        private System.Windows.Forms.Label Subjectlabel;
        private System.Windows.Forms.Label QNnumber;
        private System.Windows.Forms.TextBox QNnumberTextBox;
    }
}