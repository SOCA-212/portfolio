
namespace AMOEMSUN
{
    partial class Concessionform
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Concessionform));
            this.Expireddate = new System.Windows.Forms.DateTimePicker();
            this.DetailtextBox = new System.Windows.Forms.TextBox();
            this.Requestdate = new System.Windows.Forms.DateTimePicker();
            this.Closedate = new System.Windows.Forms.DateTimePicker();
            this.StatusBox = new System.Windows.Forms.ComboBox();
            this.closedatelabel = new System.Windows.Forms.Label();
            this.RequestbytextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ADGVCS = new ADGV.AdvancedDataGridView();
            this.ShowAllDataButton = new System.Windows.Forms.Button();
            this.UpdateButton = new System.Windows.Forms.Button();
            this.InsertButton = new System.Windows.Forms.Button();
            this.Expireddatelabel = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();
            this.requestbyLabel = new System.Windows.Forms.Label();
            this.Requestdatelable = new System.Windows.Forms.Label();
            this.Detaillabel = new System.Windows.Forms.Label();
            this.Csnumber = new System.Windows.Forms.Label();
            this.CSnumberTextBox = new System.Windows.Forms.TextBox();
            this.AprrovedbytextBox = new System.Windows.Forms.TextBox();
            this.Aprrovedbylabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.ADGVCS)).BeginInit();
            this.SuspendLayout();
            // 
            // Expireddate
            // 
            this.Expireddate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.Expireddate.Location = new System.Drawing.Point(402, 105);
            this.Expireddate.Name = "Expireddate";
            this.Expireddate.Size = new System.Drawing.Size(226, 26);
            this.Expireddate.TabIndex = 160;
            // 
            // DetailtextBox
            // 
            this.DetailtextBox.Location = new System.Drawing.Point(402, 28);
            this.DetailtextBox.Name = "DetailtextBox";
            this.DetailtextBox.Size = new System.Drawing.Size(226, 26);
            this.DetailtextBox.TabIndex = 159;
            // 
            // Requestdate
            // 
            this.Requestdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.Requestdate.Location = new System.Drawing.Point(55, 103);
            this.Requestdate.Name = "Requestdate";
            this.Requestdate.Size = new System.Drawing.Size(226, 26);
            this.Requestdate.TabIndex = 158;
            // 
            // Closedate
            // 
            this.Closedate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.Closedate.Location = new System.Drawing.Point(1137, 105);
            this.Closedate.Name = "Closedate";
            this.Closedate.Size = new System.Drawing.Size(226, 26);
            this.Closedate.TabIndex = 157;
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
            this.StatusBox.TabIndex = 155;
            // 
            // closedatelabel
            // 
            this.closedatelabel.AutoSize = true;
            this.closedatelabel.Location = new System.Drawing.Point(1133, 82);
            this.closedatelabel.Name = "closedatelabel";
            this.closedatelabel.Size = new System.Drawing.Size(97, 20);
            this.closedatelabel.TabIndex = 154;
            this.closedatelabel.Text = "Closed Date";
            // 
            // RequestbytextBox
            // 
            this.RequestbytextBox.Location = new System.Drawing.Point(765, 28);
            this.RequestbytextBox.Name = "RequestbytextBox";
            this.RequestbytextBox.Size = new System.Drawing.Size(227, 26);
            this.RequestbytextBox.TabIndex = 153;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1160, 189);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 20);
            this.label1.TabIndex = 152;
            this.label1.Text = "Total Rows: ";
            // 
            // ADGVCS
            // 
            this.ADGVCS.AllowUserToAddRows = false;
            this.ADGVCS.AllowUserToDeleteRows = false;
            this.ADGVCS.AllowUserToResizeRows = false;
            this.ADGVCS.AutoGenerateContextFilters = true;
            this.ADGVCS.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.ADGVCS.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.ADGVCS.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Gold;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ADGVCS.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.ADGVCS.ColumnHeadersHeight = 4;
            this.ADGVCS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.ADGVCS.DateWithTime = false;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.ADGVCS.DefaultCellStyle = dataGridViewCellStyle2;
            this.ADGVCS.EnableHeadersVisualStyles = false;
            this.ADGVCS.Location = new System.Drawing.Point(12, 234);
            this.ADGVCS.Name = "ADGVCS";
            this.ADGVCS.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.Desktop;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ADGVCS.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.ADGVCS.RowHeadersVisible = false;
            this.ADGVCS.RowHeadersWidth = 62;
            this.ADGVCS.RowTemplate.Height = 28;
            this.ADGVCS.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.ADGVCS.Size = new System.Drawing.Size(1854, 885);
            this.ADGVCS.TabIndex = 151;
            this.ADGVCS.TimeFilter = false;
            this.ADGVCS.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ADGVCS_CellContentClick);
            // 
            // ShowAllDataButton
            // 
            this.ShowAllDataButton.Location = new System.Drawing.Point(767, 161);
            this.ShowAllDataButton.Name = "ShowAllDataButton";
            this.ShowAllDataButton.Size = new System.Drawing.Size(225, 48);
            this.ShowAllDataButton.TabIndex = 150;
            this.ShowAllDataButton.Text = "Show All Data";
            this.ShowAllDataButton.UseVisualStyleBackColor = true;
            this.ShowAllDataButton.Click += new System.EventHandler(this.ShowAllDataButton_Click);
            // 
            // UpdateButton
            // 
            this.UpdateButton.Location = new System.Drawing.Point(402, 161);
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
            // Expireddatelabel
            // 
            this.Expireddatelabel.AutoSize = true;
            this.Expireddatelabel.Location = new System.Drawing.Point(403, 80);
            this.Expireddatelabel.Name = "Expireddatelabel";
            this.Expireddatelabel.Size = new System.Drawing.Size(98, 20);
            this.Expireddatelabel.TabIndex = 147;
            this.Expireddatelabel.Text = "Expired date";
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Location = new System.Drawing.Point(767, 76);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(56, 20);
            this.statusLabel.TabIndex = 146;
            this.statusLabel.Text = "Status";
            // 
            // requestbyLabel
            // 
            this.requestbyLabel.AutoSize = true;
            this.requestbyLabel.Location = new System.Drawing.Point(764, 3);
            this.requestbyLabel.Name = "requestbyLabel";
            this.requestbyLabel.Size = new System.Drawing.Size(108, 20);
            this.requestbyLabel.TabIndex = 144;
            this.requestbyLabel.Text = "Requested by";
            // 
            // Requestdatelable
            // 
            this.Requestdatelable.AutoSize = true;
            this.Requestdatelable.Location = new System.Drawing.Point(52, 80);
            this.Requestdatelable.Name = "Requestdatelable";
            this.Requestdatelable.Size = new System.Drawing.Size(115, 20);
            this.Requestdatelable.TabIndex = 143;
            this.Requestdatelable.Text = "Date of Report";
            // 
            // Detaillabel
            // 
            this.Detaillabel.AutoSize = true;
            this.Detaillabel.Location = new System.Drawing.Point(400, 5);
            this.Detaillabel.Name = "Detaillabel";
            this.Detaillabel.Size = new System.Drawing.Size(50, 20);
            this.Detaillabel.TabIndex = 142;
            this.Detaillabel.Text = "Detail";
            // 
            // Csnumber
            // 
            this.Csnumber.AutoSize = true;
            this.Csnumber.Location = new System.Drawing.Point(51, 5);
            this.Csnumber.Name = "Csnumber";
            this.Csnumber.Size = new System.Drawing.Size(154, 20);
            this.Csnumber.TabIndex = 141;
            this.Csnumber.Text = "Concession Ref. No.";
            // 
            // CSnumberTextBox
            // 
            this.CSnumberTextBox.Location = new System.Drawing.Point(51, 28);
            this.CSnumberTextBox.Name = "CSnumberTextBox";
            this.CSnumberTextBox.Size = new System.Drawing.Size(226, 26);
            this.CSnumberTextBox.TabIndex = 140;
            // 
            // AprrovedbytextBox
            // 
            this.AprrovedbytextBox.Location = new System.Drawing.Point(1134, 28);
            this.AprrovedbytextBox.Name = "AprrovedbytextBox";
            this.AprrovedbytextBox.Size = new System.Drawing.Size(227, 26);
            this.AprrovedbytextBox.TabIndex = 162;
            // 
            // Aprrovedbylabel
            // 
            this.Aprrovedbylabel.AutoSize = true;
            this.Aprrovedbylabel.Location = new System.Drawing.Point(1133, 3);
            this.Aprrovedbylabel.Name = "Aprrovedbylabel";
            this.Aprrovedbylabel.Size = new System.Drawing.Size(97, 20);
            this.Aprrovedbylabel.TabIndex = 161;
            this.Aprrovedbylabel.Text = "Approved by";
            // 
            // Concessionform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1878, 1144);
            this.Controls.Add(this.AprrovedbytextBox);
            this.Controls.Add(this.Aprrovedbylabel);
            this.Controls.Add(this.Expireddate);
            this.Controls.Add(this.DetailtextBox);
            this.Controls.Add(this.Requestdate);
            this.Controls.Add(this.Closedate);
            this.Controls.Add(this.StatusBox);
            this.Controls.Add(this.closedatelabel);
            this.Controls.Add(this.RequestbytextBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ADGVCS);
            this.Controls.Add(this.ShowAllDataButton);
            this.Controls.Add(this.UpdateButton);
            this.Controls.Add(this.InsertButton);
            this.Controls.Add(this.Expireddatelabel);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.requestbyLabel);
            this.Controls.Add(this.Requestdatelable);
            this.Controls.Add(this.Detaillabel);
            this.Controls.Add(this.Csnumber);
            this.Controls.Add(this.CSnumberTextBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Concessionform";
            this.Text = "Concession";
            this.Load += new System.EventHandler(this.Concessionform_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ADGVCS)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker Expireddate;
        private System.Windows.Forms.TextBox DetailtextBox;
        private System.Windows.Forms.DateTimePicker Requestdate;
        private System.Windows.Forms.DateTimePicker Closedate;
        private System.Windows.Forms.ComboBox StatusBox;
        private System.Windows.Forms.Label closedatelabel;
        private System.Windows.Forms.TextBox RequestbytextBox;
        private System.Windows.Forms.Label label1;
        private ADGV.AdvancedDataGridView ADGVCS;
        private System.Windows.Forms.Button ShowAllDataButton;
        private System.Windows.Forms.Button UpdateButton;
        private System.Windows.Forms.Button InsertButton;
        private System.Windows.Forms.Label Expireddatelabel;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Label requestbyLabel;
        private System.Windows.Forms.Label Requestdatelable;
        private System.Windows.Forms.Label Detaillabel;
        private System.Windows.Forms.Label Csnumber;
        private System.Windows.Forms.TextBox CSnumberTextBox;
        private System.Windows.Forms.TextBox AprrovedbytextBox;
        private System.Windows.Forms.Label Aprrovedbylabel;
    }
}