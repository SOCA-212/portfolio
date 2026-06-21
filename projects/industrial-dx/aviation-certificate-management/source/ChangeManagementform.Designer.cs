
namespace AMOEMSUN
{
    partial class ChangeManagementform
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChangeManagementform));
            this.Closeddate = new System.Windows.Forms.DateTimePicker();
            this.ReportbytextBox = new System.Windows.Forms.TextBox();
            this.Duedate = new System.Windows.Forms.DateTimePicker();
            this.StatusBox = new System.Windows.Forms.ComboBox();
            this.DesctextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ADGVChange = new ADGV.AdvancedDataGridView();
            this.ShowAllDataButton = new System.Windows.Forms.Button();
            this.UpdateButton = new System.Windows.Forms.Button();
            this.InsertButton = new System.Windows.Forms.Button();
            this.Closeddatelabel = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();
            this.DescLabel = new System.Windows.Forms.Label();
            this.Duelabel = new System.Windows.Forms.Label();
            this.reportbylabel = new System.Windows.Forms.Label();
            this.changenumber = new System.Windows.Forms.Label();
            this.ChangenumberTextBox = new System.Windows.Forms.TextBox();
            this.AssessmenttextBox = new System.Windows.Forms.TextBox();
            this.Assessmentlabel = new System.Windows.Forms.Label();
            this.HIRARelatedtextBox = new System.Windows.Forms.TextBox();
            this.HIRARelatedlabel = new System.Windows.Forms.Label();
            this.ActiontakentextBox = new System.Windows.Forms.TextBox();
            this.Actiontakenlabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.ADGVChange)).BeginInit();
            this.SuspendLayout();
            // 
            // Closeddate
            // 
            this.Closeddate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.Closeddate.Location = new System.Drawing.Point(1159, 107);
            this.Closeddate.Name = "Closeddate";
            this.Closeddate.Size = new System.Drawing.Size(226, 26);
            this.Closeddate.TabIndex = 177;
            // 
            // ReportbytextBox
            // 
            this.ReportbytextBox.Location = new System.Drawing.Point(401, 32);
            this.ReportbytextBox.Name = "ReportbytextBox";
            this.ReportbytextBox.Size = new System.Drawing.Size(226, 26);
            this.ReportbytextBox.TabIndex = 176;
            // 
            // Duedate
            // 
            this.Duedate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.Duedate.Location = new System.Drawing.Point(403, 107);
            this.Duedate.Name = "Duedate";
            this.Duedate.Size = new System.Drawing.Size(226, 26);
            this.Duedate.TabIndex = 175;
            // 
            // StatusBox
            // 
            this.StatusBox.FormattingEnabled = true;
            this.StatusBox.Items.AddRange(new object[] {
            "Opening",
            "Closed"});
            this.StatusBox.Location = new System.Drawing.Point(781, 105);
            this.StatusBox.Name = "StatusBox";
            this.StatusBox.Size = new System.Drawing.Size(226, 28);
            this.StatusBox.TabIndex = 174;
            // 
            // DesctextBox
            // 
            this.DesctextBox.Location = new System.Drawing.Point(778, 34);
            this.DesctextBox.Name = "DesctextBox";
            this.DesctextBox.Size = new System.Drawing.Size(227, 26);
            this.DesctextBox.TabIndex = 173;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1155, 193);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 20);
            this.label1.TabIndex = 172;
            this.label1.Text = "Total Rows: ";
            // 
            // ADGVChange
            // 
            this.ADGVChange.AllowUserToAddRows = false;
            this.ADGVChange.AllowUserToDeleteRows = false;
            this.ADGVChange.AllowUserToResizeRows = false;
            this.ADGVChange.AutoGenerateContextFilters = true;
            this.ADGVChange.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.ADGVChange.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.ADGVChange.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Gold;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ADGVChange.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.ADGVChange.ColumnHeadersHeight = 4;
            this.ADGVChange.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.ADGVChange.DateWithTime = false;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.ADGVChange.DefaultCellStyle = dataGridViewCellStyle2;
            this.ADGVChange.EnableHeadersVisualStyles = false;
            this.ADGVChange.Location = new System.Drawing.Point(7, 238);
            this.ADGVChange.Name = "ADGVChange";
            this.ADGVChange.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.Desktop;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ADGVChange.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.ADGVChange.RowHeadersVisible = false;
            this.ADGVChange.RowHeadersWidth = 62;
            this.ADGVChange.RowTemplate.Height = 28;
            this.ADGVChange.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.ADGVChange.Size = new System.Drawing.Size(1859, 877);
            this.ADGVChange.TabIndex = 171;
            this.ADGVChange.TimeFilter = false;
            this.ADGVChange.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ADGVChange_CellContentClick);
            // 
            // ShowAllDataButton
            // 
            this.ShowAllDataButton.Location = new System.Drawing.Point(778, 165);
            this.ShowAllDataButton.Name = "ShowAllDataButton";
            this.ShowAllDataButton.Size = new System.Drawing.Size(225, 48);
            this.ShowAllDataButton.TabIndex = 170;
            this.ShowAllDataButton.Text = "Show All Data";
            this.ShowAllDataButton.UseVisualStyleBackColor = true;
            this.ShowAllDataButton.Click += new System.EventHandler(this.ShowAllDataButton_Click);
            // 
            // UpdateButton
            // 
            this.UpdateButton.Location = new System.Drawing.Point(401, 165);
            this.UpdateButton.Name = "UpdateButton";
            this.UpdateButton.Size = new System.Drawing.Size(225, 48);
            this.UpdateButton.TabIndex = 169;
            this.UpdateButton.Text = "Update";
            this.UpdateButton.UseVisualStyleBackColor = true;
            this.UpdateButton.Click += new System.EventHandler(this.UpdateButton_Click);
            // 
            // InsertButton
            // 
            this.InsertButton.Location = new System.Drawing.Point(25, 165);
            this.InsertButton.Name = "InsertButton";
            this.InsertButton.Size = new System.Drawing.Size(225, 48);
            this.InsertButton.TabIndex = 168;
            this.InsertButton.Text = "Insert";
            this.InsertButton.UseVisualStyleBackColor = true;
            this.InsertButton.Click += new System.EventHandler(this.InsertButton_Click);
            // 
            // Closeddatelabel
            // 
            this.Closeddatelabel.AutoSize = true;
            this.Closeddatelabel.Location = new System.Drawing.Point(1160, 82);
            this.Closeddatelabel.Name = "Closeddatelabel";
            this.Closeddatelabel.Size = new System.Drawing.Size(94, 20);
            this.Closeddatelabel.TabIndex = 167;
            this.Closeddatelabel.Text = "Closed date";
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Location = new System.Drawing.Point(781, 80);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(56, 20);
            this.statusLabel.TabIndex = 166;
            this.statusLabel.Text = "Status";
            // 
            // DescLabel
            // 
            this.DescLabel.AutoSize = true;
            this.DescLabel.Location = new System.Drawing.Point(777, 9);
            this.DescLabel.Name = "DescLabel";
            this.DescLabel.Size = new System.Drawing.Size(149, 20);
            this.DescLabel.TabIndex = 165;
            this.DescLabel.Text = "Change Description";
            // 
            // Duelabel
            // 
            this.Duelabel.AutoSize = true;
            this.Duelabel.Location = new System.Drawing.Point(403, 84);
            this.Duelabel.Name = "Duelabel";
            this.Duelabel.Size = new System.Drawing.Size(75, 20);
            this.Duelabel.TabIndex = 164;
            this.Duelabel.Text = "Due date";
            // 
            // reportbylabel
            // 
            this.reportbylabel.AutoSize = true;
            this.reportbylabel.Location = new System.Drawing.Point(399, 9);
            this.reportbylabel.Name = "reportbylabel";
            this.reportbylabel.Size = new System.Drawing.Size(78, 20);
            this.reportbylabel.TabIndex = 163;
            this.reportbylabel.Text = "Report by";
            // 
            // changenumber
            // 
            this.changenumber.AutoSize = true;
            this.changenumber.Location = new System.Drawing.Point(25, 9);
            this.changenumber.Name = "changenumber";
            this.changenumber.Size = new System.Drawing.Size(234, 20);
            this.changenumber.TabIndex = 162;
            this.changenumber.Text = "Change Assessment Report No";
            // 
            // ChangenumberTextBox
            // 
            this.ChangenumberTextBox.Location = new System.Drawing.Point(25, 32);
            this.ChangenumberTextBox.Name = "ChangenumberTextBox";
            this.ChangenumberTextBox.Size = new System.Drawing.Size(226, 26);
            this.ChangenumberTextBox.TabIndex = 161;
            // 
            // AssessmenttextBox
            // 
            this.AssessmenttextBox.Location = new System.Drawing.Point(1159, 34);
            this.AssessmenttextBox.Name = "AssessmenttextBox";
            this.AssessmenttextBox.Size = new System.Drawing.Size(227, 26);
            this.AssessmenttextBox.TabIndex = 179;
            // 
            // Assessmentlabel
            // 
            this.Assessmentlabel.AutoSize = true;
            this.Assessmentlabel.Location = new System.Drawing.Point(1158, 9);
            this.Assessmentlabel.Name = "Assessmentlabel";
            this.Assessmentlabel.Size = new System.Drawing.Size(97, 20);
            this.Assessmentlabel.TabIndex = 178;
            this.Assessmentlabel.Text = "Assessment";
            // 
            // HIRARelatedtextBox
            // 
            this.HIRARelatedtextBox.Location = new System.Drawing.Point(1527, 34);
            this.HIRARelatedtextBox.Name = "HIRARelatedtextBox";
            this.HIRARelatedtextBox.Size = new System.Drawing.Size(227, 26);
            this.HIRARelatedtextBox.TabIndex = 181;
            // 
            // HIRARelatedlabel
            // 
            this.HIRARelatedlabel.AutoSize = true;
            this.HIRARelatedlabel.Location = new System.Drawing.Point(1526, 9);
            this.HIRARelatedlabel.Name = "HIRARelatedlabel";
            this.HIRARelatedlabel.Size = new System.Drawing.Size(109, 20);
            this.HIRARelatedlabel.TabIndex = 180;
            this.HIRARelatedlabel.Text = "HIRA Related";
            // 
            // ActiontakentextBox
            // 
            this.ActiontakentextBox.Location = new System.Drawing.Point(27, 107);
            this.ActiontakentextBox.Name = "ActiontakentextBox";
            this.ActiontakentextBox.Size = new System.Drawing.Size(226, 26);
            this.ActiontakentextBox.TabIndex = 183;
            // 
            // Actiontakenlabel
            // 
            this.Actiontakenlabel.AutoSize = true;
            this.Actiontakenlabel.Location = new System.Drawing.Point(25, 84);
            this.Actiontakenlabel.Name = "Actiontakenlabel";
            this.Actiontakenlabel.Size = new System.Drawing.Size(98, 20);
            this.Actiontakenlabel.TabIndex = 182;
            this.Actiontakenlabel.Text = "Action taken";
            // 
            // ChangeManagementform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1878, 1144);
            this.Controls.Add(this.ActiontakentextBox);
            this.Controls.Add(this.Actiontakenlabel);
            this.Controls.Add(this.HIRARelatedtextBox);
            this.Controls.Add(this.HIRARelatedlabel);
            this.Controls.Add(this.AssessmenttextBox);
            this.Controls.Add(this.Assessmentlabel);
            this.Controls.Add(this.Closeddate);
            this.Controls.Add(this.ReportbytextBox);
            this.Controls.Add(this.Duedate);
            this.Controls.Add(this.StatusBox);
            this.Controls.Add(this.DesctextBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ADGVChange);
            this.Controls.Add(this.ShowAllDataButton);
            this.Controls.Add(this.UpdateButton);
            this.Controls.Add(this.InsertButton);
            this.Controls.Add(this.Closeddatelabel);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.DescLabel);
            this.Controls.Add(this.Duelabel);
            this.Controls.Add(this.reportbylabel);
            this.Controls.Add(this.changenumber);
            this.Controls.Add(this.ChangenumberTextBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ChangeManagementform";
            this.Text = "Management of Change";
            this.Load += new System.EventHandler(this.ChangeManagementform_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ADGVChange)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker Closeddate;
        private System.Windows.Forms.TextBox ReportbytextBox;
        private System.Windows.Forms.DateTimePicker Duedate;
        private System.Windows.Forms.ComboBox StatusBox;
        private System.Windows.Forms.TextBox DesctextBox;
        private System.Windows.Forms.Label label1;
        private ADGV.AdvancedDataGridView ADGVChange;
        private System.Windows.Forms.Button ShowAllDataButton;
        private System.Windows.Forms.Button UpdateButton;
        private System.Windows.Forms.Button InsertButton;
        private System.Windows.Forms.Label Closeddatelabel;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Label DescLabel;
        private System.Windows.Forms.Label Duelabel;
        private System.Windows.Forms.Label reportbylabel;
        private System.Windows.Forms.Label changenumber;
        private System.Windows.Forms.TextBox ChangenumberTextBox;
        private System.Windows.Forms.TextBox AssessmenttextBox;
        private System.Windows.Forms.Label Assessmentlabel;
        private System.Windows.Forms.TextBox HIRARelatedtextBox;
        private System.Windows.Forms.Label HIRARelatedlabel;
        private System.Windows.Forms.TextBox ActiontakentextBox;
        private System.Windows.Forms.Label Actiontakenlabel;
    }
}