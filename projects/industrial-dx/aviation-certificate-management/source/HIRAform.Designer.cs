
namespace AMOEMSUN
{
    partial class HIRAform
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HIRAform));
            this.ActioncodetextBox = new System.Windows.Forms.TextBox();
            this.Actiontakenlabel = new System.Windows.Forms.Label();
            this.HIRARelatedlabel = new System.Windows.Forms.Label();
            this.HazardtextBox = new System.Windows.Forms.TextBox();
            this.hazalabel = new System.Windows.Forms.Label();
            this.Closeddate = new System.Windows.Forms.DateTimePicker();
            this.DepttextBox = new System.Windows.Forms.TextBox();
            this.Duedate = new System.Windows.Forms.DateTimePicker();
            this.StatusBox = new System.Windows.Forms.ComboBox();
            this.SafetyeventtextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ADGVHIRA = new ADGV.AdvancedDataGridView();
            this.ShowAllDataButton = new System.Windows.Forms.Button();
            this.UpdateButton = new System.Windows.Forms.Button();
            this.InsertButton = new System.Windows.Forms.Button();
            this.Closeddatelabel = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();
            this.DescLabel = new System.Windows.Forms.Label();
            this.Duelabel = new System.Windows.Forms.Label();
            this.deptlabel = new System.Windows.Forms.Label();
            this.HIRAnumber = new System.Windows.Forms.Label();
            this.HIRAnumberTextBox = new System.Windows.Forms.TextBox();
            this.Risktolerabilitylabel = new System.Windows.Forms.Label();
            this.RiskindexcomboBox = new System.Windows.Forms.ComboBox();
            this.tolerabilitycomboBox = new System.Windows.Forms.ComboBox();
            this.MitigationtextBox = new System.Windows.Forms.TextBox();
            this.Mitigationlabel = new System.Windows.Forms.Label();
            this.ResponsibletextBox = new System.Windows.Forms.TextBox();
            this.Responsiblelabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.ADGVHIRA)).BeginInit();
            this.SuspendLayout();
            // 
            // ActioncodetextBox
            // 
            this.ActioncodetextBox.Location = new System.Drawing.Point(30, 109);
            this.ActioncodetextBox.Name = "ActioncodetextBox";
            this.ActioncodetextBox.Size = new System.Drawing.Size(226, 26);
            this.ActioncodetextBox.TabIndex = 206;
            // 
            // Actiontakenlabel
            // 
            this.Actiontakenlabel.AutoSize = true;
            this.Actiontakenlabel.Location = new System.Drawing.Point(28, 86);
            this.Actiontakenlabel.Name = "Actiontakenlabel";
            this.Actiontakenlabel.Size = new System.Drawing.Size(93, 20);
            this.Actiontakenlabel.TabIndex = 205;
            this.Actiontakenlabel.Text = "Action code";
            // 
            // HIRARelatedlabel
            // 
            this.HIRARelatedlabel.AutoSize = true;
            this.HIRARelatedlabel.Location = new System.Drawing.Point(1320, 11);
            this.HIRARelatedlabel.Name = "HIRARelatedlabel";
            this.HIRARelatedlabel.Size = new System.Drawing.Size(85, 20);
            this.HIRARelatedlabel.TabIndex = 203;
            this.HIRARelatedlabel.Text = "Risk index ";
            // 
            // HazardtextBox
            // 
            this.HazardtextBox.Location = new System.Drawing.Point(983, 36);
            this.HazardtextBox.Name = "HazardtextBox";
            this.HazardtextBox.Size = new System.Drawing.Size(227, 26);
            this.HazardtextBox.TabIndex = 202;
            // 
            // hazalabel
            // 
            this.hazalabel.AutoSize = true;
            this.hazalabel.Location = new System.Drawing.Point(982, 11);
            this.hazalabel.Name = "hazalabel";
            this.hazalabel.Size = new System.Drawing.Size(128, 20);
            this.hazalabel.TabIndex = 201;
            this.hazalabel.Text = "Identified hazard";
            // 
            // Closeddate
            // 
            this.Closeddate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.Closeddate.Location = new System.Drawing.Point(1640, 109);
            this.Closeddate.Name = "Closeddate";
            this.Closeddate.Size = new System.Drawing.Size(226, 26);
            this.Closeddate.TabIndex = 200;
            // 
            // DepttextBox
            // 
            this.DepttextBox.Location = new System.Drawing.Point(338, 34);
            this.DepttextBox.Name = "DepttextBox";
            this.DepttextBox.Size = new System.Drawing.Size(226, 26);
            this.DepttextBox.TabIndex = 199;
            // 
            // Duedate
            // 
            this.Duedate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.Duedate.Location = new System.Drawing.Point(983, 107);
            this.Duedate.Name = "Duedate";
            this.Duedate.Size = new System.Drawing.Size(226, 26);
            this.Duedate.TabIndex = 198;
            // 
            // StatusBox
            // 
            this.StatusBox.FormattingEnabled = true;
            this.StatusBox.Items.AddRange(new object[] {
            "Opening",
            "Closed"});
            this.StatusBox.Location = new System.Drawing.Point(1324, 107);
            this.StatusBox.Name = "StatusBox";
            this.StatusBox.Size = new System.Drawing.Size(226, 28);
            this.StatusBox.TabIndex = 197;
            // 
            // SafetyeventtextBox
            // 
            this.SafetyeventtextBox.Location = new System.Drawing.Point(659, 36);
            this.SafetyeventtextBox.Name = "SafetyeventtextBox";
            this.SafetyeventtextBox.Size = new System.Drawing.Size(227, 26);
            this.SafetyeventtextBox.TabIndex = 196;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1158, 195);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 20);
            this.label1.TabIndex = 195;
            this.label1.Text = "Total Rows: ";
            // 
            // ADGVHIRA
            // 
            this.ADGVHIRA.AllowUserToAddRows = false;
            this.ADGVHIRA.AllowUserToDeleteRows = false;
            this.ADGVHIRA.AllowUserToResizeRows = false;
            this.ADGVHIRA.AutoGenerateContextFilters = true;
            this.ADGVHIRA.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.ADGVHIRA.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.ADGVHIRA.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Gold;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ADGVHIRA.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.ADGVHIRA.ColumnHeadersHeight = 4;
            this.ADGVHIRA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.ADGVHIRA.DateWithTime = false;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.ADGVHIRA.DefaultCellStyle = dataGridViewCellStyle2;
            this.ADGVHIRA.EnableHeadersVisualStyles = false;
            this.ADGVHIRA.Location = new System.Drawing.Point(10, 240);
            this.ADGVHIRA.Name = "ADGVHIRA";
            this.ADGVHIRA.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.Desktop;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ADGVHIRA.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.ADGVHIRA.RowHeadersVisible = false;
            this.ADGVHIRA.RowHeadersWidth = 62;
            this.ADGVHIRA.RowTemplate.Height = 28;
            this.ADGVHIRA.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.ADGVHIRA.Size = new System.Drawing.Size(1865, 880);
            this.ADGVHIRA.TabIndex = 194;
            this.ADGVHIRA.TimeFilter = false;
            this.ADGVHIRA.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ADGVHIRA_CellContentClick);
            // 
            // ShowAllDataButton
            // 
            this.ShowAllDataButton.Location = new System.Drawing.Point(659, 167);
            this.ShowAllDataButton.Name = "ShowAllDataButton";
            this.ShowAllDataButton.Size = new System.Drawing.Size(225, 48);
            this.ShowAllDataButton.TabIndex = 193;
            this.ShowAllDataButton.Text = "Show All Data";
            this.ShowAllDataButton.UseVisualStyleBackColor = true;
            this.ShowAllDataButton.Click += new System.EventHandler(this.ShowAllDataButton_Click);
            // 
            // UpdateButton
            // 
            this.UpdateButton.Location = new System.Drawing.Point(338, 167);
            this.UpdateButton.Name = "UpdateButton";
            this.UpdateButton.Size = new System.Drawing.Size(225, 48);
            this.UpdateButton.TabIndex = 192;
            this.UpdateButton.Text = "Update";
            this.UpdateButton.UseVisualStyleBackColor = true;
            this.UpdateButton.Click += new System.EventHandler(this.UpdateButton_Click);
            // 
            // InsertButton
            // 
            this.InsertButton.Location = new System.Drawing.Point(28, 167);
            this.InsertButton.Name = "InsertButton";
            this.InsertButton.Size = new System.Drawing.Size(225, 48);
            this.InsertButton.TabIndex = 191;
            this.InsertButton.Text = "Insert";
            this.InsertButton.UseVisualStyleBackColor = true;
            this.InsertButton.Click += new System.EventHandler(this.InsertButton_Click);
            // 
            // Closeddatelabel
            // 
            this.Closeddatelabel.AutoSize = true;
            this.Closeddatelabel.Location = new System.Drawing.Point(1641, 84);
            this.Closeddatelabel.Name = "Closeddatelabel";
            this.Closeddatelabel.Size = new System.Drawing.Size(94, 20);
            this.Closeddatelabel.TabIndex = 190;
            this.Closeddatelabel.Text = "Closed date";
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Location = new System.Drawing.Point(1324, 82);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(56, 20);
            this.statusLabel.TabIndex = 189;
            this.statusLabel.Text = "Status";
            // 
            // DescLabel
            // 
            this.DescLabel.AutoSize = true;
            this.DescLabel.Location = new System.Drawing.Point(658, 11);
            this.DescLabel.Name = "DescLabel";
            this.DescLabel.Size = new System.Drawing.Size(98, 20);
            this.DescLabel.TabIndex = 188;
            this.DescLabel.Text = "Safety event";
            // 
            // Duelabel
            // 
            this.Duelabel.AutoSize = true;
            this.Duelabel.Location = new System.Drawing.Point(983, 84);
            this.Duelabel.Name = "Duelabel";
            this.Duelabel.Size = new System.Drawing.Size(75, 20);
            this.Duelabel.TabIndex = 187;
            this.Duelabel.Text = "Due date";
            // 
            // deptlabel
            // 
            this.deptlabel.AutoSize = true;
            this.deptlabel.Location = new System.Drawing.Point(336, 11);
            this.deptlabel.Name = "deptlabel";
            this.deptlabel.Size = new System.Drawing.Size(147, 20);
            this.deptlabel.TabIndex = 186;
            this.deptlabel.Text = "Department related";
            // 
            // HIRAnumber
            // 
            this.HIRAnumber.AutoSize = true;
            this.HIRAnumber.Location = new System.Drawing.Point(28, 11);
            this.HIRAnumber.Name = "HIRAnumber";
            this.HIRAnumber.Size = new System.Drawing.Size(73, 20);
            this.HIRAnumber.TabIndex = 185;
            this.HIRAnumber.Text = "HIRA No";
            // 
            // HIRAnumberTextBox
            // 
            this.HIRAnumberTextBox.Location = new System.Drawing.Point(28, 34);
            this.HIRAnumberTextBox.Name = "HIRAnumberTextBox";
            this.HIRAnumberTextBox.Size = new System.Drawing.Size(226, 26);
            this.HIRAnumberTextBox.TabIndex = 184;
            // 
            // Risktolerabilitylabel
            // 
            this.Risktolerabilitylabel.AutoSize = true;
            this.Risktolerabilitylabel.Location = new System.Drawing.Point(1638, 11);
            this.Risktolerabilitylabel.Name = "Risktolerabilitylabel";
            this.Risktolerabilitylabel.Size = new System.Drawing.Size(114, 20);
            this.Risktolerabilitylabel.TabIndex = 207;
            this.Risktolerabilitylabel.Text = "Risk tolerability";
            // 
            // RiskindexcomboBox
            // 
            this.RiskindexcomboBox.FormattingEnabled = true;
            this.RiskindexcomboBox.Items.AddRange(new object[] {
            "1A",
            "1B",
            "1C",
            "1D",
            "1E",
            "2A",
            "2B",
            "2C",
            "2D",
            "2E",
            "3A",
            "3B",
            "3C",
            "3D",
            "3E",
            "4A",
            "4B",
            "4C",
            "4D",
            "4E",
            "5A",
            "5B",
            "5C",
            "5D",
            "5E"});
            this.RiskindexcomboBox.Location = new System.Drawing.Point(1324, 36);
            this.RiskindexcomboBox.Name = "RiskindexcomboBox";
            this.RiskindexcomboBox.Size = new System.Drawing.Size(226, 28);
            this.RiskindexcomboBox.TabIndex = 209;
            // 
            // tolerabilitycomboBox
            // 
            this.tolerabilitycomboBox.FormattingEnabled = true;
            this.tolerabilitycomboBox.Items.AddRange(new object[] {
            "1A",
            "1B",
            "1C",
            "1D",
            "1E",
            "2A",
            "2B",
            "2C",
            "2D",
            "2E",
            "3A",
            "3B",
            "3C",
            "3D",
            "3E",
            "4A",
            "4B",
            "4C",
            "4D",
            "4E",
            "5A",
            "5B",
            "5C",
            "5D",
            "5E"});
            this.tolerabilitycomboBox.Location = new System.Drawing.Point(1640, 34);
            this.tolerabilitycomboBox.Name = "tolerabilitycomboBox";
            this.tolerabilitycomboBox.Size = new System.Drawing.Size(226, 28);
            this.tolerabilitycomboBox.TabIndex = 210;
            // 
            // MitigationtextBox
            // 
            this.MitigationtextBox.Location = new System.Drawing.Point(336, 109);
            this.MitigationtextBox.Name = "MitigationtextBox";
            this.MitigationtextBox.Size = new System.Drawing.Size(226, 26);
            this.MitigationtextBox.TabIndex = 212;
            // 
            // Mitigationlabel
            // 
            this.Mitigationlabel.AutoSize = true;
            this.Mitigationlabel.Location = new System.Drawing.Point(334, 86);
            this.Mitigationlabel.Name = "Mitigationlabel";
            this.Mitigationlabel.Size = new System.Drawing.Size(77, 20);
            this.Mitigationlabel.TabIndex = 211;
            this.Mitigationlabel.Text = "Mitigation";
            // 
            // ResponsibletextBox
            // 
            this.ResponsibletextBox.Location = new System.Drawing.Point(660, 107);
            this.ResponsibletextBox.Name = "ResponsibletextBox";
            this.ResponsibletextBox.Size = new System.Drawing.Size(226, 26);
            this.ResponsibletextBox.TabIndex = 214;
            // 
            // Responsiblelabel
            // 
            this.Responsiblelabel.AutoSize = true;
            this.Responsiblelabel.Location = new System.Drawing.Point(658, 84);
            this.Responsiblelabel.Name = "Responsiblelabel";
            this.Responsiblelabel.Size = new System.Drawing.Size(97, 20);
            this.Responsiblelabel.TabIndex = 213;
            this.Responsiblelabel.Text = "Responsible";
            // 
            // HIRAform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1878, 1144);
            this.Controls.Add(this.ResponsibletextBox);
            this.Controls.Add(this.Responsiblelabel);
            this.Controls.Add(this.MitigationtextBox);
            this.Controls.Add(this.Mitigationlabel);
            this.Controls.Add(this.tolerabilitycomboBox);
            this.Controls.Add(this.RiskindexcomboBox);
            this.Controls.Add(this.Risktolerabilitylabel);
            this.Controls.Add(this.ActioncodetextBox);
            this.Controls.Add(this.Actiontakenlabel);
            this.Controls.Add(this.HIRARelatedlabel);
            this.Controls.Add(this.HazardtextBox);
            this.Controls.Add(this.hazalabel);
            this.Controls.Add(this.Closeddate);
            this.Controls.Add(this.DepttextBox);
            this.Controls.Add(this.Duedate);
            this.Controls.Add(this.StatusBox);
            this.Controls.Add(this.SafetyeventtextBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ADGVHIRA);
            this.Controls.Add(this.ShowAllDataButton);
            this.Controls.Add(this.UpdateButton);
            this.Controls.Add(this.InsertButton);
            this.Controls.Add(this.Closeddatelabel);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.DescLabel);
            this.Controls.Add(this.Duelabel);
            this.Controls.Add(this.deptlabel);
            this.Controls.Add(this.HIRAnumber);
            this.Controls.Add(this.HIRAnumberTextBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "HIRAform";
            this.Text = "Hazard Identification and Risk Assessment";
            this.Load += new System.EventHandler(this.HIRAform_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ADGVHIRA)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox ActioncodetextBox;
        private System.Windows.Forms.Label Actiontakenlabel;
        private System.Windows.Forms.Label HIRARelatedlabel;
        private System.Windows.Forms.TextBox HazardtextBox;
        private System.Windows.Forms.Label hazalabel;
        private System.Windows.Forms.DateTimePicker Closeddate;
        private System.Windows.Forms.TextBox DepttextBox;
        private System.Windows.Forms.DateTimePicker Duedate;
        private System.Windows.Forms.ComboBox StatusBox;
        private System.Windows.Forms.TextBox SafetyeventtextBox;
        private System.Windows.Forms.Label label1;
        private ADGV.AdvancedDataGridView ADGVHIRA;
        private System.Windows.Forms.Button ShowAllDataButton;
        private System.Windows.Forms.Button UpdateButton;
        private System.Windows.Forms.Button InsertButton;
        private System.Windows.Forms.Label Closeddatelabel;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Label DescLabel;
        private System.Windows.Forms.Label Duelabel;
        private System.Windows.Forms.Label deptlabel;
        private System.Windows.Forms.Label HIRAnumber;
        private System.Windows.Forms.TextBox HIRAnumberTextBox;
        private System.Windows.Forms.Label Risktolerabilitylabel;
        private System.Windows.Forms.ComboBox RiskindexcomboBox;
        private System.Windows.Forms.ComboBox tolerabilitycomboBox;
        private System.Windows.Forms.TextBox MitigationtextBox;
        private System.Windows.Forms.Label Mitigationlabel;
        private System.Windows.Forms.TextBox ResponsibletextBox;
        private System.Windows.Forms.Label Responsiblelabel;
    }
}