namespace AMOEM
{
    partial class EditQualificationForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditQualificationForm));
            this.StaffIDTextBox = new System.Windows.Forms.TextBox();
            this.ProofOfCompletionTextBox = new System.Windows.Forms.TextBox();
            this.LastTrain = new System.Windows.Forms.DateTimePicker();
            this.DateOfExpiry = new System.Windows.Forms.DateTimePicker();
            this.advancedDataGridView_EditQualificationForm = new ADGV.AdvancedDataGridView();
            this.UpdateButton = new System.Windows.Forms.Button();
            this.InsertButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.ShowAllQualificationButton = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.RecurrentTrainingRequiredComboBox = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.advancedDataGridView_EditQualificationForm)).BeginInit();
            this.SuspendLayout();
            // 
            // StaffIDTextBox
            // 
            this.StaffIDTextBox.Location = new System.Drawing.Point(938, 55);
            this.StaffIDTextBox.Name = "StaffIDTextBox";
            this.StaffIDTextBox.Size = new System.Drawing.Size(222, 26);
            this.StaffIDTextBox.TabIndex = 0;
            this.StaffIDTextBox.Click += new System.EventHandler(this.StaffIDTextBox_Click);
            this.StaffIDTextBox.TextChanged += new System.EventHandler(this.StaffIDTextBox_TextChanged);
            this.StaffIDTextBox.Enter += new System.EventHandler(this.StaffIDTextBox_Enter);
            this.StaffIDTextBox.Leave += new System.EventHandler(this.StaffIDTextBox_Leave);
            // 
            // ProofOfCompletionTextBox
            // 
            this.ProofOfCompletionTextBox.Location = new System.Drawing.Point(938, 228);
            this.ProofOfCompletionTextBox.Name = "ProofOfCompletionTextBox";
            this.ProofOfCompletionTextBox.Size = new System.Drawing.Size(222, 26);
            this.ProofOfCompletionTextBox.TabIndex = 2;
            this.ProofOfCompletionTextBox.Click += new System.EventHandler(this.ProofOfCompletionTextBox_Click);
            this.ProofOfCompletionTextBox.TextChanged += new System.EventHandler(this.ProofOfCompletionTextBox_TextChanged);
            this.ProofOfCompletionTextBox.Enter += new System.EventHandler(this.ProofOfCompletionTextBox_Enter);
            this.ProofOfCompletionTextBox.Leave += new System.EventHandler(this.ProofOfCompletionTextBox_Leave);
            // 
            // LastTrain
            // 
            this.LastTrain.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.LastTrain.Location = new System.Drawing.Point(938, 142);
            this.LastTrain.Name = "LastTrain";
            this.LastTrain.Size = new System.Drawing.Size(222, 26);
            this.LastTrain.TabIndex = 3;
            // 
            // DateOfExpiry
            // 
            this.DateOfExpiry.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DateOfExpiry.Location = new System.Drawing.Point(1221, 151);
            this.DateOfExpiry.Name = "DateOfExpiry";
            this.DateOfExpiry.Size = new System.Drawing.Size(222, 26);
            this.DateOfExpiry.TabIndex = 4;
            // 
            // advancedDataGridView_EditQualificationForm
            // 
            this.advancedDataGridView_EditQualificationForm.AllowUserToAddRows = false;
            this.advancedDataGridView_EditQualificationForm.AllowUserToDeleteRows = false;
            this.advancedDataGridView_EditQualificationForm.AllowUserToResizeRows = false;
            this.advancedDataGridView_EditQualificationForm.AutoGenerateContextFilters = true;
            this.advancedDataGridView_EditQualificationForm.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.advancedDataGridView_EditQualificationForm.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.advancedDataGridView_EditQualificationForm.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Gold;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.advancedDataGridView_EditQualificationForm.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.advancedDataGridView_EditQualificationForm.ColumnHeadersHeight = 4;
            this.advancedDataGridView_EditQualificationForm.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.advancedDataGridView_EditQualificationForm.DateWithTime = false;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.advancedDataGridView_EditQualificationForm.DefaultCellStyle = dataGridViewCellStyle2;
            this.advancedDataGridView_EditQualificationForm.EnableHeadersVisualStyles = false;
            this.advancedDataGridView_EditQualificationForm.Location = new System.Drawing.Point(12, 32);
            this.advancedDataGridView_EditQualificationForm.Name = "advancedDataGridView_EditQualificationForm";
            this.advancedDataGridView_EditQualificationForm.ReadOnly = true;
            this.advancedDataGridView_EditQualificationForm.RowHeadersVisible = false;
            this.advancedDataGridView_EditQualificationForm.RowHeadersWidth = 62;
            this.advancedDataGridView_EditQualificationForm.RowTemplate.Height = 28;
            this.advancedDataGridView_EditQualificationForm.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.advancedDataGridView_EditQualificationForm.Size = new System.Drawing.Size(878, 700);
            this.advancedDataGridView_EditQualificationForm.TabIndex = 5;
            this.advancedDataGridView_EditQualificationForm.TimeFilter = false;
            this.advancedDataGridView_EditQualificationForm.SortStringChanged += new System.EventHandler(this.advancedDataGridView_EditQualificationForm_SortStringChanged);
            this.advancedDataGridView_EditQualificationForm.FilterStringChanged += new System.EventHandler(this.advancedDataGridView_EditQualificationForm_FilterStringChanged);
            this.advancedDataGridView_EditQualificationForm.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.advancedDataGridView_EditQualificationForm_CellClick);
            // 
            // UpdateButton
            // 
            this.UpdateButton.Location = new System.Drawing.Point(938, 312);
            this.UpdateButton.Name = "UpdateButton";
            this.UpdateButton.Size = new System.Drawing.Size(220, 42);
            this.UpdateButton.TabIndex = 6;
            this.UpdateButton.Text = "Update";
            this.UpdateButton.UseVisualStyleBackColor = true;
            this.UpdateButton.Click += new System.EventHandler(this.UpdateButton_Click);
            // 
            // InsertButton
            // 
            this.InsertButton.Location = new System.Drawing.Point(1221, 314);
            this.InsertButton.Name = "InsertButton";
            this.InsertButton.Size = new System.Drawing.Size(220, 42);
            this.InsertButton.TabIndex = 7;
            this.InsertButton.Text = "Insert";
            this.InsertButton.UseVisualStyleBackColor = true;
            this.InsertButton.Click += new System.EventHandler(this.InsertButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(694, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 20);
            this.label1.TabIndex = 8;
            this.label1.Text = "Total Rows:";
            // 
            // ShowAllQualificationButton
            // 
            this.ShowAllQualificationButton.Location = new System.Drawing.Point(1221, 225);
            this.ShowAllQualificationButton.Name = "ShowAllQualificationButton";
            this.ShowAllQualificationButton.Size = new System.Drawing.Size(220, 42);
            this.ShowAllQualificationButton.TabIndex = 9;
            this.ShowAllQualificationButton.Text = "Show All Qualification";
            this.ShowAllQualificationButton.UseVisualStyleBackColor = true;
            this.ShowAllQualificationButton.Click += new System.EventHandler(this.ShowAllQualificationButton_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(933, 32);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 20);
            this.label2.TabIndex = 10;
            this.label2.Text = "Staff ID";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(1216, 29);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(209, 20);
            this.label3.TabIndex = 11;
            this.label3.Text = "Recurrent Training Required";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(933, 118);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(79, 20);
            this.label4.TabIndex = 12;
            this.label4.Text = "Last Train";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(1216, 128);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(51, 20);
            this.label5.TabIndex = 13;
            this.label5.Text = "Expiry";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(933, 205);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(152, 20);
            this.label6.TabIndex = 14;
            this.label6.Text = "Proof Of Completion";
            // 
            // RecurrentTrainingRequiredComboBox
            // 
            this.RecurrentTrainingRequiredComboBox.FormattingEnabled = true;
            this.RecurrentTrainingRequiredComboBox.Items.AddRange(new object[] {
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
            this.RecurrentTrainingRequiredComboBox.Location = new System.Drawing.Point(1221, 52);
            this.RecurrentTrainingRequiredComboBox.Name = "RecurrentTrainingRequiredComboBox";
            this.RecurrentTrainingRequiredComboBox.Size = new System.Drawing.Size(222, 28);
            this.RecurrentTrainingRequiredComboBox.TabIndex = 40;
            this.RecurrentTrainingRequiredComboBox.SelectedIndexChanged += new System.EventHandler(this.RecurrentTrainingRequiredComboBox_SelectedIndexChanged);
            // 
            // EditQualificationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1473, 732);
            this.Controls.Add(this.RecurrentTrainingRequiredComboBox);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.ShowAllQualificationButton);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.InsertButton);
            this.Controls.Add(this.UpdateButton);
            this.Controls.Add(this.advancedDataGridView_EditQualificationForm);
            this.Controls.Add(this.DateOfExpiry);
            this.Controls.Add(this.LastTrain);
            this.Controls.Add(this.ProofOfCompletionTextBox);
            this.Controls.Add(this.StaffIDTextBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(1495, 788);
            this.MinimumSize = new System.Drawing.Size(1495, 788);
            this.Name = "EditQualificationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Continuation Training";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.EditQualificationForm_Load);
            this.Click += new System.EventHandler(this.EditQualificationForm_Click);
            ((System.ComponentModel.ISupportInitialize)(this.advancedDataGridView_EditQualificationForm)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox StaffIDTextBox;
        private System.Windows.Forms.TextBox ProofOfCompletionTextBox;
        private System.Windows.Forms.DateTimePicker LastTrain;
        private System.Windows.Forms.DateTimePicker DateOfExpiry;
        private ADGV.AdvancedDataGridView advancedDataGridView_EditQualificationForm;
        private System.Windows.Forms.Button UpdateButton;
        private System.Windows.Forms.Button InsertButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button ShowAllQualificationButton;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox RecurrentTrainingRequiredComboBox;
    }
}