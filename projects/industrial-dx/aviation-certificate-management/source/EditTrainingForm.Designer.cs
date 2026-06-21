namespace AMOEM
{
    partial class EditTrainingForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditTrainingForm));
            this.advancedDataGridView1 = new ADGV.AdvancedDataGridView();
            this.StaffIDTextBox = new System.Windows.Forms.TextBox();
            this.StaffIDLabel = new System.Windows.Forms.Label();
            this.ResultLabel = new System.Windows.Forms.Label();
            this.CertificateLabel = new System.Windows.Forms.Label();
            this.CourseIDLabel = new System.Windows.Forms.Label();
            this.CertificateTextBox = new System.Windows.Forms.TextBox();
            this.CourseIDTextBox = new System.Windows.Forms.TextBox();
            this.InsertTrainingButton = new System.Windows.Forms.Button();
            this.UpdateTrainingButton = new System.Windows.Forms.Button();
            this.DeleteTrainingButton = new System.Windows.Forms.Button();
            this.ShowAllTraineesOfTheCourseButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.ShowConflictedTrainingScheduleButton = new System.Windows.Forms.Button();
            this.ResultTextBox = new System.Windows.Forms.ComboBox();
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
            this.advancedDataGridView1.Location = new System.Drawing.Point(12, 194);
            this.advancedDataGridView1.Name = "advancedDataGridView1";
            this.advancedDataGridView1.ReadOnly = true;
            this.advancedDataGridView1.RowHeadersVisible = false;
            this.advancedDataGridView1.RowHeadersWidth = 62;
            this.advancedDataGridView1.RowTemplate.Height = 28;
            this.advancedDataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.advancedDataGridView1.Size = new System.Drawing.Size(1154, 538);
            this.advancedDataGridView1.TabIndex = 0;
            this.advancedDataGridView1.TimeFilter = false;
            this.advancedDataGridView1.SortStringChanged += new System.EventHandler(this.advancedDataGridView1_SortStringChanged);
            this.advancedDataGridView1.FilterStringChanged += new System.EventHandler(this.advancedDataGridView1_FilterStringChanged);
            this.advancedDataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.advancedDataGridView1_CellClick);
            // 
            // StaffIDTextBox
            // 
            this.StaffIDTextBox.Location = new System.Drawing.Point(50, 123);
            this.StaffIDTextBox.Name = "StaffIDTextBox";
            this.StaffIDTextBox.Size = new System.Drawing.Size(142, 26);
            this.StaffIDTextBox.TabIndex = 1;
            this.StaffIDTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.StaffIDTextBox_KeyDown);
            // 
            // StaffIDLabel
            // 
            this.StaffIDLabel.AutoSize = true;
            this.StaffIDLabel.Location = new System.Drawing.Point(45, 100);
            this.StaffIDLabel.Name = "StaffIDLabel";
            this.StaffIDLabel.Size = new System.Drawing.Size(65, 20);
            this.StaffIDLabel.TabIndex = 2;
            this.StaffIDLabel.Text = "Staff ID";
            // 
            // ResultLabel
            // 
            this.ResultLabel.AutoSize = true;
            this.ResultLabel.Location = new System.Drawing.Point(224, 100);
            this.ResultLabel.Name = "ResultLabel";
            this.ResultLabel.Size = new System.Drawing.Size(55, 20);
            this.ResultLabel.TabIndex = 4;
            this.ResultLabel.Text = "Result";
            // 
            // CertificateLabel
            // 
            this.CertificateLabel.AutoSize = true;
            this.CertificateLabel.Location = new System.Drawing.Point(404, 100);
            this.CertificateLabel.Name = "CertificateLabel";
            this.CertificateLabel.Size = new System.Drawing.Size(81, 20);
            this.CertificateLabel.TabIndex = 5;
            this.CertificateLabel.Text = "Certificate";
            // 
            // CourseIDLabel
            // 
            this.CourseIDLabel.AutoSize = true;
            this.CourseIDLabel.Location = new System.Drawing.Point(45, 32);
            this.CourseIDLabel.Name = "CourseIDLabel";
            this.CourseIDLabel.Size = new System.Drawing.Size(81, 20);
            this.CourseIDLabel.TabIndex = 6;
            this.CourseIDLabel.Text = "Course ID";
            // 
            // CertificateTextBox
            // 
            this.CertificateTextBox.Location = new System.Drawing.Point(406, 123);
            this.CertificateTextBox.Name = "CertificateTextBox";
            this.CertificateTextBox.Size = new System.Drawing.Size(142, 26);
            this.CertificateTextBox.TabIndex = 7;
            this.CertificateTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CertificateTextBox_KeyDown);
            // 
            // CourseIDTextBox
            // 
            this.CourseIDTextBox.Location = new System.Drawing.Point(50, 55);
            this.CourseIDTextBox.Name = "CourseIDTextBox";
            this.CourseIDTextBox.Size = new System.Drawing.Size(500, 26);
            this.CourseIDTextBox.TabIndex = 8;
            this.CourseIDTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CourseIDTextBox_KeyDown);
            // 
            // InsertTrainingButton
            // 
            this.InsertTrainingButton.Location = new System.Drawing.Point(645, 114);
            this.InsertTrainingButton.Name = "InsertTrainingButton";
            this.InsertTrainingButton.Size = new System.Drawing.Size(142, 45);
            this.InsertTrainingButton.TabIndex = 9;
            this.InsertTrainingButton.Text = "Insert Training";
            this.InsertTrainingButton.UseVisualStyleBackColor = true;
            this.InsertTrainingButton.Click += new System.EventHandler(this.InsertTrainingButton_Click);
            // 
            // UpdateTrainingButton
            // 
            this.UpdateTrainingButton.Location = new System.Drawing.Point(810, 114);
            this.UpdateTrainingButton.Name = "UpdateTrainingButton";
            this.UpdateTrainingButton.Size = new System.Drawing.Size(142, 45);
            this.UpdateTrainingButton.TabIndex = 10;
            this.UpdateTrainingButton.Text = "Update Training";
            this.UpdateTrainingButton.UseVisualStyleBackColor = true;
            this.UpdateTrainingButton.Click += new System.EventHandler(this.UpdateTrainingButton_Click);
            // 
            // DeleteTrainingButton
            // 
            this.DeleteTrainingButton.Location = new System.Drawing.Point(975, 114);
            this.DeleteTrainingButton.Name = "DeleteTrainingButton";
            this.DeleteTrainingButton.Size = new System.Drawing.Size(177, 45);
            this.DeleteTrainingButton.TabIndex = 11;
            this.DeleteTrainingButton.Text = "Delete Training";
            this.DeleteTrainingButton.UseVisualStyleBackColor = true;
            this.DeleteTrainingButton.Click += new System.EventHandler(this.DeleteTrainingButton_Click);
            // 
            // ShowAllTraineesOfTheCourseButton
            // 
            this.ShowAllTraineesOfTheCourseButton.Location = new System.Drawing.Point(645, 48);
            this.ShowAllTraineesOfTheCourseButton.Name = "ShowAllTraineesOfTheCourseButton";
            this.ShowAllTraineesOfTheCourseButton.Size = new System.Drawing.Size(308, 45);
            this.ShowAllTraineesOfTheCourseButton.TabIndex = 12;
            this.ShowAllTraineesOfTheCourseButton.Text = "Show All Trainees Of The Course";
            this.ShowAllTraineesOfTheCourseButton.UseVisualStyleBackColor = true;
            this.ShowAllTraineesOfTheCourseButton.Click += new System.EventHandler(this.ShowAllTraineesOfTheCourseButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1042, 171);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 20);
            this.label1.TabIndex = 13;
            this.label1.Text = "Total Rows: ";
            // 
            // ShowConflictedTrainingScheduleButton
            // 
            this.ShowConflictedTrainingScheduleButton.Location = new System.Drawing.Point(975, 48);
            this.ShowConflictedTrainingScheduleButton.Name = "ShowConflictedTrainingScheduleButton";
            this.ShowConflictedTrainingScheduleButton.Size = new System.Drawing.Size(177, 45);
            this.ShowConflictedTrainingScheduleButton.TabIndex = 14;
            this.ShowConflictedTrainingScheduleButton.Text = "Show Conflicted Training Schedule";
            this.ShowConflictedTrainingScheduleButton.UseVisualStyleBackColor = true;
            this.ShowConflictedTrainingScheduleButton.Click += new System.EventHandler(this.ShowConflictedTrainingScheduleButton_Click);
            // 
            // ResultTextBox
            // 
            this.ResultTextBox.FormattingEnabled = true;
            this.ResultTextBox.Items.AddRange(new object[] {
            "Completed",
            "Incompleted"});
            this.ResultTextBox.Location = new System.Drawing.Point(228, 123);
            this.ResultTextBox.Name = "ResultTextBox";
            this.ResultTextBox.Size = new System.Drawing.Size(149, 28);
            this.ResultTextBox.TabIndex = 41;
            // 
            // EditTrainingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1174, 735);
            this.Controls.Add(this.ResultTextBox);
            this.Controls.Add(this.ShowConflictedTrainingScheduleButton);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ShowAllTraineesOfTheCourseButton);
            this.Controls.Add(this.DeleteTrainingButton);
            this.Controls.Add(this.UpdateTrainingButton);
            this.Controls.Add(this.InsertTrainingButton);
            this.Controls.Add(this.CourseIDTextBox);
            this.Controls.Add(this.CertificateTextBox);
            this.Controls.Add(this.CourseIDLabel);
            this.Controls.Add(this.CertificateLabel);
            this.Controls.Add(this.ResultLabel);
            this.Controls.Add(this.StaffIDLabel);
            this.Controls.Add(this.StaffIDTextBox);
            this.Controls.Add(this.advancedDataGridView1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(1196, 791);
            this.MinimumSize = new System.Drawing.Size(1196, 718);
            this.Name = "EditTrainingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Training";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.EditTrainingForm_Load);
            this.Click += new System.EventHandler(this.EditTrainingForm_Click);
            ((System.ComponentModel.ISupportInitialize)(this.advancedDataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ADGV.AdvancedDataGridView advancedDataGridView1;
        private System.Windows.Forms.TextBox StaffIDTextBox;
        private System.Windows.Forms.Label StaffIDLabel;
        private System.Windows.Forms.Label ResultLabel;
        private System.Windows.Forms.Label CertificateLabel;
        private System.Windows.Forms.Label CourseIDLabel;
        private System.Windows.Forms.TextBox CertificateTextBox;
        private System.Windows.Forms.TextBox CourseIDTextBox;
        private System.Windows.Forms.Button InsertTrainingButton;
        private System.Windows.Forms.Button UpdateTrainingButton;
        private System.Windows.Forms.Button DeleteTrainingButton;
        private System.Windows.Forms.Button ShowAllTraineesOfTheCourseButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button ShowConflictedTrainingScheduleButton;
        private System.Windows.Forms.ComboBox ResultTextBox;
    }
}