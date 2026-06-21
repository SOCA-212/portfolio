namespace AMOEM
{
    partial class RosterUpdateForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RosterUpdateForm));
            this.EditAuthorizationButton = new System.Windows.Forms.Button();
            this.EditLicenceButton = new System.Windows.Forms.Button();
            this.EditQualificationButton = new System.Windows.Forms.Button();
            this.EditStampButton = new System.Windows.Forms.Button();
            this.EditStaffButton = new System.Windows.Forms.Button();
            this.UpcomingExpiryButton = new System.Windows.Forms.Button();
            this.EditQualifiedJobButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // EditAuthorizationButton
            // 
            this.EditAuthorizationButton.Location = new System.Drawing.Point(65, 19);
            this.EditAuthorizationButton.Margin = new System.Windows.Forms.Padding(2);
            this.EditAuthorizationButton.Name = "EditAuthorizationButton";
            this.EditAuthorizationButton.Size = new System.Drawing.Size(122, 31);
            this.EditAuthorizationButton.TabIndex = 0;
            this.EditAuthorizationButton.Text = "Edit Authorization";
            this.EditAuthorizationButton.UseVisualStyleBackColor = true;
            this.EditAuthorizationButton.Click += new System.EventHandler(this.EditAuthorizationButton_Click);
            // 
            // EditLicenceButton
            // 
            this.EditLicenceButton.Location = new System.Drawing.Point(65, 116);
            this.EditLicenceButton.Margin = new System.Windows.Forms.Padding(2);
            this.EditLicenceButton.Name = "EditLicenceButton";
            this.EditLicenceButton.Size = new System.Drawing.Size(122, 31);
            this.EditLicenceButton.TabIndex = 1;
            this.EditLicenceButton.Text = "Edit Licence";
            this.EditLicenceButton.UseVisualStyleBackColor = true;
            this.EditLicenceButton.Click += new System.EventHandler(this.EditLicenceButton_Click);
            // 
            // EditQualificationButton
            // 
            this.EditQualificationButton.Location = new System.Drawing.Point(65, 164);
            this.EditQualificationButton.Margin = new System.Windows.Forms.Padding(2);
            this.EditQualificationButton.Name = "EditQualificationButton";
            this.EditQualificationButton.Size = new System.Drawing.Size(122, 31);
            this.EditQualificationButton.TabIndex = 2;
            this.EditQualificationButton.Text = "Edit Qualification";
            this.EditQualificationButton.UseVisualStyleBackColor = true;
            this.EditQualificationButton.Click += new System.EventHandler(this.EditQualificationButton_Click);
            // 
            // EditStampButton
            // 
            this.EditStampButton.Location = new System.Drawing.Point(65, 212);
            this.EditStampButton.Margin = new System.Windows.Forms.Padding(2);
            this.EditStampButton.Name = "EditStampButton";
            this.EditStampButton.Size = new System.Drawing.Size(122, 31);
            this.EditStampButton.TabIndex = 3;
            this.EditStampButton.Text = "Edit Stamp";
            this.EditStampButton.UseVisualStyleBackColor = true;
            this.EditStampButton.Click += new System.EventHandler(this.EditStampButton_Click);
            // 
            // EditStaffButton
            // 
            this.EditStaffButton.Location = new System.Drawing.Point(65, 260);
            this.EditStaffButton.Margin = new System.Windows.Forms.Padding(2);
            this.EditStaffButton.Name = "EditStaffButton";
            this.EditStaffButton.Size = new System.Drawing.Size(122, 31);
            this.EditStaffButton.TabIndex = 26;
            this.EditStaffButton.Text = "Edit Staff";
            this.EditStaffButton.UseVisualStyleBackColor = true;
            this.EditStaffButton.Click += new System.EventHandler(this.EditStaffButton_Click);
            // 
            // UpcomingExpiryButton
            // 
            this.UpcomingExpiryButton.Location = new System.Drawing.Point(65, 308);
            this.UpcomingExpiryButton.Margin = new System.Windows.Forms.Padding(2);
            this.UpcomingExpiryButton.Name = "UpcomingExpiryButton";
            this.UpcomingExpiryButton.Size = new System.Drawing.Size(122, 31);
            this.UpcomingExpiryButton.TabIndex = 27;
            this.UpcomingExpiryButton.Text = "Upcoming Expiry";
            this.UpcomingExpiryButton.UseVisualStyleBackColor = true;
            this.UpcomingExpiryButton.Click += new System.EventHandler(this.UpcomingExpiryButton_Click);
            // 
            // EditQualifiedJobButton
            // 
            this.EditQualifiedJobButton.Location = new System.Drawing.Point(65, 68);
            this.EditQualifiedJobButton.Margin = new System.Windows.Forms.Padding(2);
            this.EditQualifiedJobButton.Name = "EditQualifiedJobButton";
            this.EditQualifiedJobButton.Size = new System.Drawing.Size(122, 31);
            this.EditQualifiedJobButton.TabIndex = 28;
            this.EditQualifiedJobButton.Text = "Edit Qualified Job";
            this.EditQualifiedJobButton.UseVisualStyleBackColor = true;
            this.EditQualifiedJobButton.Click += new System.EventHandler(this.EditQualifiedJobButton_Click);
            // 
            // RosterUpdateForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(256, 365);
            this.Controls.Add(this.EditQualifiedJobButton);
            this.Controls.Add(this.UpcomingExpiryButton);
            this.Controls.Add(this.EditStaffButton);
            this.Controls.Add(this.EditStampButton);
            this.Controls.Add(this.EditQualificationButton);
            this.Controls.Add(this.EditLicenceButton);
            this.Controls.Add(this.EditAuthorizationButton);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(272, 404);
            this.MinimumSize = new System.Drawing.Size(272, 404);
            this.Name = "RosterUpdateForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Roster Update";
            this.Load += new System.EventHandler(this.RosterUpdateForm_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button EditAuthorizationButton;
        private System.Windows.Forms.Button EditLicenceButton;
        private System.Windows.Forms.Button EditQualificationButton;
        private System.Windows.Forms.Button EditStampButton;
        private System.Windows.Forms.Button EditStaffButton;
        private System.Windows.Forms.Button UpcomingExpiryButton;
        private System.Windows.Forms.Button EditQualifiedJobButton;
    }
}