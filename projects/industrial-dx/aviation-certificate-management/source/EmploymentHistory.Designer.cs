
namespace AMOEMSUN
{
    partial class EmploymentHistory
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
            this.JobtextBox = new System.Windows.Forms.TextBox();
            this.CompanytextBox = new System.Windows.Forms.TextBox();
            this.Fromdate = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.ADGVHistory = new ADGV.AdvancedDataGridView();
            this.ShowAllDataButton = new System.Windows.Forms.Button();
            this.UpdateButton = new System.Windows.Forms.Button();
            this.InsertButton = new System.Windows.Forms.Button();
            this.reportbyLabel = new System.Windows.Forms.Label();
            this.reportdatelabel = new System.Windows.Forms.Label();
            this.OcDcrlabel = new System.Windows.Forms.Label();
            this.MORnumber = new System.Windows.Forms.Label();
            this.StaffIDTextBox = new System.Windows.Forms.TextBox();
            this.Todate = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.ADGVHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // JobtextBox
            // 
            this.JobtextBox.Location = new System.Drawing.Point(765, 38);
            this.JobtextBox.Name = "JobtextBox";
            this.JobtextBox.Size = new System.Drawing.Size(227, 26);
            this.JobtextBox.TabIndex = 192;
            // 
            // CompanytextBox
            // 
            this.CompanytextBox.Location = new System.Drawing.Point(402, 38);
            this.CompanytextBox.Name = "CompanytextBox";
            this.CompanytextBox.Size = new System.Drawing.Size(226, 26);
            this.CompanytextBox.TabIndex = 187;
            // 
            // Fromdate
            // 
            this.Fromdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.Fromdate.Location = new System.Drawing.Point(51, 100);
            this.Fromdate.Name = "Fromdate";
            this.Fromdate.Size = new System.Drawing.Size(226, 26);
            this.Fromdate.TabIndex = 186;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1043, 178);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 20);
            this.label1.TabIndex = 182;
            this.label1.Text = "Total Rows: ";
            // 
            // ADGVHistory
            // 
            this.ADGVHistory.AllowUserToAddRows = false;
            this.ADGVHistory.AllowUserToDeleteRows = false;
            this.ADGVHistory.AllowUserToResizeRows = false;
            this.ADGVHistory.AutoGenerateContextFilters = true;
            this.ADGVHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.ADGVHistory.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.ADGVHistory.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Gold;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ADGVHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.ADGVHistory.ColumnHeadersHeight = 4;
            this.ADGVHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.ADGVHistory.DateWithTime = false;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.ADGVHistory.DefaultCellStyle = dataGridViewCellStyle2;
            this.ADGVHistory.EnableHeadersVisualStyles = false;
            this.ADGVHistory.Location = new System.Drawing.Point(12, 224);
            this.ADGVHistory.Name = "ADGVHistory";
            this.ADGVHistory.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.Desktop;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ADGVHistory.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.ADGVHistory.RowHeadersVisible = false;
            this.ADGVHistory.RowHeadersWidth = 62;
            this.ADGVHistory.RowTemplate.Height = 28;
            this.ADGVHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.ADGVHistory.Size = new System.Drawing.Size(1191, 442);
            this.ADGVHistory.TabIndex = 181;
            this.ADGVHistory.TimeFilter = false;
            this.ADGVHistory.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ADGVHistory_CellContentClick);
            // 
            // ShowAllDataButton
            // 
            this.ShowAllDataButton.Location = new System.Drawing.Point(767, 150);
            this.ShowAllDataButton.Name = "ShowAllDataButton";
            this.ShowAllDataButton.Size = new System.Drawing.Size(225, 48);
            this.ShowAllDataButton.TabIndex = 180;
            this.ShowAllDataButton.Text = "Show All Data";
            this.ShowAllDataButton.UseVisualStyleBackColor = true;
            this.ShowAllDataButton.Click += new System.EventHandler(this.ShowAllDataButton_Click);
            // 
            // UpdateButton
            // 
            this.UpdateButton.Location = new System.Drawing.Point(402, 150);
            this.UpdateButton.Name = "UpdateButton";
            this.UpdateButton.Size = new System.Drawing.Size(225, 48);
            this.UpdateButton.TabIndex = 179;
            this.UpdateButton.Text = "Update";
            this.UpdateButton.UseVisualStyleBackColor = true;
            this.UpdateButton.Click += new System.EventHandler(this.UpdateButton_Click);
            // 
            // InsertButton
            // 
            this.InsertButton.Location = new System.Drawing.Point(51, 150);
            this.InsertButton.Name = "InsertButton";
            this.InsertButton.Size = new System.Drawing.Size(225, 48);
            this.InsertButton.TabIndex = 178;
            this.InsertButton.Text = "Insert";
            this.InsertButton.UseVisualStyleBackColor = true;
            this.InsertButton.Click += new System.EventHandler(this.InsertButton_Click);
            // 
            // reportbyLabel
            // 
            this.reportbyLabel.AutoSize = true;
            this.reportbyLabel.Location = new System.Drawing.Point(50, 75);
            this.reportbyLabel.Name = "reportbyLabel";
            this.reportbyLabel.Size = new System.Drawing.Size(46, 20);
            this.reportbyLabel.TabIndex = 174;
            this.reportbyLabel.Text = "From";
            // 
            // reportdatelabel
            // 
            this.reportdatelabel.AutoSize = true;
            this.reportdatelabel.Location = new System.Drawing.Point(767, 15);
            this.reportdatelabel.Name = "reportdatelabel";
            this.reportdatelabel.Size = new System.Drawing.Size(94, 20);
            this.reportdatelabel.TabIndex = 173;
            this.reportdatelabel.Text = "Job position";
            // 
            // OcDcrlabel
            // 
            this.OcDcrlabel.AutoSize = true;
            this.OcDcrlabel.Location = new System.Drawing.Point(400, 15);
            this.OcDcrlabel.Name = "OcDcrlabel";
            this.OcDcrlabel.Size = new System.Drawing.Size(76, 20);
            this.OcDcrlabel.TabIndex = 172;
            this.OcDcrlabel.Text = "Company";
            // 
            // MORnumber
            // 
            this.MORnumber.AutoSize = true;
            this.MORnumber.Location = new System.Drawing.Point(51, 15);
            this.MORnumber.Name = "MORnumber";
            this.MORnumber.Size = new System.Drawing.Size(65, 20);
            this.MORnumber.TabIndex = 171;
            this.MORnumber.Text = "Staff ID";
            // 
            // StaffIDTextBox
            // 
            this.StaffIDTextBox.Location = new System.Drawing.Point(51, 38);
            this.StaffIDTextBox.Name = "StaffIDTextBox";
            this.StaffIDTextBox.Size = new System.Drawing.Size(226, 26);
            this.StaffIDTextBox.TabIndex = 170;
            // 
            // Todate
            // 
            this.Todate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.Todate.Location = new System.Drawing.Point(401, 100);
            this.Todate.Name = "Todate";
            this.Todate.Size = new System.Drawing.Size(226, 26);
            this.Todate.TabIndex = 194;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(400, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(27, 20);
            this.label2.TabIndex = 193;
            this.label2.Text = "To";
            // 
            // EmploymentHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1218, 677);
            this.Controls.Add(this.Todate);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.JobtextBox);
            this.Controls.Add(this.CompanytextBox);
            this.Controls.Add(this.Fromdate);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ADGVHistory);
            this.Controls.Add(this.ShowAllDataButton);
            this.Controls.Add(this.UpdateButton);
            this.Controls.Add(this.InsertButton);
            this.Controls.Add(this.reportbyLabel);
            this.Controls.Add(this.reportdatelabel);
            this.Controls.Add(this.OcDcrlabel);
            this.Controls.Add(this.MORnumber);
            this.Controls.Add(this.StaffIDTextBox);
            this.Name = "EmploymentHistory";
            this.Text = "Employment History";
            this.Load += new System.EventHandler(this.EmploymentHistory_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ADGVHistory)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox JobtextBox;
        private System.Windows.Forms.TextBox CompanytextBox;
        private System.Windows.Forms.DateTimePicker Fromdate;
        private System.Windows.Forms.Label label1;
        private ADGV.AdvancedDataGridView ADGVHistory;
        private System.Windows.Forms.Button ShowAllDataButton;
        private System.Windows.Forms.Button UpdateButton;
        private System.Windows.Forms.Button InsertButton;
        private System.Windows.Forms.Label reportbyLabel;
        private System.Windows.Forms.Label reportdatelabel;
        private System.Windows.Forms.Label OcDcrlabel;
        private System.Windows.Forms.Label MORnumber;
        private System.Windows.Forms.TextBox StaffIDTextBox;
        private System.Windows.Forms.DateTimePicker Todate;
        private System.Windows.Forms.Label label2;
    }
}