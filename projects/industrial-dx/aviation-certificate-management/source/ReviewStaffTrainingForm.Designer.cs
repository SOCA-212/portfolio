namespace AMOEM
{
    partial class ReviewStaffTrainingForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReviewStaffTrainingForm));
            this.advancedDataGridView_Training = new ADGV.AdvancedDataGridView();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.advancedDataGridView_Training)).BeginInit();
            this.SuspendLayout();
            // 
            // advancedDataGridView_Training
            // 
            this.advancedDataGridView_Training.AllowUserToAddRows = false;
            this.advancedDataGridView_Training.AllowUserToDeleteRows = false;
            this.advancedDataGridView_Training.AllowUserToResizeRows = false;
            this.advancedDataGridView_Training.AutoGenerateContextFilters = true;
            this.advancedDataGridView_Training.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.advancedDataGridView_Training.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.advancedDataGridView_Training.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Gold;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.advancedDataGridView_Training.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.advancedDataGridView_Training.ColumnHeadersHeight = 4;
            this.advancedDataGridView_Training.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.advancedDataGridView_Training.DateWithTime = false;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.advancedDataGridView_Training.DefaultCellStyle = dataGridViewCellStyle2;
            this.advancedDataGridView_Training.EnableHeadersVisualStyles = false;
            this.advancedDataGridView_Training.Location = new System.Drawing.Point(12, 29);
            this.advancedDataGridView_Training.Name = "advancedDataGridView_Training";
            this.advancedDataGridView_Training.ReadOnly = true;
            this.advancedDataGridView_Training.RowHeadersVisible = false;
            this.advancedDataGridView_Training.RowHeadersWidth = 62;
            this.advancedDataGridView_Training.RowTemplate.Height = 28;
            this.advancedDataGridView_Training.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.advancedDataGridView_Training.Size = new System.Drawing.Size(1872, 920);
            this.advancedDataGridView_Training.TabIndex = 2;
            this.advancedDataGridView_Training.TimeFilter = false;
            this.advancedDataGridView_Training.SortStringChanged += new System.EventHandler(this.advancedDataGridView_Training_SortStringChanged);
            this.advancedDataGridView_Training.FilterStringChanged += new System.EventHandler(this.advancedDataGridView_Training_FilterStringChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "Total Rows: ";
            // 
            // ReviewStaffTrainingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1370, 749);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.advancedDataGridView_Training);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximumSize = new System.Drawing.Size(1916, 1071);
            this.MinimumSize = new System.Drawing.Size(1362, 718);
            this.Name = "ReviewStaffTrainingForm";
            this.Text = "Staff Training";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.ReviewStaffTrainingForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.advancedDataGridView_Training)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ADGV.AdvancedDataGridView advancedDataGridView_Training;
        private System.Windows.Forms.Label label1;
    }
}