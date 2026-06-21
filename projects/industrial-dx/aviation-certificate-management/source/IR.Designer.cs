
namespace AMOEMSUN
{
    partial class IRform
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(IRform));
            this.Closedate = new System.Windows.Forms.DateTimePicker();
            this.NCcauseBox = new System.Windows.Forms.ComboBox();
            this.StatusBox = new System.Windows.Forms.ComboBox();
            this.Classificationbox = new System.Windows.Forms.ComboBox();
            this.closedatelabel = new System.Windows.Forms.Label();
            this.SubjecttextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ADGVIR = new ADGV.AdvancedDataGridView();
            this.ShowAllDataButton = new System.Windows.Forms.Button();
            this.UpdateButton = new System.Windows.Forms.Button();
            this.InsertButton = new System.Windows.Forms.Button();
            this.Classification = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();
            this.NCcauselabel = new System.Windows.Forms.Label();
            this.SubjectLabel = new System.Windows.Forms.Label();
            this.Sourcelabel = new System.Windows.Forms.Label();
            this.SourcetextBox = new System.Windows.Forms.TextBox();
            this.DoRlabel = new System.Windows.Forms.Label();
            this.IRnumber = new System.Windows.Forms.Label();
            this.IRnumberTextBox = new System.Windows.Forms.TextBox();
            this.Reportdate = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.ADGVIR)).BeginInit();
            this.SuspendLayout();
            // 
            // Closedate
            // 
            this.Closedate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.Closedate.Location = new System.Drawing.Point(1111, 109);
            this.Closedate.Name = "Closedate";
            this.Closedate.Size = new System.Drawing.Size(226, 26);
            this.Closedate.TabIndex = 115;
            // 
            // NCcauseBox
            // 
            this.NCcauseBox.FormattingEnabled = true;
            this.NCcauseBox.Items.AddRange(new object[] {
            "A01",
            "A02",
            "A03",
            "A04",
            "A05",
            "A06",
            "A07",
            "A08",
            "A09",
            "B01",
            "B02",
            "B03",
            "B04",
            "B05",
            "B06",
            "B07",
            "B08",
            "B09",
            "B10",
            "B11",
            "B12",
            "B13",
            "B14",
            "C01",
            "C02",
            "C03",
            "C04",
            "C05",
            "C06",
            "C07",
            "C08",
            "C09",
            "C10",
            "C11",
            "C12",
            "D01",
            "D02",
            "D03",
            "D04",
            "E01",
            "E02",
            "E03",
            "E04",
            "E05",
            "E06",
            "E07",
            "E08",
            "F01",
            "F02",
            "F03",
            "F04",
            "F05",
            "F06",
            "F07",
            "F08",
            "F09",
            "F10",
            "F11",
            "F12",
            "F13",
            "F14",
            "G01",
            "G02",
            "G03",
            "G04",
            "G05",
            "G06",
            "G07",
            "G08",
            "G09",
            "G10",
            "G11",
            "G12",
            "G13",
            "G14",
            "G15",
            "G16",
            "G17",
            "H01",
            "H02",
            "H03",
            "H04",
            "H05",
            "H06",
            "H07",
            "H08",
            "H09",
            "H10",
            "I01",
            "I02",
            "I03",
            "I04",
            "I05",
            "I06",
            "J01",
            "J02",
            "J03",
            "J04",
            "J05",
            "J06",
            "J07",
            ""});
            this.NCcauseBox.Location = new System.Drawing.Point(25, 105);
            this.NCcauseBox.Name = "NCcauseBox";
            this.NCcauseBox.Size = new System.Drawing.Size(226, 28);
            this.NCcauseBox.TabIndex = 114;
            // 
            // StatusBox
            // 
            this.StatusBox.FormattingEnabled = true;
            this.StatusBox.Items.AddRange(new object[] {
            "Opening",
            "Closed"});
            this.StatusBox.Location = new System.Drawing.Point(741, 105);
            this.StatusBox.Name = "StatusBox";
            this.StatusBox.Size = new System.Drawing.Size(226, 28);
            this.StatusBox.TabIndex = 113;
            // 
            // Classificationbox
            // 
            this.Classificationbox.FormattingEnabled = true;
            this.Classificationbox.Items.AddRange(new object[] {
            "Ground Support Equipment/Tools/Safety Equipment",
            "AircraftDesign/Configuration/Parts/Component/Materials ",
            "Job/ Task",
            "Knowledge/ Skills ",
            "Individual Factors",
            "Environment/Facilities ",
            "Organizational Factors ",
            " Leadership/ Supervision ",
            "Communication"});
            this.Classificationbox.Location = new System.Drawing.Point(376, 107);
            this.Classificationbox.Name = "Classificationbox";
            this.Classificationbox.Size = new System.Drawing.Size(226, 28);
            this.Classificationbox.TabIndex = 110;
            // 
            // closedatelabel
            // 
            this.closedatelabel.AutoSize = true;
            this.closedatelabel.Location = new System.Drawing.Point(1110, 86);
            this.closedatelabel.Name = "closedatelabel";
            this.closedatelabel.Size = new System.Drawing.Size(88, 20);
            this.closedatelabel.TabIndex = 109;
            this.closedatelabel.Text = "Close Date";
            // 
            // SubjecttextBox
            // 
            this.SubjecttextBox.Location = new System.Drawing.Point(1108, 32);
            this.SubjecttextBox.Name = "SubjecttextBox";
            this.SubjecttextBox.Size = new System.Drawing.Size(227, 26);
            this.SubjecttextBox.TabIndex = 107;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1134, 193);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 20);
            this.label1.TabIndex = 106;
            this.label1.Text = "Total Rows: ";
            // 
            // ADGVIR
            // 
            this.ADGVIR.AllowUserToAddRows = false;
            this.ADGVIR.AllowUserToDeleteRows = false;
            this.ADGVIR.AllowUserToResizeRows = false;
            this.ADGVIR.AutoGenerateContextFilters = true;
            this.ADGVIR.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.ADGVIR.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.ADGVIR.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Gold;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ADGVIR.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.ADGVIR.ColumnHeadersHeight = 4;
            this.ADGVIR.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.ADGVIR.DateWithTime = false;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.ADGVIR.DefaultCellStyle = dataGridViewCellStyle2;
            this.ADGVIR.EnableHeadersVisualStyles = false;
            this.ADGVIR.Location = new System.Drawing.Point(12, 238);
            this.ADGVIR.Name = "ADGVIR";
            this.ADGVIR.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.Desktop;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ADGVIR.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.ADGVIR.RowHeadersVisible = false;
            this.ADGVIR.RowHeadersWidth = 62;
            this.ADGVIR.RowTemplate.Height = 28;
            this.ADGVIR.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.ADGVIR.Size = new System.Drawing.Size(1854, 882);
            this.ADGVIR.TabIndex = 105;
            this.ADGVIR.TimeFilter = false;
            this.ADGVIR.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ADGVIR_CellContentClick_1);
            // 
            // ShowAllDataButton
            // 
            this.ShowAllDataButton.Location = new System.Drawing.Point(741, 165);
            this.ShowAllDataButton.Name = "ShowAllDataButton";
            this.ShowAllDataButton.Size = new System.Drawing.Size(225, 48);
            this.ShowAllDataButton.TabIndex = 104;
            this.ShowAllDataButton.Text = "Show All Data";
            this.ShowAllDataButton.UseVisualStyleBackColor = true;
            this.ShowAllDataButton.Click += new System.EventHandler(this.ShowAllDataButton_Click_1);
            // 
            // UpdateButton
            // 
            this.UpdateButton.Location = new System.Drawing.Point(376, 165);
            this.UpdateButton.Name = "UpdateButton";
            this.UpdateButton.Size = new System.Drawing.Size(225, 48);
            this.UpdateButton.TabIndex = 103;
            this.UpdateButton.Text = "Update";
            this.UpdateButton.UseVisualStyleBackColor = true;
            this.UpdateButton.Click += new System.EventHandler(this.UpdateButton_Click);
            // 
            // InsertButton
            // 
            this.InsertButton.Location = new System.Drawing.Point(25, 165);
            this.InsertButton.Name = "InsertButton";
            this.InsertButton.Size = new System.Drawing.Size(225, 48);
            this.InsertButton.TabIndex = 102;
            this.InsertButton.Text = "Insert";
            this.InsertButton.UseVisualStyleBackColor = true;
            this.InsertButton.Click += new System.EventHandler(this.InsertButton_Click);
            // 
            // Classification
            // 
            this.Classification.AutoSize = true;
            this.Classification.Location = new System.Drawing.Point(377, 84);
            this.Classification.Name = "Classification";
            this.Classification.Size = new System.Drawing.Size(102, 20);
            this.Classification.TabIndex = 101;
            this.Classification.Text = "Classification";
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Location = new System.Drawing.Point(741, 80);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(56, 20);
            this.statusLabel.TabIndex = 100;
            this.statusLabel.Text = "Status";
            // 
            // NCcauselabel
            // 
            this.NCcauselabel.AutoSize = true;
            this.NCcauselabel.Location = new System.Drawing.Point(25, 84);
            this.NCcauselabel.Name = "NCcauselabel";
            this.NCcauselabel.Size = new System.Drawing.Size(81, 20);
            this.NCcauselabel.TabIndex = 97;
            this.NCcauselabel.Text = "NC Cause";
            // 
            // SubjectLabel
            // 
            this.SubjectLabel.AutoSize = true;
            this.SubjectLabel.Location = new System.Drawing.Point(1107, 7);
            this.SubjectLabel.Name = "SubjectLabel";
            this.SubjectLabel.Size = new System.Drawing.Size(63, 20);
            this.SubjectLabel.TabIndex = 95;
            this.SubjectLabel.Text = "Subject";
            // 
            // Sourcelabel
            // 
            this.Sourcelabel.AutoSize = true;
            this.Sourcelabel.Location = new System.Drawing.Point(741, 9);
            this.Sourcelabel.Name = "Sourcelabel";
            this.Sourcelabel.Size = new System.Drawing.Size(60, 20);
            this.Sourcelabel.TabIndex = 94;
            this.Sourcelabel.Text = "Source";
            // 
            // SourcetextBox
            // 
            this.SourcetextBox.Location = new System.Drawing.Point(741, 32);
            this.SourcetextBox.Name = "SourcetextBox";
            this.SourcetextBox.Size = new System.Drawing.Size(226, 26);
            this.SourcetextBox.TabIndex = 93;
            // 
            // DoRlabel
            // 
            this.DoRlabel.AutoSize = true;
            this.DoRlabel.Location = new System.Drawing.Point(377, 9);
            this.DoRlabel.Name = "DoRlabel";
            this.DoRlabel.Size = new System.Drawing.Size(115, 20);
            this.DoRlabel.TabIndex = 92;
            this.DoRlabel.Text = "Date of Report";
            // 
            // IRnumber
            // 
            this.IRnumber.AutoSize = true;
            this.IRnumber.Location = new System.Drawing.Point(25, 9);
            this.IRnumber.Name = "IRnumber";
            this.IRnumber.Size = new System.Drawing.Size(180, 20);
            this.IRnumber.TabIndex = 90;
            this.IRnumber.Text = "Investigation Report No.";
            // 
            // IRnumberTextBox
            // 
            this.IRnumberTextBox.Location = new System.Drawing.Point(25, 32);
            this.IRnumberTextBox.Name = "IRnumberTextBox";
            this.IRnumberTextBox.Size = new System.Drawing.Size(226, 26);
            this.IRnumberTextBox.TabIndex = 89;
            // 
            // Reportdate
            // 
            this.Reportdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.Reportdate.Location = new System.Drawing.Point(376, 32);
            this.Reportdate.Name = "Reportdate";
            this.Reportdate.Size = new System.Drawing.Size(226, 26);
            this.Reportdate.TabIndex = 116;
            // 
            // IRform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1878, 1144);
            this.Controls.Add(this.Reportdate);
            this.Controls.Add(this.Closedate);
            this.Controls.Add(this.NCcauseBox);
            this.Controls.Add(this.StatusBox);
            this.Controls.Add(this.Classificationbox);
            this.Controls.Add(this.closedatelabel);
            this.Controls.Add(this.SubjecttextBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ADGVIR);
            this.Controls.Add(this.ShowAllDataButton);
            this.Controls.Add(this.UpdateButton);
            this.Controls.Add(this.InsertButton);
            this.Controls.Add(this.Classification);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.NCcauselabel);
            this.Controls.Add(this.SubjectLabel);
            this.Controls.Add(this.Sourcelabel);
            this.Controls.Add(this.SourcetextBox);
            this.Controls.Add(this.DoRlabel);
            this.Controls.Add(this.IRnumber);
            this.Controls.Add(this.IRnumberTextBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "IRform";
            this.Text = "Investigation Report";
            this.Load += new System.EventHandler(this.IRform_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.ADGVIR)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker Closedate;
        private System.Windows.Forms.ComboBox NCcauseBox;
        private System.Windows.Forms.ComboBox StatusBox;
        private System.Windows.Forms.ComboBox Classificationbox;
        private System.Windows.Forms.Label closedatelabel;
        private System.Windows.Forms.TextBox SubjecttextBox;
        private System.Windows.Forms.Label label1;
        private ADGV.AdvancedDataGridView ADGVIR;
        private System.Windows.Forms.Button ShowAllDataButton;
        private System.Windows.Forms.Button UpdateButton;
        private System.Windows.Forms.Button InsertButton;
        private System.Windows.Forms.Label Classification;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Label NCcauselabel;
        private System.Windows.Forms.Label SubjectLabel;
        private System.Windows.Forms.Label Sourcelabel;
        private System.Windows.Forms.TextBox SourcetextBox;
        private System.Windows.Forms.Label DoRlabel;
        private System.Windows.Forms.Label IRnumber;
        private System.Windows.Forms.TextBox IRnumberTextBox;
        private System.Windows.Forms.DateTimePicker Reportdate;
    }
}