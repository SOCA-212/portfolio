namespace AMOEM
{
    partial class EditCourseForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditCourseForm));
            this.advancedDataGridView1 = new ADGV.AdvancedDataGridView();
            this.CourseIDTextBox = new System.Windows.Forms.TextBox();
            this.CourseNameTextBox = new System.Windows.Forms.TextBox();
            this.StartDate = new System.Windows.Forms.DateTimePicker();
            this.EndDate = new System.Windows.Forms.DateTimePicker();
            this.LocationTextBox = new System.Windows.Forms.TextBox();
            this.TotalTimeTextBox = new System.Windows.Forms.TextBox();
            this.RecordTextBox = new System.Windows.Forms.TextBox();
            this.InsertCourseButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.AMOApprovalTextBox = new System.Windows.Forms.TextBox();
            this.STCApprovalTextBox = new System.Windows.Forms.TextBox();
            this.DeleteCourseButton = new System.Windows.Forms.Button();
            this.ShowUncompletedCoursesButton = new System.Windows.Forms.Button();
            this.ShowAllCoursesButton = new System.Windows.Forms.Button();
            this.UpdateCourseButton = new System.Windows.Forms.Button();
            this.StartDateLabel = new System.Windows.Forms.Label();
            this.EndDateLabel = new System.Windows.Forms.Label();
            this.TotalTimeLabel = new System.Windows.Forms.Label();
            this.CourseIDLabel = new System.Windows.Forms.Label();
            this.CourseNameLabel = new System.Windows.Forms.Label();
            this.AMOApprovalLabel = new System.Windows.Forms.Label();
            this.STCApprovalLabel = new System.Windows.Forms.Label();
            this.CourseReportLabel = new System.Windows.Forms.Label();
            this.LocationLabel = new System.Windows.Forms.Label();
            this.EditTrainingButton = new System.Windows.Forms.Button();
            this.UpdateCourseIDButton = new System.Windows.Forms.Button();
            this.StatusLabel = new System.Windows.Forms.Label();
            this.StatusComboBox = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.NameOfRecurrentTrainingComboBox = new System.Windows.Forms.ComboBox();
            this.RecurrentTrainingComboBox = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.advancedDataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // advancedDataGridView1
            // 
            this.advancedDataGridView1.AllowUserToAddRows = false;
            this.advancedDataGridView1.AllowUserToDeleteRows = false;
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
            this.advancedDataGridView1.Location = new System.Drawing.Point(12, 271);
            this.advancedDataGridView1.Name = "advancedDataGridView1";
            this.advancedDataGridView1.ReadOnly = true;
            this.advancedDataGridView1.RowHeadersVisible = false;
            this.advancedDataGridView1.RowHeadersWidth = 62;
            this.advancedDataGridView1.RowTemplate.Height = 28;
            this.advancedDataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.advancedDataGridView1.Size = new System.Drawing.Size(1875, 743);
            this.advancedDataGridView1.TabIndex = 0;
            this.advancedDataGridView1.TimeFilter = false;
            this.advancedDataGridView1.SortStringChanged += new System.EventHandler(this.advancedDataGridView1_SortStringChanged);
            this.advancedDataGridView1.FilterStringChanged += new System.EventHandler(this.advancedDataGridView1_FilterStringChanged);
            this.advancedDataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.advancedDataGridView1_CellClick);
            // 
            // CourseIDTextBox
            // 
            this.CourseIDTextBox.Location = new System.Drawing.Point(33, 58);
            this.CourseIDTextBox.Name = "CourseIDTextBox";
            this.CourseIDTextBox.Size = new System.Drawing.Size(199, 26);
            this.CourseIDTextBox.TabIndex = 1;
            this.CourseIDTextBox.Tag = "";
            this.CourseIDTextBox.Click += new System.EventHandler(this.CourseIDTextBox_Click);
            this.CourseIDTextBox.TextChanged += new System.EventHandler(this.CourseIDTextBox_TextChanged);
            this.CourseIDTextBox.Enter += new System.EventHandler(this.CourseIDTextBox_Enter);
            this.CourseIDTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CourseIDTextBox_KeyDown);
            this.CourseIDTextBox.Leave += new System.EventHandler(this.CourseIDTextBox_Leave);
            // 
            // CourseNameTextBox
            // 
            this.CourseNameTextBox.Location = new System.Drawing.Point(298, 58);
            this.CourseNameTextBox.Name = "CourseNameTextBox";
            this.CourseNameTextBox.Size = new System.Drawing.Size(199, 26);
            this.CourseNameTextBox.TabIndex = 2;
            this.CourseNameTextBox.Click += new System.EventHandler(this.CourseNameTextBox_Click);
            this.CourseNameTextBox.TextChanged += new System.EventHandler(this.CourseNameTextBox_TextChanged);
            this.CourseNameTextBox.Enter += new System.EventHandler(this.CourseNameTextBox_Enter);
            this.CourseNameTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CourseNameTextBox_KeyDown);
            this.CourseNameTextBox.Leave += new System.EventHandler(this.CourseNameTextBox_Leave);
            // 
            // StartDate
            // 
            this.StartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.StartDate.Location = new System.Drawing.Point(33, 129);
            this.StartDate.Name = "StartDate";
            this.StartDate.Size = new System.Drawing.Size(199, 26);
            this.StartDate.TabIndex = 7;
            this.StartDate.Value = new System.DateTime(2020, 8, 5, 0, 0, 0, 0);
            this.StartDate.ValueChanged += new System.EventHandler(this.StartDate_ValueChanged);
            this.StartDate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.StartDate_KeyDown);
            // 
            // EndDate
            // 
            this.EndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.EndDate.Location = new System.Drawing.Point(298, 129);
            this.EndDate.Name = "EndDate";
            this.EndDate.Size = new System.Drawing.Size(199, 26);
            this.EndDate.TabIndex = 8;
            this.EndDate.ValueChanged += new System.EventHandler(this.EndDate_ValueChanged);
            this.EndDate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.EndDate_KeyDown);
            // 
            // LocationTextBox
            // 
            this.LocationTextBox.Location = new System.Drawing.Point(573, 129);
            this.LocationTextBox.Name = "LocationTextBox";
            this.LocationTextBox.Size = new System.Drawing.Size(199, 26);
            this.LocationTextBox.TabIndex = 9;
            this.LocationTextBox.Click += new System.EventHandler(this.LocationTextBox_Click);
            this.LocationTextBox.TextChanged += new System.EventHandler(this.LocationTextBox_TextChanged);
            this.LocationTextBox.Enter += new System.EventHandler(this.LocationTextBox_Enter);
            this.LocationTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.LocationTextBox_KeyDown);
            this.LocationTextBox.Leave += new System.EventHandler(this.LocationTextBox_Leave);
            // 
            // TotalTimeTextBox
            // 
            this.TotalTimeTextBox.Location = new System.Drawing.Point(850, 129);
            this.TotalTimeTextBox.Name = "TotalTimeTextBox";
            this.TotalTimeTextBox.Size = new System.Drawing.Size(199, 26);
            this.TotalTimeTextBox.TabIndex = 10;
            this.TotalTimeTextBox.Click += new System.EventHandler(this.TotalTimeTextBox_Click);
            this.TotalTimeTextBox.TextChanged += new System.EventHandler(this.TotalTimeTextBox_TextChanged);
            this.TotalTimeTextBox.Enter += new System.EventHandler(this.TotalTimeTextBox_Enter);
            this.TotalTimeTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TotalTimeTextBox_KeyPress);
            this.TotalTimeTextBox.Leave += new System.EventHandler(this.TotalTimeTextBox_Leave);
            // 
            // RecordTextBox
            // 
            this.RecordTextBox.Location = new System.Drawing.Point(1128, 57);
            this.RecordTextBox.Name = "RecordTextBox";
            this.RecordTextBox.Size = new System.Drawing.Size(199, 26);
            this.RecordTextBox.TabIndex = 5;
            this.RecordTextBox.TextChanged += new System.EventHandler(this.CourseReportTextBox_TextChanged);
            this.RecordTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CourseReportTextBox_KeyDown);
            // 
            // InsertCourseButton
            // 
            this.InsertCourseButton.Location = new System.Drawing.Point(33, 180);
            this.InsertCourseButton.Name = "InsertCourseButton";
            this.InsertCourseButton.Size = new System.Drawing.Size(201, 52);
            this.InsertCourseButton.TabIndex = 11;
            this.InsertCourseButton.Text = "Insert Course";
            this.InsertCourseButton.UseVisualStyleBackColor = true;
            this.InsertCourseButton.Click += new System.EventHandler(this.InsertCourseButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1748, 248);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 20);
            this.label1.TabIndex = 9;
            this.label1.Text = "Total Rows: ";
            // 
            // AMOApprovalTextBox
            // 
            this.AMOApprovalTextBox.Location = new System.Drawing.Point(573, 57);
            this.AMOApprovalTextBox.Name = "AMOApprovalTextBox";
            this.AMOApprovalTextBox.Size = new System.Drawing.Size(199, 26);
            this.AMOApprovalTextBox.TabIndex = 3;
            this.AMOApprovalTextBox.Click += new System.EventHandler(this.AMOApprovalTextBox_Click);
            this.AMOApprovalTextBox.TextChanged += new System.EventHandler(this.AMOApprovalTextBox_TextChanged);
            this.AMOApprovalTextBox.Enter += new System.EventHandler(this.AMOApprovalTextBox_Enter);
            this.AMOApprovalTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.AMOApprovalTextBox_KeyDown);
            this.AMOApprovalTextBox.Leave += new System.EventHandler(this.AMOApprovalTextBox_Leave);
            // 
            // STCApprovalTextBox
            // 
            this.STCApprovalTextBox.Location = new System.Drawing.Point(850, 58);
            this.STCApprovalTextBox.Name = "STCApprovalTextBox";
            this.STCApprovalTextBox.Size = new System.Drawing.Size(199, 26);
            this.STCApprovalTextBox.TabIndex = 4;
            this.STCApprovalTextBox.Click += new System.EventHandler(this.STCApprovalTextBox_Click);
            this.STCApprovalTextBox.TextChanged += new System.EventHandler(this.STCApprovalTextBox_TextChanged);
            this.STCApprovalTextBox.Enter += new System.EventHandler(this.STCApprovalTextBox_Enter);
            this.STCApprovalTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.STCApprovalTextBox_KeyDown);
            this.STCApprovalTextBox.Leave += new System.EventHandler(this.STCApprovalTextBox_Leave);
            // 
            // DeleteCourseButton
            // 
            this.DeleteCourseButton.Location = new System.Drawing.Point(850, 180);
            this.DeleteCourseButton.Name = "DeleteCourseButton";
            this.DeleteCourseButton.Size = new System.Drawing.Size(201, 52);
            this.DeleteCourseButton.TabIndex = 13;
            this.DeleteCourseButton.Text = "Delete Course";
            this.DeleteCourseButton.UseVisualStyleBackColor = true;
            this.DeleteCourseButton.Click += new System.EventHandler(this.DeleteCourseButton_Click);
            // 
            // ShowUncompletedCoursesButton
            // 
            this.ShowUncompletedCoursesButton.Location = new System.Drawing.Point(1407, 180);
            this.ShowUncompletedCoursesButton.Name = "ShowUncompletedCoursesButton";
            this.ShowUncompletedCoursesButton.Size = new System.Drawing.Size(201, 52);
            this.ShowUncompletedCoursesButton.TabIndex = 15;
            this.ShowUncompletedCoursesButton.Text = "Show Uncompleted Courses";
            this.ShowUncompletedCoursesButton.UseVisualStyleBackColor = true;
            this.ShowUncompletedCoursesButton.Click += new System.EventHandler(this.ShowUncompletedCoursesButton_Click);
            // 
            // ShowAllCoursesButton
            // 
            this.ShowAllCoursesButton.Location = new System.Drawing.Point(1128, 180);
            this.ShowAllCoursesButton.Name = "ShowAllCoursesButton";
            this.ShowAllCoursesButton.Size = new System.Drawing.Size(201, 52);
            this.ShowAllCoursesButton.TabIndex = 14;
            this.ShowAllCoursesButton.Text = "Show All Courses";
            this.ShowAllCoursesButton.UseVisualStyleBackColor = true;
            this.ShowAllCoursesButton.Click += new System.EventHandler(this.ShowAllCoursesButton_Click);
            // 
            // UpdateCourseButton
            // 
            this.UpdateCourseButton.Location = new System.Drawing.Point(298, 180);
            this.UpdateCourseButton.Name = "UpdateCourseButton";
            this.UpdateCourseButton.Size = new System.Drawing.Size(201, 52);
            this.UpdateCourseButton.TabIndex = 12;
            this.UpdateCourseButton.Text = "Update Course";
            this.UpdateCourseButton.UseVisualStyleBackColor = true;
            this.UpdateCourseButton.Click += new System.EventHandler(this.UpdateCourseButton_Click);
            // 
            // StartDateLabel
            // 
            this.StartDateLabel.AutoSize = true;
            this.StartDateLabel.Location = new System.Drawing.Point(30, 106);
            this.StartDateLabel.Name = "StartDateLabel";
            this.StartDateLabel.Size = new System.Drawing.Size(83, 20);
            this.StartDateLabel.TabIndex = 23;
            this.StartDateLabel.Text = "Start Date";
            // 
            // EndDateLabel
            // 
            this.EndDateLabel.AutoSize = true;
            this.EndDateLabel.Location = new System.Drawing.Point(294, 106);
            this.EndDateLabel.Name = "EndDateLabel";
            this.EndDateLabel.Size = new System.Drawing.Size(77, 20);
            this.EndDateLabel.TabIndex = 24;
            this.EndDateLabel.Text = "End Date";
            // 
            // TotalTimeLabel
            // 
            this.TotalTimeLabel.AutoSize = true;
            this.TotalTimeLabel.Location = new System.Drawing.Point(846, 106);
            this.TotalTimeLabel.Name = "TotalTimeLabel";
            this.TotalTimeLabel.Size = new System.Drawing.Size(70, 20);
            this.TotalTimeLabel.TabIndex = 25;
            this.TotalTimeLabel.Text = "Duration";
            this.TotalTimeLabel.Click += new System.EventHandler(this.TotalTimeLabel_Click);
            // 
            // CourseIDLabel
            // 
            this.CourseIDLabel.AutoSize = true;
            this.CourseIDLabel.Location = new System.Drawing.Point(30, 37);
            this.CourseIDLabel.Name = "CourseIDLabel";
            this.CourseIDLabel.Size = new System.Drawing.Size(81, 20);
            this.CourseIDLabel.TabIndex = 26;
            this.CourseIDLabel.Text = "Course ID";
            // 
            // CourseNameLabel
            // 
            this.CourseNameLabel.AutoSize = true;
            this.CourseNameLabel.Location = new System.Drawing.Point(294, 37);
            this.CourseNameLabel.Name = "CourseNameLabel";
            this.CourseNameLabel.Size = new System.Drawing.Size(106, 20);
            this.CourseNameLabel.TabIndex = 27;
            this.CourseNameLabel.Text = "Course Name";
            // 
            // AMOApprovalLabel
            // 
            this.AMOApprovalLabel.AutoSize = true;
            this.AMOApprovalLabel.Location = new System.Drawing.Point(570, 34);
            this.AMOApprovalLabel.Name = "AMOApprovalLabel";
            this.AMOApprovalLabel.Size = new System.Drawing.Size(111, 20);
            this.AMOApprovalLabel.TabIndex = 28;
            this.AMOApprovalLabel.Text = "AMO Approval";
            // 
            // STCApprovalLabel
            // 
            this.STCApprovalLabel.AutoSize = true;
            this.STCApprovalLabel.Location = new System.Drawing.Point(846, 37);
            this.STCApprovalLabel.Name = "STCApprovalLabel";
            this.STCApprovalLabel.Size = new System.Drawing.Size(106, 20);
            this.STCApprovalLabel.TabIndex = 29;
            this.STCApprovalLabel.Text = "STC Approval";
            // 
            // CourseReportLabel
            // 
            this.CourseReportLabel.AutoSize = true;
            this.CourseReportLabel.Location = new System.Drawing.Point(1124, 34);
            this.CourseReportLabel.Name = "CourseReportLabel";
            this.CourseReportLabel.Size = new System.Drawing.Size(61, 20);
            this.CourseReportLabel.TabIndex = 30;
            this.CourseReportLabel.Text = "Record";
            // 
            // LocationLabel
            // 
            this.LocationLabel.AutoSize = true;
            this.LocationLabel.Location = new System.Drawing.Point(570, 106);
            this.LocationLabel.Name = "LocationLabel";
            this.LocationLabel.Size = new System.Drawing.Size(70, 20);
            this.LocationLabel.TabIndex = 31;
            this.LocationLabel.Text = "Location";
            this.LocationLabel.Click += new System.EventHandler(this.LocationLabel_Click);
            // 
            // EditTrainingButton
            // 
            this.EditTrainingButton.Location = new System.Drawing.Point(1668, 180);
            this.EditTrainingButton.Name = "EditTrainingButton";
            this.EditTrainingButton.Size = new System.Drawing.Size(201, 52);
            this.EditTrainingButton.TabIndex = 16;
            this.EditTrainingButton.Text = "Edit Training";
            this.EditTrainingButton.UseVisualStyleBackColor = true;
            this.EditTrainingButton.Click += new System.EventHandler(this.EditTrainingButton_Click);
            // 
            // UpdateCourseIDButton
            // 
            this.UpdateCourseIDButton.Location = new System.Drawing.Point(573, 180);
            this.UpdateCourseIDButton.Name = "UpdateCourseIDButton";
            this.UpdateCourseIDButton.Size = new System.Drawing.Size(201, 52);
            this.UpdateCourseIDButton.TabIndex = 17;
            this.UpdateCourseIDButton.Text = "Update Course ID";
            this.UpdateCourseIDButton.UseVisualStyleBackColor = true;
            this.UpdateCourseIDButton.Click += new System.EventHandler(this.UpdateCourseIDButton_Click);
            // 
            // StatusLabel
            // 
            this.StatusLabel.AutoSize = true;
            this.StatusLabel.Location = new System.Drawing.Point(1402, 32);
            this.StatusLabel.Name = "StatusLabel";
            this.StatusLabel.Size = new System.Drawing.Size(56, 20);
            this.StatusLabel.TabIndex = 34;
            this.StatusLabel.Text = "Status";
            // 
            // StatusComboBox
            // 
            this.StatusComboBox.FormattingEnabled = true;
            this.StatusComboBox.Items.AddRange(new object[] {
            "Pending",
            "AMO Approved",
            "STC Approved",
            "Started",
            "Finished",
            "Completed"});
            this.StatusComboBox.Location = new System.Drawing.Point(1407, 55);
            this.StatusComboBox.Name = "StatusComboBox";
            this.StatusComboBox.Size = new System.Drawing.Size(199, 28);
            this.StatusComboBox.TabIndex = 6;
            this.StatusComboBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.StatusComboBox_KeyDown);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(1124, 103);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 20);
            this.label2.TabIndex = 36;
            this.label2.Text = "Recurrent";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(1402, 106);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(207, 20);
            this.label3.TabIndex = 40;
            this.label3.Text = "Name Of Recurrent Training";
            // 
            // NameOfRecurrentTrainingComboBox
            // 
            this.NameOfRecurrentTrainingComboBox.FormattingEnabled = true;
            this.NameOfRecurrentTrainingComboBox.Items.AddRange(new object[] {
            "A320F Type training",
            "B787 Type training",
            "AMO procedures training",
            "SPA maintenance procedures training",
            "Aviation Security (Group1)",
            "Aviation Security (Group2)",
            "BSI on engine: CFM56",
            "BSI on engine: LEAP-1A",
            "BSI on engine: V2500",
            "BSI on engine: GENX",
            "AWO",
            "Dangerous Good for store staff",
            "Dangerous Good Awareness",
            "De-icing/Anti-icing",
            "EDTO",
            "Human Factor",
            "Part & Material incoming inspection",
            "Ramp Safety",
            "RII",
            "PBN",
            "RVSM",
            "Safety Management System",
            "Structure Repair (A320 Metallic)",
            "Structure Repair (A320 Composite)",
            "Structure Repair (B787 Metallic)",
            "Structure Repair (B787 Composite)",
            "PBCS",
            "Ground Handling",
            "Kiến thức chung Hàng không dân dụng",
            "Vận hành thiết bị cấp điện cho tàu bay",
            "Điều khiển xe bán tải kéo rơ moóc",
            "Điều khiển xe đầu kéo",
            "Điều khiển xe ô tô thông thường",
            "Aircraft cabin maintenance training"});
            this.NameOfRecurrentTrainingComboBox.Location = new System.Drawing.Point(1407, 129);
            this.NameOfRecurrentTrainingComboBox.Name = "NameOfRecurrentTrainingComboBox";
            this.NameOfRecurrentTrainingComboBox.Size = new System.Drawing.Size(460, 28);
            this.NameOfRecurrentTrainingComboBox.TabIndex = 39;
            this.NameOfRecurrentTrainingComboBox.SelectedIndexChanged += new System.EventHandler(this.NameOfRecurrentTrainingComboBox_SelectedIndexChanged);
            // 
            // RecurrentTrainingComboBox
            // 
            this.RecurrentTrainingComboBox.FormattingEnabled = true;
            this.RecurrentTrainingComboBox.Items.AddRange(new object[] {
            "Yes",
            "No"});
            this.RecurrentTrainingComboBox.Location = new System.Drawing.Point(1128, 128);
            this.RecurrentTrainingComboBox.Name = "RecurrentTrainingComboBox";
            this.RecurrentTrainingComboBox.Size = new System.Drawing.Size(199, 28);
            this.RecurrentTrainingComboBox.TabIndex = 40;
            // 
            // EditCourseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(1604, 937);
            this.Controls.Add(this.RecurrentTrainingComboBox);
            this.Controls.Add(this.NameOfRecurrentTrainingComboBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.StatusComboBox);
            this.Controls.Add(this.StatusLabel);
            this.Controls.Add(this.UpdateCourseIDButton);
            this.Controls.Add(this.EditTrainingButton);
            this.Controls.Add(this.LocationLabel);
            this.Controls.Add(this.CourseReportLabel);
            this.Controls.Add(this.STCApprovalLabel);
            this.Controls.Add(this.AMOApprovalLabel);
            this.Controls.Add(this.CourseNameLabel);
            this.Controls.Add(this.CourseIDLabel);
            this.Controls.Add(this.TotalTimeLabel);
            this.Controls.Add(this.EndDateLabel);
            this.Controls.Add(this.StartDateLabel);
            this.Controls.Add(this.UpdateCourseButton);
            this.Controls.Add(this.ShowAllCoursesButton);
            this.Controls.Add(this.ShowUncompletedCoursesButton);
            this.Controls.Add(this.DeleteCourseButton);
            this.Controls.Add(this.STCApprovalTextBox);
            this.Controls.Add(this.AMOApprovalTextBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.InsertCourseButton);
            this.Controls.Add(this.RecordTextBox);
            this.Controls.Add(this.TotalTimeTextBox);
            this.Controls.Add(this.LocationTextBox);
            this.Controls.Add(this.EndDate);
            this.Controls.Add(this.StartDate);
            this.Controls.Add(this.CourseNameTextBox);
            this.Controls.Add(this.CourseIDTextBox);
            this.Controls.Add(this.advancedDataGridView1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximumSize = new System.Drawing.Size(1918, 1073);
            this.MinimumSize = new System.Drawing.Size(1530, 888);
            this.Name = "EditCourseForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Course";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.UpdateTrainingForm_Load);
            this.Click += new System.EventHandler(this.EditCourseForm_Click);
            ((System.ComponentModel.ISupportInitialize)(this.advancedDataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ADGV.AdvancedDataGridView advancedDataGridView1;
        private System.Windows.Forms.TextBox CourseIDTextBox;
        private System.Windows.Forms.TextBox CourseNameTextBox;
        private System.Windows.Forms.DateTimePicker StartDate;
        private System.Windows.Forms.DateTimePicker EndDate;
        private System.Windows.Forms.TextBox LocationTextBox;
        private System.Windows.Forms.TextBox TotalTimeTextBox;
        private System.Windows.Forms.TextBox RecordTextBox;
        private System.Windows.Forms.Button InsertCourseButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox AMOApprovalTextBox;
        private System.Windows.Forms.TextBox STCApprovalTextBox;
        private System.Windows.Forms.Button DeleteCourseButton;
        private System.Windows.Forms.Button ShowUncompletedCoursesButton;
        private System.Windows.Forms.Button ShowAllCoursesButton;
        private System.Windows.Forms.Button UpdateCourseButton;
        private System.Windows.Forms.Label StartDateLabel;
        private System.Windows.Forms.Label EndDateLabel;
        private System.Windows.Forms.Label TotalTimeLabel;
        private System.Windows.Forms.Label CourseIDLabel;
        private System.Windows.Forms.Label CourseNameLabel;
        private System.Windows.Forms.Label AMOApprovalLabel;
        private System.Windows.Forms.Label STCApprovalLabel;
        private System.Windows.Forms.Label CourseReportLabel;
        private System.Windows.Forms.Label LocationLabel;
        private System.Windows.Forms.Button EditTrainingButton;
        private System.Windows.Forms.Button UpdateCourseIDButton;
        private System.Windows.Forms.Label StatusLabel;
        private System.Windows.Forms.ComboBox StatusComboBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox NameOfRecurrentTrainingComboBox;
        private System.Windows.Forms.ComboBox RecurrentTrainingComboBox;
    }
}