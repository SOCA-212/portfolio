namespace AMOEM
{
    partial class EditQualifiedJobForm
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditQualifiedJobForm));
            this.advancedDataGridView1 = new ADGV.AdvancedDataGridView();
            this.StaffIDTextBox = new System.Windows.Forms.TextBox();
            this.JobPositionComboBox = new System.Windows.Forms.ComboBox();
            this.RefNoTextBox = new System.Windows.Forms.TextBox();
            this.AircraftEngineComboBox = new System.Windows.Forms.ComboBox();
            this.DetailComboBox = new System.Windows.Forms.ComboBox();
            this.IssueDate = new System.Windows.Forms.DateTimePicker();
            this.ExpiryDate = new System.Windows.Forms.DateTimePicker();
            this.ReasonOfInvalidTextBox = new System.Windows.Forms.TextBox();
            this.DateOfChange = new System.Windows.Forms.DateTimePicker();
            this.UpdateButton = new System.Windows.Forms.Button();
            this.ShowAllQualifiedJobButton = new System.Windows.Forms.Button();
            this.DeleteButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.StatusComboBox = new System.Windows.Forms.ComboBox();
            this.AutoInsertQualificationButton = new System.Windows.Forms.Button();
            this.TypeOfIssueTextBox = new System.Windows.Forms.TextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.advancedDataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // advancedDataGridView1
            // 
            this.advancedDataGridView1.AllowUserToAddRows = false;
            this.advancedDataGridView1.AllowUserToDeleteRows = false;
            this.advancedDataGridView1.AllowUserToResizeColumns = false;
            this.advancedDataGridView1.AllowUserToResizeRows = false;
            this.advancedDataGridView1.AutoGenerateContextFilters = true;
            this.advancedDataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.advancedDataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.advancedDataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Gold;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.advancedDataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.advancedDataGridView1.ColumnHeadersHeight = 4;
            this.advancedDataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.advancedDataGridView1.DateWithTime = false;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.advancedDataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.advancedDataGridView1.EnableHeadersVisualStyles = false;
            this.advancedDataGridView1.Location = new System.Drawing.Point(12, 169);
            this.advancedDataGridView1.Name = "advancedDataGridView1";
            this.advancedDataGridView1.ReadOnly = true;
            this.advancedDataGridView1.RowHeadersVisible = false;
            this.advancedDataGridView1.RowHeadersWidth = 62;
            this.advancedDataGridView1.RowTemplate.Height = 28;
            this.advancedDataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.advancedDataGridView1.Size = new System.Drawing.Size(1854, 763);
            this.advancedDataGridView1.TabIndex = 0;
            this.advancedDataGridView1.TimeFilter = false;
            this.advancedDataGridView1.SortStringChanged += new System.EventHandler(this.advancedDataGridView1_SortStringChanged);
            this.advancedDataGridView1.FilterStringChanged += new System.EventHandler(this.advancedDataGridView1_FilterStringChanged);
            this.advancedDataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.advancedDataGridView1_CellClick);
            this.advancedDataGridView1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.advancedDataGridView1_KeyDown);
            // 
            // StaffIDTextBox
            // 
            this.StaffIDTextBox.Location = new System.Drawing.Point(74, 38);
            this.StaffIDTextBox.Name = "StaffIDTextBox";
            this.StaffIDTextBox.Size = new System.Drawing.Size(200, 26);
            this.StaffIDTextBox.TabIndex = 1;
            // 
            // JobPositionComboBox
            // 
            this.JobPositionComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.JobPositionComboBox.FormattingEnabled = true;
            this.JobPositionComboBox.Items.AddRange(new object[] {
            "TECH SERVICE ENGINEER",
            "MCC CONTROLLER",
            "MAINTENANCE RECORD CONTROLLER",
            "QUALIFIED MECHANICS",
            "SUPERVISOR",
            "SAFETY & QUALITY ENGINEER",
            "STORE KEEPER",
            "TOOL CONTROLLER",
            "AMO STAFF",
            "RAMP DRIVER-1",
            "RAMP DRIVER-2",
            "RAMP DRIVER-3",
            "RAMP DRIVER-4"});
            this.JobPositionComboBox.Location = new System.Drawing.Point(328, 37);
            this.JobPositionComboBox.Name = "JobPositionComboBox";
            this.JobPositionComboBox.Size = new System.Drawing.Size(200, 28);
            this.JobPositionComboBox.TabIndex = 3;
            this.JobPositionComboBox.SelectedIndexChanged += new System.EventHandler(this.JobPositionComboBox_SelectedIndexChanged);
            // 
            // RefNoTextBox
            // 
            this.RefNoTextBox.Location = new System.Drawing.Point(584, 38);
            this.RefNoTextBox.Name = "RefNoTextBox";
            this.RefNoTextBox.Size = new System.Drawing.Size(200, 26);
            this.RefNoTextBox.TabIndex = 4;
            // 
            // AircraftEngineComboBox
            // 
            this.AircraftEngineComboBox.FormattingEnabled = true;
            this.AircraftEngineComboBox.Items.AddRange(new object[] {
            "A320/A321",
            "B787",
            "A320/A321/B787",
            "N/A"});
            this.AircraftEngineComboBox.Location = new System.Drawing.Point(838, 37);
            this.AircraftEngineComboBox.Name = "AircraftEngineComboBox";
            this.AircraftEngineComboBox.Size = new System.Drawing.Size(200, 28);
            this.AircraftEngineComboBox.TabIndex = 5;
            this.AircraftEngineComboBox.SelectedIndexChanged += new System.EventHandler(this.AircraftEngineComboBox_SelectedIndexChanged);
            // 
            // DetailComboBox
            // 
            this.DetailComboBox.FormattingEnabled = true;
            this.DetailComboBox.Items.AddRange(new object[] {
            "Job Scope in MOPM 3.12.3.1",
            "Job Scope in MOPM 3.12.3.2",
            "MCC control function",
            "Production control function",
            "Job Scope in MOPM 3.12.3.3",
            "Direct and oversee CAT B1 works",
            "Direct and oversee CAT B2 works",
            "Direct and oversee CAT B1 works/ Work package handling",
            "Direct and oversee CAT B2 works/ Work package handling",
            "Job Scope in MOPM 3.12.3.5",
            "Perform maintenance tasks under supervision of Supervisor",
            "Job Scope in MOPM 3.12.3.6",
            "Job Scope in MOPM 3.12.3.7",
            "Performing the incoming inspection, acceptance and tagging, registering of T&E",
            "Evaluate and establish the T&E maintenance program",
            "Evaluate and establish the T&E calibration program",
            "Evaluate, classify and determine the calibration requirements",
            "Job Scope in MOPM 3.12.3.8",
            "Điều khiển xe ô tô thông thường",
            "Điều khiển xe đầu kéo",
            "Điều khiển xe bán tải kéo rơ moóc",
            "Vận hành thiết bị cấp điện cho tàu bay"});
            this.DetailComboBox.Location = new System.Drawing.Point(1094, 35);
            this.DetailComboBox.Name = "DetailComboBox";
            this.DetailComboBox.Size = new System.Drawing.Size(468, 28);
            this.DetailComboBox.TabIndex = 6;
            // 
            // IssueDate
            // 
            this.IssueDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.IssueDate.Location = new System.Drawing.Point(74, 106);
            this.IssueDate.Name = "IssueDate";
            this.IssueDate.Size = new System.Drawing.Size(200, 26);
            this.IssueDate.TabIndex = 7;
            this.IssueDate.ValueChanged += new System.EventHandler(this.IssueDate_ValueChanged);
            // 
            // ExpiryDate
            // 
            this.ExpiryDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.ExpiryDate.Location = new System.Drawing.Point(328, 106);
            this.ExpiryDate.Name = "ExpiryDate";
            this.ExpiryDate.Size = new System.Drawing.Size(200, 26);
            this.ExpiryDate.TabIndex = 8;
            this.ExpiryDate.ValueChanged += new System.EventHandler(this.ExpiryDate_ValueChanged);
            // 
            // ReasonOfInvalidTextBox
            // 
            this.ReasonOfInvalidTextBox.Location = new System.Drawing.Point(1094, 106);
            this.ReasonOfInvalidTextBox.Name = "ReasonOfInvalidTextBox";
            this.ReasonOfInvalidTextBox.Size = new System.Drawing.Size(200, 26);
            this.ReasonOfInvalidTextBox.TabIndex = 10;
            // 
            // DateOfChange
            // 
            this.DateOfChange.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.DateOfChange.Location = new System.Drawing.Point(1348, 106);
            this.DateOfChange.Name = "DateOfChange";
            this.DateOfChange.Size = new System.Drawing.Size(200, 26);
            this.DateOfChange.TabIndex = 11;
            this.DateOfChange.ValueChanged += new System.EventHandler(this.DateOfChange_ValueChanged);
            // 
            // UpdateButton
            // 
            this.UpdateButton.Location = new System.Drawing.Point(1582, 98);
            this.UpdateButton.Name = "UpdateButton";
            this.UpdateButton.Size = new System.Drawing.Size(122, 37);
            this.UpdateButton.TabIndex = 12;
            this.UpdateButton.Text = "Update";
            this.UpdateButton.UseVisualStyleBackColor = true;
            this.UpdateButton.Click += new System.EventHandler(this.UpdateButton_Click);
            // 
            // ShowAllQualifiedJobButton
            // 
            this.ShowAllQualifiedJobButton.Location = new System.Drawing.Point(1582, 34);
            this.ShowAllQualifiedJobButton.Name = "ShowAllQualifiedJobButton";
            this.ShowAllQualifiedJobButton.Size = new System.Drawing.Size(122, 37);
            this.ShowAllQualifiedJobButton.TabIndex = 13;
            this.ShowAllQualifiedJobButton.Text = "Show All";
            this.ShowAllQualifiedJobButton.UseVisualStyleBackColor = true;
            this.ShowAllQualifiedJobButton.Click += new System.EventHandler(this.ShowAllQualifiedJobButton_Click);
            // 
            // DeleteButton
            // 
            this.DeleteButton.Location = new System.Drawing.Point(1734, 102);
            this.DeleteButton.Name = "DeleteButton";
            this.DeleteButton.Size = new System.Drawing.Size(122, 37);
            this.DeleteButton.TabIndex = 14;
            this.DeleteButton.Text = "Insert";
            this.DeleteButton.UseVisualStyleBackColor = true;
            this.DeleteButton.Click += new System.EventHandler(this.InsertButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 146);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 20);
            this.label1.TabIndex = 15;
            this.label1.Text = "Total Rows: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(69, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 20);
            this.label2.TabIndex = 16;
            this.label2.Text = "Staff ID";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(324, 15);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(95, 20);
            this.label4.TabIndex = 18;
            this.label4.Text = "Job Position";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(579, 15);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(59, 20);
            this.label5.TabIndex = 19;
            this.label5.Text = "Ref No";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(834, 14);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(152, 20);
            this.label6.TabIndex = 20;
            this.label6.Text = "Aircraft/Engine Type";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(1089, 12);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(214, 20);
            this.label7.TabIndex = 21;
            this.label7.Text = "Detail of Approved Functions";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(69, 83);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(48, 20);
            this.label8.TabIndex = 22;
            this.label8.Text = "Issue";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(324, 83);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(51, 20);
            this.label9.TabIndex = 23;
            this.label9.Text = "Expiry";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(579, 83);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(56, 20);
            this.label10.TabIndex = 24;
            this.label10.Text = "Status";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(1090, 83);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(135, 20);
            this.label11.TabIndex = 25;
            this.label11.Text = "Reason Of Invalid";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(1346, 83);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(125, 20);
            this.label12.TabIndex = 26;
            this.label12.Text = "Date Of Change";
            // 
            // StatusComboBox
            // 
            this.StatusComboBox.FormattingEnabled = true;
            this.StatusComboBox.Items.AddRange(new object[] {
            "Valid",
            "Invalid"});
            this.StatusComboBox.Location = new System.Drawing.Point(584, 105);
            this.StatusComboBox.Name = "StatusComboBox";
            this.StatusComboBox.Size = new System.Drawing.Size(200, 28);
            this.StatusComboBox.TabIndex = 27;
            // 
            // AutoInsertQualificationButton
            // 
            this.AutoInsertQualificationButton.Location = new System.Drawing.Point(1734, 23);
            this.AutoInsertQualificationButton.Name = "AutoInsertQualificationButton";
            this.AutoInsertQualificationButton.Size = new System.Drawing.Size(122, 58);
            this.AutoInsertQualificationButton.TabIndex = 28;
            this.AutoInsertQualificationButton.Text = "Auto Insert Qualification";
            this.AutoInsertQualificationButton.UseVisualStyleBackColor = true;
            this.AutoInsertQualificationButton.Visible = false;
            this.AutoInsertQualificationButton.Click += new System.EventHandler(this.AutoInsertQualificationButton_Click);
            // 
            // TypeOfIssueTextBox
            // 
            this.TypeOfIssueTextBox.Location = new System.Drawing.Point(838, 106);
            this.TypeOfIssueTextBox.Name = "TypeOfIssueTextBox";
            this.TypeOfIssueTextBox.Size = new System.Drawing.Size(200, 26);
            this.TypeOfIssueTextBox.TabIndex = 29;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(834, 83);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 20);
            this.label3.TabIndex = 31;
            this.label3.Text = "Type Of Issue";
            // 
            // EditQualifiedJobForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1875, 925);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.TypeOfIssueTextBox);
            this.Controls.Add(this.AutoInsertQualificationButton);
            this.Controls.Add(this.StatusComboBox);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.DeleteButton);
            this.Controls.Add(this.ShowAllQualifiedJobButton);
            this.Controls.Add(this.UpdateButton);
            this.Controls.Add(this.DateOfChange);
            this.Controls.Add(this.ReasonOfInvalidTextBox);
            this.Controls.Add(this.ExpiryDate);
            this.Controls.Add(this.IssueDate);
            this.Controls.Add(this.DetailComboBox);
            this.Controls.Add(this.AircraftEngineComboBox);
            this.Controls.Add(this.RefNoTextBox);
            this.Controls.Add(this.JobPositionComboBox);
            this.Controls.Add(this.StaffIDTextBox);
            this.Controls.Add(this.advancedDataGridView1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "EditQualifiedJobForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Qualified Job";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.EditQualifiedJob_Load);
            this.Click += new System.EventHandler(this.EditQualifiedJob_Click);
            ((System.ComponentModel.ISupportInitialize)(this.advancedDataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ADGV.AdvancedDataGridView advancedDataGridView1;
        private System.Windows.Forms.TextBox StaffIDTextBox;
        private System.Windows.Forms.ComboBox JobPositionComboBox;
        private System.Windows.Forms.TextBox RefNoTextBox;
        private System.Windows.Forms.ComboBox AircraftEngineComboBox;
        private System.Windows.Forms.ComboBox DetailComboBox;
        private System.Windows.Forms.DateTimePicker IssueDate;
        private System.Windows.Forms.DateTimePicker ExpiryDate;
        private System.Windows.Forms.TextBox ReasonOfInvalidTextBox;
        private System.Windows.Forms.DateTimePicker DateOfChange;
        private System.Windows.Forms.Button UpdateButton;
        private System.Windows.Forms.Button ShowAllQualifiedJobButton;
        private System.Windows.Forms.Button DeleteButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox StatusComboBox;
        private System.Windows.Forms.Button AutoInsertQualificationButton;
        private System.Windows.Forms.TextBox TypeOfIssueTextBox;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Label label3;
    }
}