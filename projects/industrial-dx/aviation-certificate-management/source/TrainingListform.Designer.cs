
namespace AMOEMSUN
{
    partial class TrainingListForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.CoursecodetextBox = new System.Windows.Forms.TextBox();
            this.Approvaldate = new System.Windows.Forms.DateTimePicker();
            this.TypetextBox = new System.Windows.Forms.ComboBox();
            this.CourseCatBox = new System.Windows.Forms.ComboBox();
            this.closedatelabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.ADGVTraininglist = new ADGV.AdvancedDataGridView();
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
            this.CoursetitleTextBox = new System.Windows.Forms.TextBox();
            this.DurationtextBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Issuebutton = new System.Windows.Forms.Button();
            this.RevisiontextBox = new System.Windows.Forms.TextBox();
            this.IntervaltextBox = new System.Windows.Forms.TextBox();
            this.ApprovalbytextBox = new System.Windows.Forms.TextBox();
            this.StatuscomboBox = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.ADGVTraininglist)).BeginInit();
            this.SuspendLayout();
            // 
            // CoursecodetextBox
            // 
            this.CoursecodetextBox.Location = new System.Drawing.Point(402, 38);
            this.CoursecodetextBox.Name = "CoursecodetextBox";
            this.CoursecodetextBox.Size = new System.Drawing.Size(226, 26);
            this.CoursecodetextBox.TabIndex = 159;
            // 
            // Approvaldate
            // 
            this.Approvaldate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.Approvaldate.Location = new System.Drawing.Point(1134, 38);
            this.Approvaldate.Name = "Approvaldate";
            this.Approvaldate.Size = new System.Drawing.Size(226, 26);
            this.Approvaldate.TabIndex = 158;
            // 
            // TypetextBox
            // 
            this.TypetextBox.FormattingEnabled = true;
            this.TypetextBox.Items.AddRange(new object[] {
            "Initial",
            "Recurrent",
            "Remedial",
            "Improvement",
            "Practical",
            "Other"});
            this.TypetextBox.Location = new System.Drawing.Point(51, 111);
            this.TypetextBox.Name = "TypetextBox";
            this.TypetextBox.Size = new System.Drawing.Size(226, 28);
            this.TypetextBox.TabIndex = 156;
            // 
            // CourseCatBox
            // 
            this.CourseCatBox.FormattingEnabled = true;
            this.CourseCatBox.Items.AddRange(new object[] {
            "Regulation & Procedure",
            "Technical",
            "Task training",
            "Specific Training",
            "Other"});
            this.CourseCatBox.Location = new System.Drawing.Point(767, 111);
            this.CourseCatBox.Name = "CourseCatBox";
            this.CourseCatBox.Size = new System.Drawing.Size(226, 28);
            this.CourseCatBox.TabIndex = 155;
            // 
            // closedatelabel
            // 
            this.closedatelabel.AutoSize = true;
            this.closedatelabel.Location = new System.Drawing.Point(1136, 92);
            this.closedatelabel.Name = "closedatelabel";
            this.closedatelabel.Size = new System.Drawing.Size(91, 20);
            this.closedatelabel.TabIndex = 154;
            this.closedatelabel.Text = "Approval by";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1497, 199);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 20);
            this.label1.TabIndex = 152;
            this.label1.Text = "Total Rows: ";
            // 
            // ADGVTraininglist
            // 
            this.ADGVTraininglist.AllowUserToAddRows = false;
            this.ADGVTraininglist.AllowUserToDeleteRows = false;
            this.ADGVTraininglist.AllowUserToResizeRows = false;
            this.ADGVTraininglist.AutoGenerateContextFilters = true;
            this.ADGVTraininglist.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.ADGVTraininglist.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.ADGVTraininglist.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.Gold;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ADGVTraininglist.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.ADGVTraininglist.ColumnHeadersHeight = 4;
            this.ADGVTraininglist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.ADGVTraininglist.DateWithTime = false;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.ADGVTraininglist.DefaultCellStyle = dataGridViewCellStyle5;
            this.ADGVTraininglist.EnableHeadersVisualStyles = false;
            this.ADGVTraininglist.Location = new System.Drawing.Point(12, 244);
            this.ADGVTraininglist.Name = "ADGVTraininglist";
            this.ADGVTraininglist.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.Desktop;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ADGVTraininglist.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.ADGVTraininglist.RowHeadersVisible = false;
            this.ADGVTraininglist.RowHeadersWidth = 62;
            this.ADGVTraininglist.RowTemplate.Height = 28;
            this.ADGVTraininglist.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.ADGVTraininglist.Size = new System.Drawing.Size(1854, 887);
            this.ADGVTraininglist.TabIndex = 151;
            this.ADGVTraininglist.TimeFilter = false;
            this.ADGVTraininglist.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ADGVTraininglist_CellContentClick);
            // 
            // ShowAllDataButton
            // 
            this.ShowAllDataButton.Location = new System.Drawing.Point(767, 171);
            this.ShowAllDataButton.Name = "ShowAllDataButton";
            this.ShowAllDataButton.Size = new System.Drawing.Size(225, 48);
            this.ShowAllDataButton.TabIndex = 150;
            this.ShowAllDataButton.Text = "Show All Data";
            this.ShowAllDataButton.UseVisualStyleBackColor = true;
            this.ShowAllDataButton.Click += new System.EventHandler(this.ShowAllDataButton_Click);
            // 
            // UpdateButton
            // 
            this.UpdateButton.Location = new System.Drawing.Point(402, 171);
            this.UpdateButton.Name = "UpdateButton";
            this.UpdateButton.Size = new System.Drawing.Size(225, 48);
            this.UpdateButton.TabIndex = 149;
            this.UpdateButton.Text = "Update";
            this.UpdateButton.UseVisualStyleBackColor = true;
            this.UpdateButton.Click += new System.EventHandler(this.UpdateButton_Click);
            // 
            // InsertButton
            // 
            this.InsertButton.Location = new System.Drawing.Point(51, 171);
            this.InsertButton.Name = "InsertButton";
            this.InsertButton.Size = new System.Drawing.Size(225, 48);
            this.InsertButton.TabIndex = 148;
            this.InsertButton.Text = "Insert";
            this.InsertButton.UseVisualStyleBackColor = true;
            this.InsertButton.Click += new System.EventHandler(this.InsertButton_Click);
            // 
            // Deadline
            // 
            this.Deadline.AutoSize = true;
            this.Deadline.Location = new System.Drawing.Point(403, 90);
            this.Deadline.Name = "Deadline";
            this.Deadline.Size = new System.Drawing.Size(203, 20);
            this.Deadline.TabIndex = 147;
            this.Deadline.Text = "Recurrent Interval (Months)";
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Location = new System.Drawing.Point(767, 86);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(128, 20);
            this.statusLabel.TabIndex = 146;
            this.statusLabel.Text = "Course Category";
            // 
            // CATlabel
            // 
            this.CATlabel.AutoSize = true;
            this.CATlabel.Location = new System.Drawing.Point(51, 90);
            this.CATlabel.Name = "CATlabel";
            this.CATlabel.Size = new System.Drawing.Size(94, 20);
            this.CATlabel.TabIndex = 145;
            this.CATlabel.Text = "Course type";
            // 
            // reportbyLabel
            // 
            this.reportbyLabel.AutoSize = true;
            this.reportbyLabel.Location = new System.Drawing.Point(1133, 13);
            this.reportbyLabel.Name = "reportbyLabel";
            this.reportbyLabel.Size = new System.Drawing.Size(110, 20);
            this.reportbyLabel.TabIndex = 144;
            this.reportbyLabel.Text = "Approval Date";
            // 
            // reportdatelabel
            // 
            this.reportdatelabel.AutoSize = true;
            this.reportdatelabel.Location = new System.Drawing.Point(767, 15);
            this.reportdatelabel.Name = "reportdatelabel";
            this.reportdatelabel.Size = new System.Drawing.Size(69, 20);
            this.reportdatelabel.TabIndex = 143;
            this.reportdatelabel.Text = "Revision";
            // 
            // OcDcrlabel
            // 
            this.OcDcrlabel.AutoSize = true;
            this.OcDcrlabel.Location = new System.Drawing.Point(400, 15);
            this.OcDcrlabel.Name = "OcDcrlabel";
            this.OcDcrlabel.Size = new System.Drawing.Size(102, 20);
            this.OcDcrlabel.TabIndex = 142;
            this.OcDcrlabel.Text = "Course Code";
            // 
            // MORnumber
            // 
            this.MORnumber.AutoSize = true;
            this.MORnumber.Location = new System.Drawing.Point(51, 15);
            this.MORnumber.Name = "MORnumber";
            this.MORnumber.Size = new System.Drawing.Size(93, 20);
            this.MORnumber.TabIndex = 141;
            this.MORnumber.Text = "Course Title";
            // 
            // CoursetitleTextBox
            // 
            this.CoursetitleTextBox.Location = new System.Drawing.Point(51, 38);
            this.CoursetitleTextBox.Name = "CoursetitleTextBox";
            this.CoursetitleTextBox.Size = new System.Drawing.Size(226, 26);
            this.CoursetitleTextBox.TabIndex = 140;
            // 
            // DurationtextBox
            // 
            this.DurationtextBox.Location = new System.Drawing.Point(1504, 38);
            this.DurationtextBox.Name = "DurationtextBox";
            this.DurationtextBox.Size = new System.Drawing.Size(227, 26);
            this.DurationtextBox.TabIndex = 162;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(1503, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(187, 20);
            this.label2.TabIndex = 161;
            this.label2.Text = "Training Duration (Hours)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(1500, 92);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 20);
            this.label3.TabIndex = 163;
            this.label3.Text = "Status";
            // 
            // Issuebutton
            // 
            this.Issuebutton.Location = new System.Drawing.Point(1140, 171);
            this.Issuebutton.Name = "Issuebutton";
            this.Issuebutton.Size = new System.Drawing.Size(225, 48);
            this.Issuebutton.TabIndex = 165;
            this.Issuebutton.Text = "Issue Training List";
            this.Issuebutton.UseVisualStyleBackColor = true;
            this.Issuebutton.Click += new System.EventHandler(this.Issuebutton_Click);
            // 
            // RevisiontextBox
            // 
            this.RevisiontextBox.Location = new System.Drawing.Point(765, 38);
            this.RevisiontextBox.Name = "RevisiontextBox";
            this.RevisiontextBox.Size = new System.Drawing.Size(227, 26);
            this.RevisiontextBox.TabIndex = 166;
            // 
            // IntervaltextBox
            // 
            this.IntervaltextBox.Location = new System.Drawing.Point(402, 117);
            this.IntervaltextBox.Name = "IntervaltextBox";
            this.IntervaltextBox.Size = new System.Drawing.Size(226, 26);
            this.IntervaltextBox.TabIndex = 167;
            // 
            // ApprovalbytextBox
            // 
            this.ApprovalbytextBox.Location = new System.Drawing.Point(1137, 117);
            this.ApprovalbytextBox.Name = "ApprovalbytextBox";
            this.ApprovalbytextBox.Size = new System.Drawing.Size(227, 26);
            this.ApprovalbytextBox.TabIndex = 168;
            // 
            // StatuscomboBox
            // 
            this.StatuscomboBox.FormattingEnabled = true;
            this.StatuscomboBox.Items.AddRange(new object[] {
            "Valid",
            "Invalid"});
            this.StatuscomboBox.Location = new System.Drawing.Point(1504, 115);
            this.StatuscomboBox.Name = "StatuscomboBox";
            this.StatuscomboBox.Size = new System.Drawing.Size(226, 28);
            this.StatuscomboBox.TabIndex = 169;
            // 
            // TrainingListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1878, 1144);
            this.Controls.Add(this.StatuscomboBox);
            this.Controls.Add(this.ApprovalbytextBox);
            this.Controls.Add(this.IntervaltextBox);
            this.Controls.Add(this.RevisiontextBox);
            this.Controls.Add(this.Issuebutton);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.DurationtextBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.CoursecodetextBox);
            this.Controls.Add(this.Approvaldate);
            this.Controls.Add(this.TypetextBox);
            this.Controls.Add(this.CourseCatBox);
            this.Controls.Add(this.closedatelabel);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ADGVTraininglist);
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
            this.Controls.Add(this.CoursetitleTextBox);
            this.Name = "TrainingListForm";
            this.Text = "Training List";
            this.Load += new System.EventHandler(this.TrainingListForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ADGVTraininglist)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox CoursecodetextBox;
        private System.Windows.Forms.DateTimePicker Approvaldate;
        private System.Windows.Forms.ComboBox TypetextBox;
        private System.Windows.Forms.ComboBox CourseCatBox;
        private System.Windows.Forms.Label closedatelabel;
        private System.Windows.Forms.Label label1;
        private ADGV.AdvancedDataGridView ADGVTraininglist;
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
        private System.Windows.Forms.TextBox CoursetitleTextBox;
        private System.Windows.Forms.TextBox DurationtextBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button Issuebutton;
        private System.Windows.Forms.TextBox RevisiontextBox;
        private System.Windows.Forms.TextBox IntervaltextBox;
        private System.Windows.Forms.TextBox ApprovalbytextBox;
        private System.Windows.Forms.ComboBox StatuscomboBox;
    }
}