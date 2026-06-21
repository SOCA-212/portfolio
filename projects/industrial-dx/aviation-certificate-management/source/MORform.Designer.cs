
namespace AMOEMSUN
{
    partial class MORform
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MORform));
            this.Reportdate = new System.Windows.Forms.DateTimePicker();
            this.Closedate = new System.Windows.Forms.DateTimePicker();
            this.CATtextBox = new System.Windows.Forms.ComboBox();
            this.StatusBox = new System.Windows.Forms.ComboBox();
            this.closedatelabel = new System.Windows.Forms.Label();
            this.ReportbytextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ADGVMOR = new ADGV.AdvancedDataGridView();
            this.ShowAllDataButton = new System.Windows.Forms.Button();
            this.UpdateButton = new System.Windows.Forms.Button();
            this.InsertButton = new System.Windows.Forms.Button();
            this.Deadline = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();
            this.CATlabel = new System.Windows.Forms.Label();
            this.reportbyLabel = new System.Windows.Forms.Label();
            this.reportdatelabel = new System.Windows.Forms.Label();
            this.OcDcrlabel = new System.Windows.Forms.Label();
            this.MORnumber = new System.Windows.Forms.Label();
            this.MORnumberTextBox = new System.Windows.Forms.TextBox();
            this.OcDcrstextBox = new System.Windows.Forms.TextBox();
            this.Deadlineboxdate = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.ADGVMOR)).BeginInit();
            this.SuspendLayout();
            // 
            // Reportdate
            // 
            this.Reportdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.Reportdate.Location = new System.Drawing.Point(767, 28);
            this.Reportdate.Name = "Reportdate";
            this.Reportdate.Size = new System.Drawing.Size(226, 26);
            this.Reportdate.TabIndex = 137;
            // 
            // Closedate
            // 
            this.Closedate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.Closedate.Location = new System.Drawing.Point(1137, 105);
            this.Closedate.Name = "Closedate";
            this.Closedate.Size = new System.Drawing.Size(226, 26);
            this.Closedate.TabIndex = 136;
            // 
            // CATtextBox
            // 
            this.CATtextBox.FormattingEnabled = true;
            this.CATtextBox.Items.AddRange(new object[] {
            "A",
            "B",
            "C",
            "D",
            "Other",
            "N/A"});
            this.CATtextBox.Location = new System.Drawing.Point(51, 101);
            this.CATtextBox.Name = "CATtextBox";
            this.CATtextBox.Size = new System.Drawing.Size(226, 28);
            this.CATtextBox.TabIndex = 135;
            // 
            // StatusBox
            // 
            this.StatusBox.FormattingEnabled = true;
            this.StatusBox.Items.AddRange(new object[] {
            "Opening",
            "Closed"});
            this.StatusBox.Location = new System.Drawing.Point(767, 101);
            this.StatusBox.Name = "StatusBox";
            this.StatusBox.Size = new System.Drawing.Size(226, 28);
            this.StatusBox.TabIndex = 134;
            // 
            // closedatelabel
            // 
            this.closedatelabel.AutoSize = true;
            this.closedatelabel.Location = new System.Drawing.Point(1136, 82);
            this.closedatelabel.Name = "closedatelabel";
            this.closedatelabel.Size = new System.Drawing.Size(97, 20);
            this.closedatelabel.TabIndex = 132;
            this.closedatelabel.Text = "Closed Date";
            // 
            // ReportbytextBox
            // 
            this.ReportbytextBox.Location = new System.Drawing.Point(1134, 28);
            this.ReportbytextBox.Name = "ReportbytextBox";
            this.ReportbytextBox.Size = new System.Drawing.Size(227, 26);
            this.ReportbytextBox.TabIndex = 131;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1160, 189);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 20);
            this.label1.TabIndex = 130;
            this.label1.Text = "Total Rows: ";
            // 
            // ADGVMOR
            // 
            this.ADGVMOR.AllowUserToAddRows = false;
            this.ADGVMOR.AllowUserToDeleteRows = false;
            this.ADGVMOR.AllowUserToResizeRows = false;
            this.ADGVMOR.AutoGenerateContextFilters = true;
            this.ADGVMOR.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.ADGVMOR.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.ADGVMOR.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Gold;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ADGVMOR.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.ADGVMOR.ColumnHeadersHeight = 4;
            this.ADGVMOR.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.ADGVMOR.DateWithTime = false;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.ADGVMOR.DefaultCellStyle = dataGridViewCellStyle2;
            this.ADGVMOR.EnableHeadersVisualStyles = false;
            this.ADGVMOR.Location = new System.Drawing.Point(12, 234);
            this.ADGVMOR.Name = "ADGVMOR";
            this.ADGVMOR.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.Desktop;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ADGVMOR.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.ADGVMOR.RowHeadersVisible = false;
            this.ADGVMOR.RowHeadersWidth = 62;
            this.ADGVMOR.RowTemplate.Height = 28;
            this.ADGVMOR.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.ADGVMOR.Size = new System.Drawing.Size(1854, 887);
            this.ADGVMOR.TabIndex = 129;
            this.ADGVMOR.TimeFilter = false;
            this.ADGVMOR.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ADGVMOR_CellContentClick);
            // 
            // ShowAllDataButton
            // 
            this.ShowAllDataButton.Location = new System.Drawing.Point(767, 161);
            this.ShowAllDataButton.Name = "ShowAllDataButton";
            this.ShowAllDataButton.Size = new System.Drawing.Size(225, 48);
            this.ShowAllDataButton.TabIndex = 128;
            this.ShowAllDataButton.Text = "Show All Data";
            this.ShowAllDataButton.UseVisualStyleBackColor = true;
            this.ShowAllDataButton.Click += new System.EventHandler(this.ShowAllDataButton_Click);
            // 
            // UpdateButton
            // 
            this.UpdateButton.Location = new System.Drawing.Point(402, 161);
            this.UpdateButton.Name = "UpdateButton";
            this.UpdateButton.Size = new System.Drawing.Size(225, 48);
            this.UpdateButton.TabIndex = 127;
            this.UpdateButton.Text = "Update";
            this.UpdateButton.UseVisualStyleBackColor = true;
            this.UpdateButton.Click += new System.EventHandler(this.UpdateButton_Click);
            // 
            // InsertButton
            // 
            this.InsertButton.Location = new System.Drawing.Point(51, 161);
            this.InsertButton.Name = "InsertButton";
            this.InsertButton.Size = new System.Drawing.Size(225, 48);
            this.InsertButton.TabIndex = 126;
            this.InsertButton.Text = "Insert";
            this.InsertButton.UseVisualStyleBackColor = true;
            this.InsertButton.Click += new System.EventHandler(this.InsertButton_Click);
            // 
            // Deadline
            // 
            this.Deadline.AutoSize = true;
            this.Deadline.Location = new System.Drawing.Point(403, 80);
            this.Deadline.Name = "Deadline";
            this.Deadline.Size = new System.Drawing.Size(72, 20);
            this.Deadline.TabIndex = 125;
            this.Deadline.Text = "Deadline";
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Location = new System.Drawing.Point(767, 76);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(56, 20);
            this.statusLabel.TabIndex = 124;
            this.statusLabel.Text = "Status";
            // 
            // CATlabel
            // 
            this.CATlabel.AutoSize = true;
            this.CATlabel.Location = new System.Drawing.Point(51, 80);
            this.CATlabel.Name = "CATlabel";
            this.CATlabel.Size = new System.Drawing.Size(40, 20);
            this.CATlabel.TabIndex = 123;
            this.CATlabel.Text = "CAT";
            // 
            // reportbyLabel
            // 
            this.reportbyLabel.AutoSize = true;
            this.reportbyLabel.Location = new System.Drawing.Point(1133, 3);
            this.reportbyLabel.Name = "reportbyLabel";
            this.reportbyLabel.Size = new System.Drawing.Size(78, 20);
            this.reportbyLabel.TabIndex = 122;
            this.reportbyLabel.Text = "Report by";
            // 
            // reportdatelabel
            // 
            this.reportdatelabel.AutoSize = true;
            this.reportdatelabel.Location = new System.Drawing.Point(767, 5);
            this.reportdatelabel.Name = "reportdatelabel";
            this.reportdatelabel.Size = new System.Drawing.Size(115, 20);
            this.reportdatelabel.TabIndex = 121;
            this.reportdatelabel.Text = "Date of Report";
            // 
            // OcDcrlabel
            // 
            this.OcDcrlabel.AutoSize = true;
            this.OcDcrlabel.Location = new System.Drawing.Point(400, 5);
            this.OcDcrlabel.Name = "OcDcrlabel";
            this.OcDcrlabel.Size = new System.Drawing.Size(179, 20);
            this.OcDcrlabel.TabIndex = 119;
            this.OcDcrlabel.Text = "Occurrence Description ";
            // 
            // MORnumber
            // 
            this.MORnumber.AutoSize = true;
            this.MORnumber.Location = new System.Drawing.Point(51, 5);
            this.MORnumber.Name = "MORnumber";
            this.MORnumber.Size = new System.Drawing.Size(106, 20);
            this.MORnumber.TabIndex = 118;
            this.MORnumber.Text = "MOR Number";
            // 
            // MORnumberTextBox
            // 
            this.MORnumberTextBox.Location = new System.Drawing.Point(51, 28);
            this.MORnumberTextBox.Name = "MORnumberTextBox";
            this.MORnumberTextBox.Size = new System.Drawing.Size(226, 26);
            this.MORnumberTextBox.TabIndex = 117;
            // 
            // OcDcrstextBox
            // 
            this.OcDcrstextBox.Location = new System.Drawing.Point(402, 28);
            this.OcDcrstextBox.Name = "OcDcrstextBox";
            this.OcDcrstextBox.Size = new System.Drawing.Size(226, 26);
            this.OcDcrstextBox.TabIndex = 138;
            // 
            // Deadlineboxdate
            // 
            this.Deadlineboxdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.Deadlineboxdate.Location = new System.Drawing.Point(402, 105);
            this.Deadlineboxdate.Name = "Deadlineboxdate";
            this.Deadlineboxdate.Size = new System.Drawing.Size(226, 26);
            this.Deadlineboxdate.TabIndex = 139;
            // 
            // MORform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1878, 1144);
            this.Controls.Add(this.Deadlineboxdate);
            this.Controls.Add(this.OcDcrstextBox);
            this.Controls.Add(this.Reportdate);
            this.Controls.Add(this.Closedate);
            this.Controls.Add(this.CATtextBox);
            this.Controls.Add(this.StatusBox);
            this.Controls.Add(this.closedatelabel);
            this.Controls.Add(this.ReportbytextBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ADGVMOR);
            this.Controls.Add(this.ShowAllDataButton);
            this.Controls.Add(this.UpdateButton);
            this.Controls.Add(this.InsertButton);
            this.Controls.Add(this.Deadline);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.CATlabel);
            this.Controls.Add(this.reportbyLabel);
            this.Controls.Add(this.reportdatelabel);
            this.Controls.Add(this.OcDcrlabel);
            this.Controls.Add(this.MORnumber);
            this.Controls.Add(this.MORnumberTextBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MORform";
            this.Text = "Mandatory Occurrence Report";
            this.Load += new System.EventHandler(this.MORform_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ADGVMOR)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker Reportdate;
        private System.Windows.Forms.DateTimePicker Closedate;
        private System.Windows.Forms.ComboBox CATtextBox;
        private System.Windows.Forms.ComboBox StatusBox;
        private System.Windows.Forms.Label closedatelabel;
        private System.Windows.Forms.TextBox ReportbytextBox;
        private System.Windows.Forms.Label label1;
        private ADGV.AdvancedDataGridView ADGVMOR;
        private System.Windows.Forms.Button ShowAllDataButton;
        private System.Windows.Forms.Button UpdateButton;
        private System.Windows.Forms.Button InsertButton;
        private System.Windows.Forms.Label Deadline;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Label CATlabel;
        private System.Windows.Forms.Label reportbyLabel;
        private System.Windows.Forms.Label reportdatelabel;
        private System.Windows.Forms.Label OcDcrlabel;
        private System.Windows.Forms.Label MORnumber;
        private System.Windows.Forms.TextBox MORnumberTextBox;
        private System.Windows.Forms.TextBox OcDcrstextBox;
        private System.Windows.Forms.DateTimePicker Deadlineboxdate;
    }
}