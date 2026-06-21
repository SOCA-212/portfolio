namespace AMOEM
{
    partial class ReviewAuthForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReviewAuthForm));
            this.SuspendLayout();
            // 
            // ReviewAuthForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ReviewAuthForm";
            this.Load += new System.EventHandler(this.ReviewAuthForm_Load_1);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private ADGV.AdvancedDataGridView advancedDataGridView1;
        private System.Windows.Forms.Button ExportButton;
        private System.Windows.Forms.ComboBox AircraftEngineTypeComboBox;
        private System.Windows.Forms.ComboBox CatComboBox;
        private System.Windows.Forms.ComboBox DepartmentComboBox;
        private System.Windows.Forms.ComboBox StationComboBox;
        private System.Windows.Forms.ComboBox TeamComboBox;
        private System.Windows.Forms.Button PrintButton;
        private System.Windows.Forms.TextBox TitleTextBox;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button button1;
    }
}