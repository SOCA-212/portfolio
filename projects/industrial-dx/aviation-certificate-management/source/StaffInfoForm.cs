using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Microsoft.Office.Interop.Word;
using Syncfusion.XlsIO;
using System.IO;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;


namespace AMOEM
{
    public partial class StaffInfoForm : Form
    {
        public StaffInfoForm()
        {
            InitializeComponent();
        }

        private void StaffInfoForm_Load(object sender, EventArgs e)
        {
            this.Bounds = Screen.PrimaryScreen.Bounds;

            this.ActiveControl = null;
            bindingSource1.RemoveFilter();
            advancedDataGridView1.Columns.Clear();
            advancedDataGridView1.DataSource = GetData(GetStaffInfo_query).Tables[0];
            bindingSource1.DataSource = advancedDataGridView1.DataSource;
            label1.Text = string.Format("Total rows: {0}", this.bindingSource1.List.Count);
            StatusComboBox.SelectedIndex = 2;
        }

        private void StaffInfoForm_Click(object sender, EventArgs e)
        {
            this.ActiveControl = null;
            /*if (fullname_global == "Full Name" && staffid_global == "Staff ID")
            {
                bindingSource1.RemoveFilter();
                advancedDataGridView1.Columns.Clear();
                advancedDataGridView1.DataSource = GetData(GetStaffInfo_query).Tables[0];
                bindingSource1.DataSource = advancedDataGridView1.DataSource;
                label1.Text = string.Format("Total rows: {0}", this.bindingSource1.List.Count);
            }*/
        }

        private string staffid_global = "";
        private string fullname_global = "";
        private string department_global = "";
        private string sta_global = "";
        private string status_global = "";
        private string authno_global = "";

        private string position_form = "";
        private string dob_form = "";
        private string onboard_form = "";
        private string phone_form = "";
        private string email_form = "";
        private string team_form = "";
        private string staffid_form = "";
        private string fullname_form = "";
        private string department_form = "";
        private string sta_form = "";
        private string portrait_form = "";
        private string grade_form = "";
        private string outboard_form = "";

        private BindingSource bindingSource1 = new BindingSource();
        private BindingSource bindingSource_Autho = new BindingSource();
        private BindingSource bindingSource_QualifiedJob = new BindingSource();
        private BindingSource bindingSource_Licence = new BindingSource();
        private BindingSource bindingSource_Stamp = new BindingSource();
        private BindingSource bindingSource_Training = new BindingSource();
        private BindingSource bindingSource_Quali = new BindingSource();
        private BindingSource bindingSource_History = new BindingSource();
        /*private string GetStaffInfo_query = @"select
                                            [STAFF].[Staff ID]
                                            , [STAFF].[Full Name]
                                            , IsNull([STAMP].[Auth No], '') As [Auth No]
                                            , [STAFF].[Department]
                                            , [STAFF].[Position]
                                            , [STAFF].[STA]
                                            , [STAFF].[Status]
                                            from [STAFF] left outer join [STAMP] 
                                            on [STAFF].[Staff ID] = [STAMP].[Staff ID]";*/
        private string GetStaffInfo_query = @"select
                                            [STAFF].[Staff ID]
                                            , [STAFF].[Full Name]
                                            , [STAFF].[Department]
                                            , [STAFF].[Position]
                                            , [STAFF].[STA]
                                            , [STAFF].[Status]
                                            from [STAFF]";


        // Get Data from SQL Server ******************************

        DataSet GetData(string s)
        {
            DataSet data = new DataSet();

            string query = s;
            using (SqlConnection connection = new SqlConnection(ConnectionString.connectionstring))
            {
                connection.Open();

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                adapter.Fill(data);
                connection.Close();
            }

            return data;
        }
        public static Bitmap ResizeImage(Image image, int width, int height)
        {
            var destRect = new System.Drawing.Rectangle(0, 0, width, height);
            var destImage = new Bitmap(width, height);

            destImage.SetResolution(image.HorizontalResolution, image.VerticalResolution);

            using (var graphics = Graphics.FromImage(destImage))
            {
                graphics.CompositingMode = CompositingMode.SourceCopy;
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                using (var wrapMode = new ImageAttributes())
                {
                    wrapMode.SetWrapMode(WrapMode.TileFlipXY);
                    graphics.DrawImage(image, destRect, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, wrapMode);
                }
            }

            return destImage;
        }

        private DataGridViewCellStyle GetHyperLinkStyleForGridCell()
        {
            // Set the Font and Uderline into the Content of the grid cell .  
            {
                DataGridViewCellStyle l_objDGVCS = new DataGridViewCellStyle();
                System.Drawing.Font l_objFont = new System.Drawing.Font(FontFamily.GenericSansSerif, 8, FontStyle.Underline);
                l_objDGVCS.Font = l_objFont;
                l_objDGVCS.ForeColor = Color.Blue;
                return l_objDGVCS;
            }
        }

        private void SetHyperLinkOnGrid()
        {
            if (advancedDataGridView1.Columns.Contains("Record"))
            {
                advancedDataGridView1.Columns["Record"].DefaultCellStyle = GetHyperLinkStyleForGridCell();
            }

        }

        // Show Authorization  ******************************

        private void ShowAuthoData()
        {
            string s = @"select [AUTHORIZATION].[Auth No]
		, [AUTHORIZATION].[Aircraft/Engine Type]
		, [AUTHORIZATION].[Cat]
		, [AUTHORIZATION].[Scope]
		, [AUTHORIZATION].[Issue]
        , [AUTHORIZATION].[Expiry]
		, [AUTHORIZATION].[Type Of Issue]
		, [AUTHORIZATION].[Status]
		, [AUTHORIZATION].[Reason Of Invalid]
        , [AUTHORIZATION].[Date Of Change]
        from [AUTHORIZATION]
        where [AUTHORIZATION].[Staff ID] = '" + StaffIDGlobal.StaffIDGlobalString + "'" +
        " order by [AUTHORIZATION].[Status] DESC, [Issue] DESC, [Date Of Change] DESC";
            advancedDataGridView_Autho.DataSource = GetData(s).Tables[0];
            bindingSource_Autho.DataSource = advancedDataGridView_Autho.DataSource;
            if (advancedDataGridView_Autho.Rows.Count > 0)
            {
                int row = advancedDataGridView_Autho.Rows.Count;
                List<int> highlight = new List<int>();
                for (int i = 0; i < row; i++)
                {
                    if (advancedDataGridView_Autho.Rows[i].Cells["Status"].Value.ToString() != "Valid")
                    {
                        highlight.Add(i);
                    }
                }
                foreach (int m in highlight)
                {
                    advancedDataGridView_Autho.Rows[m].DefaultCellStyle.ForeColor = Color.Gray;
                }
            }
        }

        // Show Qualified Job ******************************

        private void ShowQualifiedJobData()
        {
            string s = @"select
                            [QUALIFIED JOB].[Job Position],
                            [QUALIFIED JOB].[Ref No],
                            [QUALIFIED JOB].[Aircraft/Engine Type],
                            [QUALIFIED JOB].[Detail Of Approved Function],
                            [QUALIFIED JOB].[Issue],
                            [QUALIFIED JOB].[Expiry],
                            [QUALIFIED JOB].[Status],
                            [QUALIFIED JOB].[Reason Of Invalid],
                            [QUALIFIED JOB].[Date Of Change]
                            from [QUALIFIED JOB]
                            where [QUALIFIED JOB].[Staff ID] = '" + StaffIDGlobal.StaffIDGlobalString + "' " +
                            "order by [QUALIFIED JOB].[Status] DESC, [Issue] DESC, [Date Of Change] DESC";
            advancedDataGridView_QualifiedJob.DataSource = GetData(s).Tables[0];
            bindingSource_QualifiedJob.DataSource = advancedDataGridView_QualifiedJob.DataSource;
            if (advancedDataGridView_QualifiedJob.Rows.Count > 0)
            {
                int row = advancedDataGridView_QualifiedJob.Rows.Count;
                List<int> highlight = new List<int>();
                for (int i = 0; i < row; i++)
                {
                    if (advancedDataGridView_QualifiedJob.Rows[i].Cells["Status"].Value.ToString() != "Valid")
                    {
                        highlight.Add(i);
                    }
                }
                foreach (int m in highlight)
                {
                    advancedDataGridView_QualifiedJob.Rows[m].DefaultCellStyle.ForeColor = Color.Gray;
                }
            }
        }

        // Show Licence  ******************************

        private void ShowLicenceData()
        {
            string s = @"select [LICENCE].[Licence No]
	        , [LICENCE].[Aircraft/Engine Type]
	        , [LICENCE].[Cat]
	        , [LICENCE].[Issue]
	        , [LICENCE].[Expiry]
	        , [LICENCE].[Remark]
            from [LICENCE]
            where [LICENCE].[Staff ID] = '" + StaffIDGlobal.StaffIDGlobalString + "'" +
            " order by [Expiry] DESC, [Remark] DESC";
            advancedDataGridView_Licence.Columns.Clear();
            advancedDataGridView_Licence.DataSource = GetData(s).Tables[0];
            bindingSource_Licence.DataSource = advancedDataGridView_Licence.DataSource;
            if (advancedDataGridView_Licence.Rows.Count > 0)
            {
                int row = advancedDataGridView_Licence.Rows.Count;
                List<int> highlight = new List<int>();
                for (int i = 0; i < row; i++)
                {
                    if (advancedDataGridView_Licence.Rows[i].Cells["Remark"].Value.ToString() != "Current")
                    {
                        highlight.Add(i);
                    }
                }
                foreach (int m in highlight)
                {
                    advancedDataGridView_Licence.Rows[m].DefaultCellStyle.ForeColor = Color.LightGray;
                }
            }
        }

        // Show Stamp  ******************************

        private void ShowStampData()
        {
            string s = @"select [STAMP].[Auth No]
	        , [STAMP].[Status]
	        , [STAMP].[Issue]
	        , [STAMP].[Return]
	        , [STAMP].[Remark]
            from [STAMP] join [STAFF] on [STAMP].[Staff ID] = [STAFF].[Staff ID]
            where [STAFF].[Status] = 'Working'
            and [STAMP].[Staff ID] = '" + StaffIDGlobal.StaffIDGlobalString + "'" +
            " order by [STAMP].[Status] DESC, [Issue] DESC, [Remark] DESC";
            advancedDataGridView_Stamp.Columns.Clear();
            advancedDataGridView_Stamp.DataSource = GetData(s).Tables[0];
            bindingSource_Stamp.DataSource = advancedDataGridView_Stamp.DataSource;
            if (advancedDataGridView_Stamp.Rows.Count > 0)
            {
                int row = advancedDataGridView_Stamp.Rows.Count;
                List<int> highlight = new List<int>();
                for (int i = 0; i < row; i++)
                {
                    if (advancedDataGridView_Stamp.Rows[i].Cells["Remark"].Value.ToString() != "Current")
                    {
                        highlight.Add(i);
                    }
                }
                foreach (int m in highlight)
                {
                    advancedDataGridView_Stamp.Rows[m].DefaultCellStyle.ForeColor = Color.LightGray;
                }
            }
        }

        // Show History  ******************************

        private void ShowHistory()
        {
            string s = @"SELECT 
                    [Employment History].[Company],
                    [Employment History].[Job position],
                    [Employment History].[From],
                    [Employment History].[To]
                 FROM [Employment History]
                 WHERE [Employment History].[Staff ID] = '" + StaffIDGlobal.StaffIDGlobalString + @"'
                 ORDER BY [From] DESC";

            advancedDataGridView_History.DataSource = GetData(s).Tables[0];
            bindingSource_History.DataSource = advancedDataGridView_History.DataSource;

            // Đảm bảo màu hiển thị rõ (nếu có style cũ bị giữ lại)
            advancedDataGridView_History.DefaultCellStyle.ForeColor = Color.Black;
            advancedDataGridView_History.DefaultCellStyle.BackColor = Color.White;
        }



        // Show Qualification  ******************************

        private void ShowQualiData()
        {
            string s = @"select [Recurrent Training Required]
	        , [QUALIFICATION].[Last Train]
	        , [QUALIFICATION].[Expiry]
	        , [QUALIFICATION].[Proof]
            from
            [QUALIFICATION] join [JOB TITLE] on [QUALIFICATION].[Staff ID] = [JOB TITLE].[Staff ID]
            join [STAFF] on [QUALIFICATION].[Staff ID] = [STAFF].[Staff ID]
            where 
                (
	                (
		                ([JOB TITLE].[Job Title] like '%A 320%')
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'AMO procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Safety Management System'
		                or QUALIFICATION.[Recurrent Training Required] = 'Human Factor'
		                or QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group1)'
		                or QUALIFICATION.[Recurrent Training Required] = 'Ramp Safety'
		                or QUALIFICATION.[Recurrent Training Required] = 'A320F Type training'
		                or QUALIFICATION.[Recurrent Training Required] = 'SPA maintenance procedures training'
		                
		                or QUALIFICATION.[Recurrent Training Required] = 'RVSM'
		                or QUALIFICATION.[Recurrent Training Required] = 'PBN'
		                or QUALIFICATION.[Recurrent Training Required] = 'AWO'
		                or QUALIFICATION.[Recurrent Training Required] = 'De-icing/Anti-icing')
	                )

	                OR

	                (
		                ([JOB TITLE].[Job Title] like '%A 787%')
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'AMO procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Safety Management System'
		                or QUALIFICATION.[Recurrent Training Required] = 'Human Factor'
		                or QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group1)'
		                or QUALIFICATION.[Recurrent Training Required] = 'Ramp Safety'
		                or QUALIFICATION.[Recurrent Training Required] = 'B787 Type training'
		                or QUALIFICATION.[Recurrent Training Required] = 'SPA maintenance procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'EDTO'
		                
		                or QUALIFICATION.[Recurrent Training Required] = 'RVSM'
		                or QUALIFICATION.[Recurrent Training Required] = 'PBN'
		                or QUALIFICATION.[Recurrent Training Required] = 'AWO'
		                or QUALIFICATION.[Recurrent Training Required] = 'De-icing/Anti-icing'
		                or QUALIFICATION.[Recurrent Training Required] = 'PBCS')
	                )

	                OR

	                (
		                ([JOB TITLE].[Job Title] like '%AUD%')
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'AMO procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Safety Management System'
		                or QUALIFICATION.[Recurrent Training Required] = 'Human Factor'
		                or QUALIFICATION.[Recurrent Training Required] = 'Ramp Safety'
		                or QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group1)'
		                or QUALIFICATION.[Recurrent Training Required] = 'SPA maintenance procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'RVSM'
		                or QUALIFICATION.[Recurrent Training Required] = 'PBN'
		                or QUALIFICATION.[Recurrent Training Required] = 'RII')

	                )

	                OR

	                (	([JOB TITLE].[Job Title] like '%B1 320%'
		                or [JOB TITLE].[Job Title] like '%B2 320%')
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'AMO procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Safety Management System'
		                or QUALIFICATION.[Recurrent Training Required] = 'Human Factor'
		                or QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group1)'
		                or QUALIFICATION.[Recurrent Training Required] = 'Ramp Safety'
		                or QUALIFICATION.[Recurrent Training Required] = 'A320F Type training'
		                or QUALIFICATION.[Recurrent Training Required] = 'SPA maintenance procedures training'
		                
		                or QUALIFICATION.[Recurrent Training Required] = 'RVSM'
		                or QUALIFICATION.[Recurrent Training Required] = 'PBN'
		                or QUALIFICATION.[Recurrent Training Required] = 'AWO'
		                or QUALIFICATION.[Recurrent Training Required] = 'De-icing/Anti-icing'
		                or QUALIFICATION.[Recurrent Training Required] = 'RII')
	                )

	                OR

	                (	
		                ([JOB TITLE].[Job Title] like '%B1 787%'
		                or [JOB TITLE].[Job Title] like '%B2 787%')
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'AMO procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Safety Management System'
		                or QUALIFICATION.[Recurrent Training Required] = 'Human Factor'
		                or QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group1)'
		                or QUALIFICATION.[Recurrent Training Required] = 'Ramp Safety'
		                or QUALIFICATION.[Recurrent Training Required] = 'B787 Type training'
		                or QUALIFICATION.[Recurrent Training Required] = 'SPA maintenance procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'EDTO'
		                
		                or QUALIFICATION.[Recurrent Training Required] = 'RVSM'
		                or QUALIFICATION.[Recurrent Training Required] = 'PBN'
		                or QUALIFICATION.[Recurrent Training Required] = 'AWO'
		                or QUALIFICATION.[Recurrent Training Required] = 'De-icing/Anti-icing'
		                or QUALIFICATION.[Recurrent Training Required] = 'RII'
		                or QUALIFICATION.[Recurrent Training Required] = 'PBCS')
	                )

	                OR

	                (
		                ([JOB TITLE].[Job Title] like '%BSI CFM56%')
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'AMO procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Safety Management System'
		                or QUALIFICATION.[Recurrent Training Required] = 'Human Factor'
		                or QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group1)'
		                or QUALIFICATION.[Recurrent Training Required] = 'Ramp Safety'
		                or QUALIFICATION.[Recurrent Training Required] = 'SPA maintenance procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'BSI on engine: CFM56')
	                )
	
	                OR

	                (
		                ([JOB TITLE].[Job Title] like '%BSI LEAP-1A%')
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'AMO procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Safety Management System'
		                or QUALIFICATION.[Recurrent Training Required] = 'Human Factor'
		                or QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group1)'
		                or QUALIFICATION.[Recurrent Training Required] = 'Ramp Safety'
		                or QUALIFICATION.[Recurrent Training Required] = 'SPA maintenance procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'BSI on engine: LEAP-1A')
	                )
	
	                OR

	                (
		                ([JOB TITLE].[Job Title] like '%BSI V2500%')
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'AMO procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Safety Management System'
		                or QUALIFICATION.[Recurrent Training Required] = 'Human Factor'
		                or QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group1)'
		                or QUALIFICATION.[Recurrent Training Required] = 'Ramp Safety'
		                or QUALIFICATION.[Recurrent Training Required] = 'SPA maintenance procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'BSI on engine: V2500')
	                )

	                OR

	                (
		                ([JOB TITLE].[Job Title] like '%BSI GENX%')
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'AMO procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Safety Management System'
		                or QUALIFICATION.[Recurrent Training Required] = 'Human Factor'
		                or QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group1)'
		                or QUALIFICATION.[Recurrent Training Required] = 'Ramp Safety'
		                or QUALIFICATION.[Recurrent Training Required] = 'SPA maintenance procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'BSI on engine: GENX')
	                )

	                OR

	                (
		                ([JOB TITLE].[Job Title] like '%MCC CONTROLLER%')
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'AMO procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Safety Management System'
		                or QUALIFICATION.[Recurrent Training Required] = 'Human Factor'
		                or QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group1)'
		                or QUALIFICATION.[Recurrent Training Required] = 'SPA maintenance procedures training'
		      		                
		                or QUALIFICATION.[Recurrent Training Required] = 'RVSM'
		                or QUALIFICATION.[Recurrent Training Required] = 'PBN'
		                or QUALIFICATION.[Recurrent Training Required] = 'AWO'
		                or QUALIFICATION.[Recurrent Training Required] = 'RII'
		                or QUALIFICATION.[Recurrent Training Required] = 'PBCS'
		                or QUALIFICATION.[Recurrent Training Required] = 'EDTO'
		                or QUALIFICATION.[Recurrent Training Required] = 'De-icing/Anti-icing')
	                )

	                OR

	                (
		                ([JOB TITLE].[Job Title] like '%MECHANIC 320%'
		                or [JOB TITLE].[Job Title] like '%MECHANIC 787%')
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'AMO procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Safety Management System'
		                or QUALIFICATION.[Recurrent Training Required] = 'Human Factor'
		                or QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group1)'
		                or QUALIFICATION.[Recurrent Training Required] = 'Ramp Safety'
		                or QUALIFICATION.[Recurrent Training Required] = 'Ground Handling'

)
	                )

 	                OR

	                (
		                ([JOB TITLE].[Job Title] like '%STORE INSPECTOR%')
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'AMO procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Safety Management System'
		                or QUALIFICATION.[Recurrent Training Required] = 'Human Factor'
		                or QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group2)'
		                or QUALIFICATION.[Recurrent Training Required] = 'SPA maintenance procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Part & Material incoming inspection'
		                or QUALIFICATION.[Recurrent Training Required] = 'Dangerous Good for store staff')
	                )

	                OR

	                (
		                ([JOB TITLE].[Job Title] like '%STRUCTURE METALLIC 320%')
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'AMO procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Safety Management System'
		                or QUALIFICATION.[Recurrent Training Required] = 'Human Factor'
		                or QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group1)'
		                or QUALIFICATION.[Recurrent Training Required] = 'Ramp Safety'
		                or QUALIFICATION.[Recurrent Training Required] = 'SPA maintenance procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Structure Repair (A320 Metallic)')
	                )
	
	                OR

	                (
		                ([JOB TITLE].[Job Title] like '%STRUCTURE COMPOSITE 320%')
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'AMO procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Safety Management System'
		                or QUALIFICATION.[Recurrent Training Required] = 'Human Factor'
		                or QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group1)'
		                or QUALIFICATION.[Recurrent Training Required] = 'Ramp Safety'
		                or QUALIFICATION.[Recurrent Training Required] = 'SPA maintenance procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Structure Repair (A320 Composite)')
	                )
	
	                OR

	                (
		                ([JOB TITLE].[Job Title] like '%STRUCTURE METALLIC 787%')
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'AMO procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Safety Management System'
		                or QUALIFICATION.[Recurrent Training Required] = 'Human Factor'
		                or QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group1)'
		                or QUALIFICATION.[Recurrent Training Required] = 'Ramp Safety'
		                or QUALIFICATION.[Recurrent Training Required] = 'SPA maintenance procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Structure Repair (B787 Metallic)')
	                )
	
	                OR

	                (
		                ([JOB TITLE].[Job Title] like '%STRUCTURE COMPOSITE 787%')
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'AMO procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Safety Management System'
		                or QUALIFICATION.[Recurrent Training Required] = 'Human Factor'
		                or QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group1)'
		                or QUALIFICATION.[Recurrent Training Required] = 'Ramp Safety'
		                or QUALIFICATION.[Recurrent Training Required] = 'SPA maintenance procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Structure Repair (B787 Composite)')
	                )

	                OR


	                (
		                ([JOB TITLE].[Job Title] like '%STORE KEEPER%')
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'AMO procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Safety Management System'
		                or QUALIFICATION.[Recurrent Training Required] = 'Human Factor'
		                or QUALIFICATION.[Recurrent Training Required] = 'Dangerous Good for store staff'
		                or QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group2)')
	                )

	                OR


	                (
		                ([JOB TITLE].[Job Title] like '%TOOL CONTROLLER%')
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'AMO procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Safety Management System'
		                or QUALIFICATION.[Recurrent Training Required] = 'Human Factor'
		                or QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group2)')
	                )
	                OR

	                (
		                ([JOB TITLE].[Job Title] like '%SUPERVISOR 320%'
                          or [JOB TITLE].[Job Title] like '%SUPERVISOR 787%' )
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'AMO procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Safety Management System'
		                or QUALIFICATION.[Recurrent Training Required] = 'Human Factor'
		                or QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group1)'
		                or QUALIFICATION.[Recurrent Training Required] = 'Ramp Safety'
		                or QUALIFICATION.[Recurrent Training Required] = 'SPA maintenance procedures training')
	                )

	                OR

	                (
		                ([JOB TITLE].[Job Title] like '%TECH SERVICE 787%')
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'AMO procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Safety Management System'
		                or QUALIFICATION.[Recurrent Training Required] = 'Human Factor'
		                or QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group1)'
		                or QUALIFICATION.[Recurrent Training Required] = 'B787 Type training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Ramp Safety'
		                or QUALIFICATION.[Recurrent Training Required] = 'SPA maintenance procedures training'
		                
		                or QUALIFICATION.[Recurrent Training Required] = 'RVSM'
		                or QUALIFICATION.[Recurrent Training Required] = 'PBN'
		                or QUALIFICATION.[Recurrent Training Required] = 'AWO'
		                or QUALIFICATION.[Recurrent Training Required] = 'RII'
		                or QUALIFICATION.[Recurrent Training Required] = 'PBCS'
		                or QUALIFICATION.[Recurrent Training Required] = 'EDTO'
		                or QUALIFICATION.[Recurrent Training Required] = 'De-icing/Anti-icing')
	                )

	                OR

	                (
		                ([JOB TITLE].[Job Title] like '%TECH SERVICE 320%')
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'AMO procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Safety Management System'
		                or QUALIFICATION.[Recurrent Training Required] = 'Human Factor'
		                or QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group1)'
		                or QUALIFICATION.[Recurrent Training Required] = 'A320F Type training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Ramp Safety'
		                or QUALIFICATION.[Recurrent Training Required] = 'SPA maintenance procedures training'
		                
		                or QUALIFICATION.[Recurrent Training Required] = 'RVSM'
		                or QUALIFICATION.[Recurrent Training Required] = 'PBN'
		                or QUALIFICATION.[Recurrent Training Required] = 'AWO'
		                or QUALIFICATION.[Recurrent Training Required] = 'RII'
		                or QUALIFICATION.[Recurrent Training Required] = 'De-icing/Anti-icing')

	                )
                  
                    OR

	                (
		                ([JOB TITLE].[Job Title] like '%MAINTENANCE RECORD CONTROLLER%')
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'AMO procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Safety Management System'
                        or QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group2)'
                        or QUALIFICATION.[Recurrent Training Required] = 'SPA maintenance procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Human Factor')

	                )

                    OR

                    (
		                ([JOB TITLE].[Job Title] like '%AMO STAFF%')
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'AMO procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Safety Management System'
                        or QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group1)'
		                or QUALIFICATION.[Recurrent Training Required] = 'Ramp Safety'
		                or QUALIFICATION.[Recurrent Training Required] = 'Human Factor')

	                )

 
                    OR

                    (
		                ([JOB TITLE].[Job Title] like '%RAMP DRIVER-1%')
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group2)'
                        or QUALIFICATION.[Recurrent Training Required] = 'Dangerous Good Awareness'
                        or QUALIFICATION.[Recurrent Training Required] = N'Kiến thức chung Hàng không dân dụng'
		                or QUALIFICATION.[Recurrent Training Required] = N'Điều khiển xe ô tô thông thường')

	                )
                    OR

                    (
		                ([JOB TITLE].[Job Title] like '%RAMP DRIVER-2%')
		                and
		                ( QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group2)'
                        or QUALIFICATION.[Recurrent Training Required] = 'Dangerous Good Awareness'
                        or QUALIFICATION.[Recurrent Training Required] = N'Kiến thức chung Hàng không dân dụng'
                        or QUALIFICATION.[Recurrent Training Required] = N'Điều khiển xe đầu kéo')

	                )
                    OR

                    (
		                ([JOB TITLE].[Job Title] like '%RAMP DRIVER-3%')
		                and
		                ( QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group2)'
                        or QUALIFICATION.[Recurrent Training Required] = 'Dangerous Good Awareness'
                        or QUALIFICATION.[Recurrent Training Required] = N'Kiến thức chung Hàng không dân dụng'
                        or QUALIFICATION.[Recurrent Training Required] = N'Điều khiển xe bán tải kéo rơ moóc')

	                )
                    OR

                    (
		                ([JOB TITLE].[Job Title] like '%RAMP DRIVER-4%')
		                and
		                ( QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group2)'
                        or QUALIFICATION.[Recurrent Training Required] = 'Dangerous Good Awareness'
                        or QUALIFICATION.[Recurrent Training Required] = N'Kiến thức chung Hàng không dân dụng'
                        or QUALIFICATION.[Recurrent Training Required] = N'Vận hành thiết bị cấp điện cho tàu bay')

	                )

                    OR

                    (
		                ([JOB TITLE].[Job Title] like '%SQE%')
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'AMO procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Safety Management System'
		                or QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group1)'
                        or QUALIFICATION.[Recurrent Training Required] = 'Human Factor'
		                or QUALIFICATION.[Recurrent Training Required] = 'Ramp Safety'
		                or QUALIFICATION.[Recurrent Training Required] = 'SPA maintenance procedures training')
	                )

                    OR

                    (
		                ([JOB TITLE].[Job Title] like '%CAB%')
		                and
		                (QUALIFICATION.[Recurrent Training Required] = 'AMO procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Safety Management System'
		                or QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group1)'
                        or QUALIFICATION.[Recurrent Training Required] = 'Human Factor'
		                or QUALIFICATION.[Recurrent Training Required] = 'Ramp Safety'
		                or QUALIFICATION.[Recurrent Training Required] = 'SPA maintenance procedures training'
		                or QUALIFICATION.[Recurrent Training Required] = 'Aircraft cabin maintenance training')
	                )
                )
            and [STAFF].[Status] = 'Working'
            and [QUALIFICATION].[Staff ID] = '" + StaffIDGlobal.StaffIDGlobalString + "' order by [Expiry] DESC";
            advancedDataGridView_Quali.Columns.Clear();
            advancedDataGridView_Quali.DataSource = GetData(s).Tables[0];
            bindingSource_Quali.DataSource = advancedDataGridView_Quali.DataSource;
            if (advancedDataGridView_Quali.Rows.Count > 0)
            {
                int row = advancedDataGridView_Quali.Rows.Count;
                List<int> highlight = new List<int>();
                for (int i = 0; i < row; i++)
                {
                    if (DateTime.Parse(advancedDataGridView_Quali.Rows[i].Cells["Expiry"].Value.ToString()) < DateTime.Today)
                    {
                        highlight.Add(i);
                    }
                }
                foreach (int m in highlight)
                {
                    advancedDataGridView_Quali.Rows[m].DefaultCellStyle.ForeColor = Color.LightGray;
                }
            }
        }

        //Filter on AdvancedDataGridView Zuby ADGV ******************************        
        
        private void advancedDataGridView1_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource1.Sort = this.advancedDataGridView1.SortString;
            label1.Text = string.Format("Total rows: {0}", bindingSource1.List.Count);

        }

        private void advancedDataGridView1_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource1.Filter = this.advancedDataGridView1.FilterString;
            label1.Text = string.Format("Total rows: {0}", bindingSource1.List.Count);

        }

        private void advancedDataGridView_Autho_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource_Autho.Sort = this.advancedDataGridView_Autho.SortString;

        }

        private void advancedDataGridView_Autho_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource_Autho.Filter = this.advancedDataGridView_Autho.FilterString;

        }

        private void advancedDataGridView_Licence_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource_Licence.Sort = this.advancedDataGridView_Licence.SortString;

        }

        private void advancedDataGridView_Licence_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource_Licence.Filter = this.advancedDataGridView_Licence.FilterString;

        }
        private void advancedDataGridView_Stamp_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource_Stamp.Sort = this.advancedDataGridView_Stamp.SortString;

        }

        private void advancedDataGridView_Stamp_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource_Stamp.Filter = this.advancedDataGridView_Stamp.FilterString;

        }

        private void advancedDataGridView_History_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource_History.Sort = this.advancedDataGridView_History.SortString;

        }

        private void advancedDataGridView_History_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource_History.Filter = this.advancedDataGridView_History.FilterString;

        }

        /*
         private void advancedDataGridView_Training_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource_Training.Sort = this.advancedDataGridView_Training.SortString;

        }

        private void advancedDataGridView_Training_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource_Training.Filter = this.advancedDataGridView_Training.FilterString;

        }*/
        private void advancedDataGridView_Quali_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource_Quali.Sort = this.advancedDataGridView_Quali.SortString;

        }

        private void advancedDataGridView_Quali_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource_Quali.Filter = this.advancedDataGridView_Quali.FilterString;

        }

        // Staff ID Text Box ******************************

        private void StaffIDTextBox_Click(object sender, EventArgs e)
        {
            if (StaffIDTextBox.Text == "Staff ID")
            {
                StaffIDTextBox.Text = "";
            }
            staffid_global = StaffIDTextBox.Text.ToString();
        }

        private void StaffIDTextBox_Leave(object sender, EventArgs e)
        {
            if (StaffIDTextBox.Text == "")
            {
                StaffIDTextBox.Text = "Staff ID";
            }
            staffid_global = StaffIDTextBox.Text.ToString();
        }

        private void StaffIDTextBox_TextChanged(object sender, EventArgs e)
        {
            staffid_global = StaffIDTextBox.Text.ToString();
            if (advancedDataGridView1.DataSource != null && staffid_global != "Staff ID")
            {
                string filter = "";
                filter += "[" + advancedDataGridView1.Columns["Staff ID"].HeaderText.ToString() + "]" + " LIKE '%" + staffid_global + "%' ";

                if (fullname_global != "Full Name")
                {
                    filter += "AND ";
                    filter += "[" + advancedDataGridView1.Columns["Full Name"].HeaderText.ToString() + "]" + " LIKE '%" + fullname_global + "%' ";
                }

                if (department_global != "Department")
                {
                    filter += "AND ";
                    filter += advancedDataGridView1.Columns["Department"].HeaderText.ToString() + " LIKE '%" + department_global + "%' ";
                }

                if (sta_global != "Station")
                {
                    filter += "AND ";
                    filter += advancedDataGridView1.Columns["STA"].HeaderText.ToString() + " LIKE '%" + sta_global + "%' ";
                }

                if (status_global == "Transfered" || status_global == "Working" || status_global == "Quit")
                {
                    filter += "AND ";
                    filter += advancedDataGridView1.Columns["Status"].HeaderText.ToString() + " LIKE '%" + status_global + "%' ";
                }

                /*if (authno_global != "Auth No")
                {
                    filter += "And ";
                    filter += "[" + advancedDataGridView1.Columns["Auth No"].HeaderText.ToString() + "]" + " LIKE '%" + authno_global + "%' ";
                }*/

                if (status_global == "All")
                {
                    filter += "AND (";
                    filter += advancedDataGridView1.Columns["Status"].HeaderText.ToString() + " LIKE '%" + "Transfered" + "%' ";
                    filter += "OR ";
                    filter += advancedDataGridView1.Columns["Status"].HeaderText.ToString() + " LIKE '%" + "Working" + "%' ";
                    filter += "OR ";
                    filter += advancedDataGridView1.Columns["Status"].HeaderText.ToString() + " LIKE '%" + "Quit" + "%') ";
                }

                bindingSource1.Filter = filter;
                advancedDataGridView1.DataSource = bindingSource1;
                label1.Text = string.Format("Total rows: {0}", this.bindingSource1.List.Count);
            }
        }

        private void StaffIDTextBox_Enter(object sender, EventArgs e)
        {
            staffid_global = StaffIDTextBox.Text.ToString();
        }

        private void StaffIDTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //SearchButton.PerformClick();
            }
        }

        // Full Name Text Box *****************************************

        private void FullNameTextBox_Click(object sender, EventArgs e)
        {
            if (FullNameTextBox.Text == "Full Name")
            {
                FullNameTextBox.Text = "";
            }
            fullname_global = FullNameTextBox.Text.ToString();
        }

        private void FullNameTextBox_Leave(object sender, EventArgs e)
        {
            if (FullNameTextBox.Text == "")
            {
                FullNameTextBox.Text = "Full Name";
            }
            fullname_global = FullNameTextBox.Text.ToString();
        }

        private void FullNameTextBox_TextChanged(object sender, EventArgs e)
        {
            fullname_global = FullNameTextBox.Text.ToString();
            if (advancedDataGridView1.DataSource != null && fullname_global != "Full Name")
            {
                string filter = "";
                filter += "[" + advancedDataGridView1.Columns["Full Name"].HeaderText.ToString() + "]" + " LIKE '%" + fullname_global + "%' ";

                if (staffid_global != "Staff ID")
                {
                    filter += "AND ";
                    filter += "[" + advancedDataGridView1.Columns["Staff ID"].HeaderText.ToString() + "]" + " LIKE '%" + staffid_global + "%' ";
                }

                if (department_global != "Department")
                {
                    filter += "AND ";
                    filter += advancedDataGridView1.Columns["Department"].HeaderText.ToString() + " LIKE '%" + department_global + "%' ";
                }

                if (sta_global != "Station")
                {
                    filter += "AND ";
                    filter += advancedDataGridView1.Columns["STA"].HeaderText.ToString() + " LIKE '%" + sta_global + "%' ";
                }
                
                if (status_global == "Transfered" || status_global == "Working" || status_global == "Quit")
                {
                    filter += "AND ";
                    filter += advancedDataGridView1.Columns["Status"].HeaderText.ToString() + " LIKE '%" + status_global + "%' ";
                }

                /*if (authno_global != "Auth No")
                {
                    filter += "And ";
                    filter += "[" + advancedDataGridView1.Columns["Auth No"].HeaderText.ToString() + "]" + " LIKE '%" + authno_global + "%' ";
                }*/

                if (status_global == "All")
                {
                    filter += "AND (";
                    filter += advancedDataGridView1.Columns["Status"].HeaderText.ToString() + " LIKE '%" + "Transfered" + "%' ";
                    filter += "OR "; 
                    filter += advancedDataGridView1.Columns["Status"].HeaderText.ToString() + " LIKE '%" + "Working" + "%' ";
                    filter += "OR ";
                    filter += advancedDataGridView1.Columns["Status"].HeaderText.ToString() + " LIKE '%" + "Quit" + "%') ";
                }
                
                bindingSource1.Filter = filter;
                advancedDataGridView1.DataSource = bindingSource1;
                label1.Text = string.Format("Total rows: {0}", this.bindingSource1.List.Count);
            }

        }

        private void FullNameTextBox_Enter(object sender, EventArgs e)
        {
            fullname_global = FullNameTextBox.Text.ToString();
        }

        private void FullNameTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //SearchButton.PerformClick();
            }
        }


        

        // Department Text Box ******************************

        private void DepartmentTextBox_Click(object sender, EventArgs e)
        {
            if (DepartmentTextBox.Text == "Department")
            {
                DepartmentTextBox.Text = "";
            }
            department_global = DepartmentTextBox.Text.ToString();
        }

        private void DepartmentTextBox_Leave(object sender, EventArgs e)
        {
            if (DepartmentTextBox.Text == "")
            {
                DepartmentTextBox.Text = "Department";
            }
            department_global = DepartmentTextBox.Text.ToString();
        }

        private void DepartmentTextBox_TextChanged(object sender, EventArgs e)
        {
            department_global = DepartmentTextBox.Text.ToString();
            if (advancedDataGridView1.DataSource != null && department_global != "Department")
            {
                string filter = "";
                filter += advancedDataGridView1.Columns["Department"].HeaderText.ToString() + " LIKE '%" + department_global + "%' ";

                if (fullname_global != "Full Name")
                {
                    filter += "AND ";
                    filter += "[" + advancedDataGridView1.Columns["Full Name"].HeaderText.ToString() + "]" + " LIKE '%" + fullname_global + "%' ";
                }

                if (staffid_global != "Staff ID")
                {
                    filter += "AND ";
                    filter += "[" + advancedDataGridView1.Columns["Staff ID"].HeaderText.ToString() + "]" + " LIKE '%" + staffid_global + "%' ";
                }

                if (sta_global != "Station")
                {
                    filter += "AND ";
                    filter += advancedDataGridView1.Columns["STA"].HeaderText.ToString() + " LIKE '%" + sta_global + "%' ";
                }

                if (status_global == "Transfered" || status_global == "Working" || status_global == "Quit")
                {
                    filter += "AND ";
                    filter += advancedDataGridView1.Columns["Status"].HeaderText.ToString() + " LIKE '%" + status_global + "%' ";
                }

                /*if (authno_global != "Auth No")
                {
                    filter += "And ";
                    filter += "[" + advancedDataGridView1.Columns["Auth No"].HeaderText.ToString() + "]" + " LIKE '%" + authno_global + "%' ";
                }*/

                if (status_global == "All")
                {
                    filter += "AND (";
                    filter += advancedDataGridView1.Columns["Status"].HeaderText.ToString() + " LIKE '%" + "Transfered" + "%' ";
                    filter += "OR "; 
                    filter += advancedDataGridView1.Columns["Status"].HeaderText.ToString() + " LIKE '%" + "Working" + "%' ";
                    filter += "OR ";
                    filter += advancedDataGridView1.Columns["Status"].HeaderText.ToString() + " LIKE '%" + "Quit" + "%') ";
                }
                
                bindingSource1.Filter = filter;
                advancedDataGridView1.DataSource = bindingSource1;
                label1.Text = string.Format("Total rows: {0}", this.bindingSource1.List.Count);
            }
        }

        private void DepartmentTextBox_Enter(object sender, EventArgs e)
        {
            department_global = DepartmentTextBox.Text.ToString();
        }

        private void DepartmentTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //SearchButton.PerformClick();
            }
        }

        // Station Text Box ******************************

        private void STATextBox_Click(object sender, EventArgs e)
        {
            if (STATextBox.Text == "Station")
            {
                STATextBox.Text = "";
            }
            sta_global = STATextBox.Text.ToString();
        }

        private void STATextBox_Leave(object sender, EventArgs e)
        {
            if (STATextBox.Text == "")
            {
                STATextBox.Text = "Station";
            }
            sta_global = STATextBox.Text.ToString();
        }

        private void STATextBox_TextChanged(object sender, EventArgs e)
        {
            sta_global = STATextBox.Text.ToString();
            if (advancedDataGridView1.DataSource != null && sta_global != "Station")
            {
                string filter = "";
                filter += advancedDataGridView1.Columns["STA"].HeaderText.ToString() + " LIKE '%" + sta_global + "%' ";

                if (fullname_global != "Full Name")
                {
                    filter += "AND ";
                    filter += "[" + advancedDataGridView1.Columns["Full Name"].HeaderText.ToString() + "]" + " LIKE '%" + fullname_global + "%' ";
                }

                if (department_global != "Department")
                {
                    filter += "AND ";
                    filter += advancedDataGridView1.Columns["Department"].HeaderText.ToString() + " LIKE '%" + department_global + "%' ";
                }

                if (staffid_global != "Staff ID")
                {
                    filter += "AND ";
                    filter += "[" + advancedDataGridView1.Columns["Staff ID"].HeaderText.ToString() + "]" + " LIKE '%" + staffid_global + "%' ";
                }

                if (status_global == "Transfered" || status_global == "Working" || status_global == "Quit")
                {
                    filter += "AND ";
                    filter += advancedDataGridView1.Columns["Status"].HeaderText.ToString() + " LIKE '%" + status_global + "%' ";
                }

                /*if (authno_global != "Auth No")
                {
                    filter += "And ";
                    filter += "[" + advancedDataGridView1.Columns["Auth No"].HeaderText.ToString() + "]" + " LIKE '%" + authno_global + "%' ";
                }*/

                if (status_global == "All")
                {
                    filter += "AND (";
                    filter += advancedDataGridView1.Columns["Status"].HeaderText.ToString() + " LIKE '%" + "Transfered" + "%' ";
                    filter += "OR ";
                    filter += advancedDataGridView1.Columns["Status"].HeaderText.ToString() + " LIKE '%" + "Working" + "%' ";
                    filter += "OR ";
                    filter += advancedDataGridView1.Columns["Status"].HeaderText.ToString() + " LIKE '%" + "Quit" + "%') ";
                }

                bindingSource1.Filter = filter;
                advancedDataGridView1.DataSource = bindingSource1;
                label1.Text = string.Format("Total rows: {0}", this.bindingSource1.List.Count);
            }
        }

        private void STATextBox_Enter(object sender, EventArgs e)
        {
            sta_global = STATextBox.Text.ToString();
        }

        private void STATextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //SearchButton.PerformClick();
            }
        }


        // Status ComboBox ////////////////////////////////////////////

        private void StatusComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            status_global = StatusComboBox.Text;
            if (advancedDataGridView1.DataSource != null)
            {
                string filter = "";
                if (status_global == "Transfered" || status_global == "Working" || status_global == "Quit")
                {
                    filter += advancedDataGridView1.Columns["Status"].HeaderText.ToString() + " LIKE '%" + status_global + "%' ";

                    if (staffid_global != "Staff ID")
                    {
                        filter += "AND ";
                        filter += "[" + advancedDataGridView1.Columns["Staff ID"].HeaderText.ToString() + "]" + " LIKE '%" + staffid_global + "%' ";
                    }
                    if (fullname_global != "Full Name")
                    {
                        filter += "AND ";
                        filter += "[" + advancedDataGridView1.Columns["Full Name"].HeaderText.ToString() + "]" + " LIKE '%" + fullname_global + "%' ";
                    }

                    if (department_global != "Department")
                    {
                        filter += "AND ";
                        filter += advancedDataGridView1.Columns["Department"].HeaderText.ToString() + " LIKE '%" + department_global + "%' ";
                    }


                    if (sta_global != "Station")
                    {
                        filter += "AND ";
                        filter += advancedDataGridView1.Columns["STA"].HeaderText.ToString() + " LIKE '%" + sta_global + "%' ";
                    }

                    /*if (authno_global != "Auth No")
                    {
                        filter += "And ";
                        filter += "[" + advancedDataGridView1.Columns["Auth No"].HeaderText.ToString() + "]" + " LIKE '%" + authno_global + "%' ";
                    }*/

                    bindingSource1.Filter = filter;
                    advancedDataGridView1.DataSource = bindingSource1;
                    label1.Text = string.Format("Total rows: {0}", this.bindingSource1.List.Count);
                }
                else
                {
                    filter += " (" + advancedDataGridView1.Columns["Status"].HeaderText.ToString() + " LIKE '%" + "Transfered" + "%' ";
                    filter += "OR ";
                    filter += advancedDataGridView1.Columns["Status"].HeaderText.ToString() + " LIKE '%" + "Working" + "%' ";
                    filter += "OR ";
                    filter += advancedDataGridView1.Columns["Status"].HeaderText.ToString() + " LIKE '%" + "Quit" + "%') ";

                    if (staffid_global != "Staff ID")
                    {
                        filter += "AND ";
                        filter += "[" + advancedDataGridView1.Columns["Staff ID"].HeaderText.ToString() + "]" + " LIKE '%" + staffid_global + "%' ";
                    }
                    if (fullname_global != "Full Name")
                    {
                        filter += "AND ";
                        filter += "[" + advancedDataGridView1.Columns["Full Name"].HeaderText.ToString() + "]" + " LIKE '%" + fullname_global + "%' ";
                    }

                    if (department_global != "Department")
                    {
                        filter += "AND ";
                        filter += advancedDataGridView1.Columns["Department"].HeaderText.ToString() + " LIKE '%" + department_global + "%' ";
                    }


                    if (sta_global != "Station")
                    {
                        filter += "AND ";
                        filter += advancedDataGridView1.Columns["STA"].HeaderText.ToString() + " LIKE '%" + sta_global + "%' ";
                    }


                    /*if (authno_global != "Auth No")
                    {
                        filter += "And ";
                        filter += "[" + advancedDataGridView1.Columns["Auth No"].HeaderText.ToString() + "]" + " LIKE '%" + authno_global + "%' ";
                    }*/

                    bindingSource1.Filter = filter;
                    advancedDataGridView1.DataSource = bindingSource1;
                    label1.Text = string.Format("Total rows: {0}", this.bindingSource1.List.Count);
                }
            }
        }

        // Fullname Check (returns "Staff ID" if TRUE) ******************************

        string CheckFullName(string s)
        {
            string s0 = @"select [Staff ID] from [STAFF] where [Full Name] = N'" + s + "'";
            if (GetData(s0).Tables[0].Rows.Count == 1)
            {
                return GetData(s0).Tables[0].Rows[0][0].ToString();
            }
            else
            {
                return "";
            }
        }

        // Staff ID Check (returns "Staff ID" if TRUE) ******************************

        string CheckStaffID(string s)
        {
            string s0 = @"select [Staff ID] from [STAFF] where [Staff ID] = '" + s + "';";
            if (GetData(s0).Tables[0].Rows.Count > 0)
            {
                return s;
            }
            else
            {
                return "";
            }
        }

        // Reset Overview Display ******************************
        private void ClearOverviewData()
        {
            pictureBox1.Image = null;
            FullNameTagTextBox.Text = "";
            StaffIDTagTextBox.Text = "";
            DoBTagTextBox.Text = "";
            DoOTagTextBox.Text = "";
            PhoneTagTextBox.Text = "";
            EmailTagTextBox.Text = "";
            StatusTagTextBox.Text = "";
            DepartmentTagTextBox.Text = "";
            PositionTagTextBox.Text = "";
            STATagTextBox.Text = "";
            TeamTagTextBox.Text = "";
            LicenceNoTagTextBox.Text = "";
            AuthoNoTagTextBox.Text = "";
            StampTagTextBox.Text = "";
            DoQuitTagTextBox.Text = "";
            GradeTagTextBox.Text = "";
            advancedDataGridView_Autho.Columns.Clear();
            advancedDataGridView_Licence.Columns.Clear();
            advancedDataGridView_Stamp.Columns.Clear();
            advancedDataGridView_Quali.Columns.Clear();
        }

        // Show Overview Searched Data ******************************
        private void ShowOverviewData()
        {
            ClearOverviewData();
            // String s1 for Staff general info ******************************
            string s1;
            string root = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

            string temp1 = Path.Combine(root, @"sungroup.com.vn\SQD AMO - Documents\AMOEM\Employee Portrait\");
            string temp2 = Path.Combine(root, @"sungroup.com.vn\SQD AMO - Documents\AMOEM\Employee Portrait\");
            string temp3 = @"D:\SPA Onedrive\sungroup.com.vn\SQA-AMO - Documents\AMOEM\Employee Portrait\";


            s1 = @"select * from [STAFF] where [Staff ID] = '" + staffid_global + "'";
            if (GetData(s1).Tables[0].Rows.Count > 0)
            {
                if (GetData(s1).Tables[0].Rows[0]["Portrait"].ToString() != "")
                {
                    if (File.Exists(temp1 + GetData(s1).Tables[0].Rows[0]["Portrait"].ToString()))
                    {
                        Image img = Image.FromFile(temp1 + GetData(s1).Tables[0].Rows[0]["Portrait"].ToString());
                        //img = ResizeImage(img, 80, 120);
                        pictureBox1.Image = img;
                        portrait_form = temp1 + GetData(s1).Tables[0].Rows[0]["Portrait"].ToString();
                    }
                    else if (File.Exists(temp2 + GetData(s1).Tables[0].Rows[0]["Portrait"].ToString()))
                    {
                        Image img = Image.FromFile(temp2 + GetData(s1).Tables[0].Rows[0]["Portrait"].ToString());
                        //img = ResizeImage(img, 80, 120);
                        pictureBox1.Image = img;
                        portrait_form = temp2 + GetData(s1).Tables[0].Rows[0]["Portrait"].ToString();
                    }
                    else if (File.Exists(temp3 + GetData(s1).Tables[0].Rows[0]["Portrait"].ToString()))
                    {
                        Image img = Image.FromFile(temp3 + GetData(s1).Tables[0].Rows[0]["Portrait"].ToString());
                        //img = ResizeImage(img, 80, 120);
                        pictureBox1.Image = img;
                        portrait_form = temp3 + GetData(s1).Tables[0].Rows[0]["Portrait"].ToString();
                    }
                    else
                    {
                        pictureBox1.Image = null;
                        portrait_form = "";
                    }
                }
                else
                {
                    pictureBox1.Image = null;
                    portrait_form = "";
                }

                FullNameTagTextBox.Text = GetData(s1).Tables[0].Rows[0]["Full Name"].ToString();
                StaffIDTagTextBox.Text = GetData(s1).Tables[0].Rows[0]["Staff ID"].ToString();
                DoBTagTextBox.Text = string.Format("{0:dd/MMM/yyyy}", GetData(s1).Tables[0].Rows[0]["DoB"]);
                DoOTagTextBox.Text = string.Format("{0:dd/MMM/yyyy}", GetData(s1).Tables[0].Rows[0]["Onboard"]);
                PhoneTagTextBox.Text = GetData(s1).Tables[0].Rows[0]["Phone"].ToString();
                EmailTagTextBox.Text = GetData(s1).Tables[0].Rows[0]["Email"].ToString();
                StatusTagTextBox.Text = GetData(s1).Tables[0].Rows[0]["Status"].ToString();
                DepartmentTagTextBox.Text = GetData(s1).Tables[0].Rows[0]["Department"].ToString();
                PositionTagTextBox.Text = GetData(s1).Tables[0].Rows[0]["Position"].ToString();
                STATagTextBox.Text = GetData(s1).Tables[0].Rows[0]["STA"].ToString();
                TeamTagTextBox.Text = GetData(s1).Tables[0].Rows[0]["Team"].ToString();
                DoQuitTagTextBox.Text = string.Format("{0:dd/MMM/yyyy}", GetData(s1).Tables[0].Rows[0]["Outboard"]);
                GradeTagTextBox.Text = GetData(s1).Tables[0].Rows[0]["Grade"].ToString();
                //ShowTrainingData();
                //ShowQualiData();
            }
            else
            {
                ClearOverviewData();
            }
            

            // String s2 for Licence ******************************
            string s2;
            s2 = @"select * from [LICENCE] where [Staff ID] = '" + staffid_global + "' and [Remark] = 'Current';";
            if (GetData(s2).Tables[0].Rows.Count > 0)
            {
                LicenceNoTagTextBox.Text = GetData(s2).Tables[0].Rows[0]["Licence No"].ToString();
                //ShowLicenceData();
            }
            else
            {
                LicenceNoTagTextBox.Text = "";
                advancedDataGridView_Licence.Columns.Clear();
            }

            // String s3 for Authorization ******************************
            string s3;
            s3 = @"select * from [AUTHORIZATION] where [Staff ID] = '" + staffid_global + "' and [Status] = 'Valid';";
            if (GetData(s3).Tables[0].Rows.Count > 0)
            {
                AuthoNoTagTextBox.Text = GetData(s3).Tables[0].Rows[0]["Auth No"].ToString();
                //ShowAuthoData();
            }
            else
            {
                AuthoNoTagTextBox.Text = "";
                advancedDataGridView_Autho.Columns.Clear();
            }

            // String s4 for Auth First Issue ******************************
            string s4;
            s4 = @"select * from [STAMP] where [Staff ID] = '" + staffid_global + "' order by [Issue] ASC";
            if (GetData(s4).Tables[0].Rows.Count > 0)
            {
                StampTagTextBox.Text = string.Format("{0:dd/MMM/yyyy}",GetData(s4).Tables[0].Rows[0]["Issue"]);
                //ShowStampData();
            }
            else
            {
                StampTagTextBox.Text = "";
                advancedDataGridView_Stamp.Columns.Clear();           
            }

            int current_tab = tabControl1.SelectedIndex;
            if (current_tab == 0) 
            ShowAuthoData();
            if (current_tab == 1)
                ShowQualifiedJobData();
            if (current_tab == 2)
            ShowLicenceData();
            if (current_tab == 3)
            ShowStampData();
            if (current_tab == 4)
            ShowQualiData();
            if (current_tab == 5)
                ShowHistory();
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {

            if (((FullNameTextBox.Text == "") || (FullNameTextBox.Text == "Full Name"))
                && ((StaffIDTextBox.Text == "") || (StaffIDTextBox.Text == "Staff ID")))
            {
                ClearOverviewData();
            }
            else if (((FullNameTextBox.Text != "") && (FullNameTextBox.Text != "Full Name"))
                    && ((StaffIDTextBox.Text == "") || (StaffIDTextBox.Text == "Staff ID")))
            {
                if (CheckFullName(fullname_global) != "")
                {
                    staffid_global = CheckFullName(fullname_global);
                    ShowOverviewData();
                }
                else
                {
                    ClearOverviewData();
                }

            }
            else if (((FullNameTextBox.Text == "") || (FullNameTextBox.Text == "Full Name"))
                && ((StaffIDTextBox.Text != "") && (StaffIDTextBox.Text != "Staff ID")))
            {
                if (CheckStaffID(staffid_global) != "")
                {
                    ShowOverviewData();
                }
                else
                {
                    ClearOverviewData();
                }

            }
            else
            {
                if ((CheckFullName(fullname_global) != "") && (CheckFullName(fullname_global) != "Full Name")
                    && (CheckStaffID(staffid_global) != "") && (CheckStaffID(staffid_global) != "Staff ID")
                    && (CheckFullName(fullname_global) == staffid_global))
                {
                    ShowOverviewData();
                }
                else
                {
                    ClearOverviewData();
                }
            }
        }

        private void advancedDataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (advancedDataGridView1.Rows.Count > 0)
            {
                int row = advancedDataGridView1.CurrentCell.RowIndex;
                staffid_global = advancedDataGridView1.Rows[row].Cells["Staff ID"].Value.ToString();
                fullname_global = advancedDataGridView1.Rows[row].Cells["Full Name"].Value.ToString();

                System.Data.DataTable dt = GetData(@"select * from [Staff] where [Staff ID] = '" + staffid_global + "'").Tables[0];

                staffid_form = dt.Rows[0]["Staff ID"].ToString();
                fullname_form = dt.Rows[0]["Full Name"].ToString();
                position_form = dt.Rows[0]["Position"].ToString();
                dob_form = string.Format("{0:dd/MMM/yyyy}", dt.Rows[0]["DoB"]);
                onboard_form = string.Format("{0:dd/MMM/yyyy}", dt.Rows[0]["Onboard"]);
                phone_form = dt.Rows[0]["Phone"].ToString();
                email_form = dt.Rows[0]["Email"].ToString();
                department_form = dt.Rows[0]["Department"].ToString();
                team_form = dt.Rows[0]["Team"].ToString();
                sta_form = dt.Rows[0]["STA"].ToString();
                portrait_form = dt.Rows[0]["portrait"].ToString();
                outboard_form = string.Format("{0:dd/MMM/yyyy}", dt.Rows[0]["Outboard"]);
                grade_form = dt.Rows[0]["Grade"].ToString();

                StaffIDGlobal.StaffIDGlobalString = staffid_global;
                FullNameGlobal.FullNameGlobalString = fullname_global;
                ShowOverviewData();
                staffid_global = "";
                fullname_global = "";
                department_global = "";
                sta_global = "";
                status_global = "";
                authno_global = "";
            }

        }

        private void TrainingButton_Click(object sender, EventArgs e)
        {
            ReviewStaffTrainingForm f = new ReviewStaffTrainingForm();
            f.Text = @"Staff " + StaffIDGlobal.StaffIDGlobalString + " " + FullNameGlobal.FullNameGlobalString + " Training";
            f.Show();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int current_tab = tabControl1.SelectedIndex;
            if (current_tab == 0)
                ShowAuthoData();
            if (current_tab == 1)
                ShowQualifiedJobData(); 
            if (current_tab == 2)
                ShowLicenceData();
            if (current_tab == 3)
                ShowStampData();
            if (current_tab == 4)
                ShowQualiData();
            if (current_tab == 5)
                ShowHistory();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (staffid_form != "")
            {
                //OBJECT OF MISSING "NULL VALUE"

                Object oMissing = System.Reflection.Missing.Value;
                string root = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

                string path2 = Path.Combine(root, @"sungroup.com.vn\SQD AMO - Documents\AMOEM\Template file\EMPLOYEE-SUN SUMMARY.dotx");
                string path3 = @"C:\Users\quyki\sungroup.com.vn\SQD AMO - Documents\AMOEM\Template file\EMPLOYEE-SUN SUMMARY.dotx";

                object oTemplatePath;

                if (File.Exists(path2))
                {
                    oTemplatePath = path2;
                }
                else if (File.Exists(path3))
                {
                    oTemplatePath = path3;
                }
                else
                {
                    MessageBox.Show("Cannot find the Template");
                    return;
                }




                Microsoft.Office.Interop.Word.Application wordApp = new Microsoft.Office.Interop.Word.Application();

                Document wordDoc = new Document();

                wordDoc = wordApp.Documents.Add(ref oTemplatePath, ref oMissing, ref oMissing, ref oMissing);


                // Table1 to String////////////////////////////////
                System.Data.DataTable dt1 = new System.Data.DataTable();
                dt1 = GetData("select [Company]" +
                    ", [Job position]" +
                    ", FORMAT ([From], 'dd-MMM-yyyy')" +
                    ", FORMAT ([To], 'dd-MMM-yyyy') from [Employment History] where [Staff ID] = '" + staffid_form + "'").Tables[0];

                string s1 = string.Join(Environment.NewLine,
                    dt1.Rows.OfType<DataRow>().Select(x => string.Join(";", x.ItemArray)));
                s1 = s1.Replace(" 12:00:00 AM", "");


                // Table2 to String////////////////////////////////
                System.Data.DataTable dt2 = new System.Data.DataTable();
                dt2 = GetData("select [Licence No]" +
                    ", [Aircraft/Engine Type]" +
                    ", [Cat]" +
                    ", [Issue]" +
                    ", FORMAT ([Expiry], 'dd-MMM-yyyy') from [LICENCE] where [Staff ID] = '" + staffid_form + "' and [Remark] = 'Current'").Tables[0];

                string s2 = string.Join(Environment.NewLine,
                    dt2.Rows.OfType<DataRow>().Select(x => string.Join(";", x.ItemArray)));
                s2 = s2.Replace(" 12:00:00 AM", "");

                // Table3 to String////////////////////////////////

                System.Data.DataTable dt3 = new System.Data.DataTable();
                dt3 = GetData(@"select [Auth No], [Aircraft/Engine Type], [Cat], [Scope], FORMAT ((select Min([STAMP].[Issue]) from STAMP where [Staff ID] = '" + staffid_form + @"'), 'dd-MMM-yyyy'), 
                     FORMAT ([Expiry], 'dd-MMM-yyyy')   
                        from[AUTHORIZATION]
                        where[Staff ID] = '" + staffid_form + "' and [Status] = 'Valid'").Tables[0];
                string s3 = string.Join(Environment.NewLine,
                    dt3.Rows.OfType<DataRow>().Select(x => string.Join(";", x.ItemArray)));
                s3 = s3.Replace(" 12:00:00 AM", "");




                //Table 4 to String////////////////////////////////
                System.Data.DataTable dt4 = new System.Data.DataTable();
                dt4= GetData("select [Job Position]" +
                    ", [Ref No]" +
                    ", [Aircraft/Engine Type]" +
                  ", [Detail Of Approved Function]"+
                    ", [Issue]" +
                    ", FORMAT ([Expiry], 'dd-MMM-yyyy') from [QUALIFIED JOB] where [Staff ID] = '" + staffid_form + "' and [Status] ='Valid'").Tables[0];

                string s4 = string.Join(Environment.NewLine,
                    dt4.Rows.OfType<DataRow>().Select(x => string.Join(";", x.ItemArray)));
                s4= s4.Replace(" 12:00:00 AM", "");

                //Table 5 training///

                System.Data.DataTable dt5 = new System.Data.DataTable();
                dt5 = GetData(@"SELECT ROW_NUMBER() OVER (ORDER BY [End]) AS rn, [Course Name],
                        FORMAT ([Start], 'dd-MMM-yyyy'), FORMAT ([End], 'dd-MMM-yyyy'), [Location], [Record], [status]
                        FROM TRAINING join COURSE on TRAINING.[Course ID] = COURSE.[Course ID]
                        WHERE[Staff ID] = '" + staffid_form + "' order by[End] ASC").Tables[0];

                string s5 = string.Join(Environment.NewLine,
                    dt5.Rows.OfType<DataRow>().Select(x => string.Join(";", x.ItemArray)));
                s5 = s5.Replace(" 12:00:00 AM", "");

                foreach (Field myMergeField in wordDoc.Fields)
                {
                    Range rngFieldCode = myMergeField.Code;

                    String fieldText = rngFieldCode.Text;

                    // ONLY GETTING THE MAILMERGE FIELDS

                    if (fieldText.StartsWith(" MERGEFIELD"))
                    {

                        // THE TEXT COMES IN THE FORMAT OF

                        // MERGEFIELD  MyFieldName  \\* MERGEFORMAT

                        // THIS HAS TO BE EDITED TO GET ONLY THE FIELDNAME "MyFieldName"

                        Int32 endMerge = fieldText.IndexOf("\\");

                        Int32 fieldNameLength = fieldText.Length - endMerge;

                        String fieldName = fieldText.Substring(11, endMerge - 11);

                        // GIVES THE FIELDNAMES AS THE USER HAD ENTERED IN .dot FILE

                        fieldName = fieldName.Trim();

                        // **** FIELD REPLACEMENT IMPLEMENTATION GOES HERE ****//

                        // THE PROGRAMMER CAN HAVE HIS OWN IMPLEMENTATIONS HERE

                        if (fieldName == "fullname")
                        {
                            myMergeField.Select();
                            if (fullname_form != "")
                            {
                                wordApp.Selection.Range.Font.Bold = 1;
                                wordApp.Selection.TypeText(fullname_form);
                            }
                            else
                            {
                                wordApp.Selection.TypeText(" ");
                            }
                        }

                        if (fieldName == "staffid")
                        {
                            myMergeField.Select();
                            if (staffid_form != "")
                            {
                                wordApp.Selection.Range.Font.Bold = 1;
                                wordApp.Selection.TypeText(staffid_form);
                            }
                            else
                            {
                                wordApp.Selection.TypeText(" ");
                            }
                        }

                        if (fieldName == "position")
                        {
                            myMergeField.Select();
                            if (position_form != "")
                            {
                                wordApp.Selection.Range.Font.Bold = 1;
                                wordApp.Selection.TypeText(position_form);
                            }
                            else
                            {
                                wordApp.Selection.TypeText(" ");
                            }
                        }

                        if (fieldName == "dob")
                        {
                            myMergeField.Select();
                            if (dob_form != "")
                            {
                                wordApp.Selection.Range.Font.Bold = 1;
                                wordApp.Selection.TypeText(dob_form);
                            }
                            else
                            {
                                wordApp.Selection.TypeText(" ");
                            }
                        }

                        if (fieldName == "onboard")
                        {
                            myMergeField.Select();
                            if (onboard_form != "")
                            {
                                wordApp.Selection.Range.Font.Bold = 1;
                                wordApp.Selection.TypeText(onboard_form);
                            }
                            else
                            {
                                wordApp.Selection.TypeText(" ");
                            }
                        }

                        if (fieldName == "outboard")
                        {
                            myMergeField.Select();
                            if (outboard_form != "")
                            {
                                wordApp.Selection.Range.Font.Bold = 1;
                                wordApp.Selection.TypeText(outboard_form);
                            }
                            else
                            {
                                wordApp.Selection.TypeText(" ");
                            }
                        }

                        if (fieldName == "phone")
                        {
                            myMergeField.Select();
                            if (phone_form != "")
                            {
                                wordApp.Selection.Range.Font.Bold = 1;
                                wordApp.Selection.TypeText(phone_form);
                            }
                            else
                            {
                                wordApp.Selection.TypeText(" ");
                            }
                        }

                        if (fieldName == "email")
                        {
                            myMergeField.Select();
                            if (email_form != "")
                            {
                                wordApp.Selection.Range.Font.Bold = 1;
                                wordApp.Selection.TypeText(email_form);
                            }
                            else
                            {
                                wordApp.Selection.TypeText(" ");
                            }
                        }

                        if (fieldName == "department")
                        {
                            myMergeField.Select();
                            if (department_form != "")
                            {
                                wordApp.Selection.Range.Font.Bold = 1;
                                wordApp.Selection.TypeText(department_form);
                            }
                            else
                            {
                                wordApp.Selection.TypeText(" ");
                            }
                        }

                        if (fieldName == "team")
                        {
                            myMergeField.Select();
                            if (team_form != "")
                            {
                                wordApp.Selection.Range.Font.Bold = 1;
                                wordApp.Selection.TypeText(team_form);
                            }
                            else
                            {
                                wordApp.Selection.TypeText(" ");
                            }
                        }

                        if (fieldName == "station")
                        {
                            myMergeField.Select();
                            if (sta_form != "")
                            {
                                wordApp.Selection.Range.Font.Bold = 1;
                                wordApp.Selection.TypeText(sta_form);
                            }
                            else
                            {
                                wordApp.Selection.TypeText(" ");
                            }
                        }
                        if (fieldName == "today")
                        {
                            myMergeField.Select();
                            wordApp.Selection.Range.Font.Bold = 1;
                            wordApp.Selection.TypeText(DateTime.Now.ToString("dd/MMM/yyyy H:mm:ss" + " UTC" + "zzz"));
                        }

                    }

                }
                if (portrait_form != "")
                {
                    var shape = wordDoc.Bookmarks["portrait"].Range.InlineShapes.AddPicture(portrait_form, false, true);
                    shape.Width = 80;
                    shape.Height = 120;
                }


                // Color for deader ////////////////////
                Color c1 = Color.FromArgb(255, 229, 153);
                var myGreen = (Microsoft.Office.Interop.Word.WdColor)(c1.R + 0x100 * c1.G + 0x10000 * c1.B);
                Color c2 = Color.FromArgb(255, 242, 204);
                var myBlue = (Microsoft.Office.Interop.Word.WdColor)(c2.R + 0x100 * c2.G + 0x10000 * c2.B);

                // String to Table1 ////////////////////////////////
                Table tbl1 = wordDoc.Tables[2];
                Range rngTbl1 = tbl1.Range;
                if (s1 != "")
                {
                    string tableData1 = s1;

                    rngTbl1.Collapse(WdCollapseDirection.wdCollapseEnd);

                    Range rng1 = wordDoc.Content;
                    rng1.Collapse(WdCollapseDirection.wdCollapseEnd);
                    rng1.Text = tableData1;
                    Table tblExtend1 = rng1.ConvertToTable(";", ref oMissing, ref oMissing, ref oMissing, ref oMissing,
                            ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing,
                            ref oMissing, ref oMissing,
                            ref oMissing, ref oMissing);

                    tblExtend1.Range.Cut();
                    rngTbl1.PasteAppendTable();

                    //tbl2.Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;
                }
                tbl1.AutoFitBehavior(WdAutoFitBehavior.wdAutoFitFixed);
                tbl1.Rows[1].Range.Bold = 1;
                tbl1.Rows[2].Range.Bold = 1;
                tbl1.Rows[1].Range.Shading.BackgroundPatternColor = myGreen;
                tbl1.Rows[2].Range.Shading.BackgroundPatternColor = myBlue;

                // String to Table2 ////////////////////////////////
                Table tbl2 = wordDoc.Tables[3];
                Range rngTbl2 = tbl2.Range;
                if (s2 != "")
                {
                    string tableData2 = s2;

                    rngTbl2.Collapse(WdCollapseDirection.wdCollapseEnd);

                    Range rng2 = wordDoc.Content;
                    rng2.Collapse(WdCollapseDirection.wdCollapseEnd);
                    rng2.Text = tableData2;
                    Table tblExtend2 = rng2.ConvertToTable(";", ref oMissing, ref oMissing, ref oMissing, ref oMissing,
                            ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing,
                            ref oMissing, ref oMissing,
                            ref oMissing, ref oMissing);

                    tblExtend2.Range.Cut();
                    rngTbl2.PasteAppendTable();

                    //tbl2.Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;
                }
                tbl2.AutoFitBehavior(WdAutoFitBehavior.wdAutoFitFixed);
                tbl2.Rows[1].Range.Bold = 1;
                tbl2.Rows[2].Range.Bold = 1;
               tbl2.Rows[1].Range.Shading.BackgroundPatternColor = myGreen;
              tbl2.Rows[2].Range.Shading.BackgroundPatternColor = myBlue;
             
                
                // String to Table3 ////////////////////////////////
                Table tbl3 = wordDoc.Tables[4];
                Range rngTbl3 = tbl3.Range;
           
                if (s3 != "")
                {
                    string tableData3 = s3;

                    rngTbl3.Collapse(WdCollapseDirection.wdCollapseEnd);

                    Range rng3 = wordDoc.Content;
                    rng3.Collapse(WdCollapseDirection.wdCollapseEnd);
                    rng3.Text = tableData3;
                    Table tblExtend3 = rng3.ConvertToTable(";", ref oMissing, ref oMissing, ref oMissing, ref oMissing,
                            ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing,
                            ref oMissing, ref oMissing,
                            ref oMissing, ref oMissing);

                    tblExtend3.Range.Cut();
                    rngTbl3.PasteAppendTable();

                    //tbl2.Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;

                }
                tbl3.AutoFitBehavior(WdAutoFitBehavior.wdAutoFitFixed);
                tbl3.Rows[1].Range.Bold = 1;
                tbl3.Rows[2].Range.Bold = 1;
                tbl3.Rows[1].Range.Shading.BackgroundPatternColor = myGreen;
                tbl3.Rows[2].Range.Shading.BackgroundPatternColor = myBlue;
                
                
                // String to Table4 ////////////////////////////////
                Table tbl4 = wordDoc.Tables[5];
                Range rngTbl4 = tbl4.Range;
           
                if (s4 != "")
                {
                    string tableData4 = s4;

                    rngTbl4.Collapse(WdCollapseDirection.wdCollapseEnd);

                    Range rng4 = wordDoc.Content;
                    rng4.Collapse(WdCollapseDirection.wdCollapseEnd);
                    rng4.Text = tableData4;
                    Table tblExtend4 = rng4.ConvertToTable(";", ref oMissing, ref oMissing, ref oMissing, ref oMissing,
                            ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing,
                            ref oMissing, ref oMissing,
                            ref oMissing, ref oMissing);

                    tblExtend4.Range.Cut();
                    rngTbl4.PasteAppendTable();

                    //tbl3.Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;

                }
                tbl4.AutoFitBehavior(WdAutoFitBehavior.wdAutoFitFixed);
                tbl4.Rows[1].Range.Bold = 1;
                tbl4.Rows[2].Range.Bold = 1;
                tbl4.Rows[1].Range.Shading.BackgroundPatternColor = myGreen;
                tbl4.Rows[2].Range.Shading.BackgroundPatternColor = myBlue;

                // String to Table5////////////////////////////////
                Table tbl5 = wordDoc.Tables[6];
                Range rngTbl5 = tbl5.Range;
                if (s5 != "")
                {
                    string tableData5 = s5;

                    rngTbl5.Collapse(WdCollapseDirection.wdCollapseEnd);

                    Range rng5 = wordDoc.Content;
                    rng5.Collapse(WdCollapseDirection.wdCollapseEnd);
                    rng5.Text = tableData5;
                    Table tblExtend5= rng5.ConvertToTable(";", ref oMissing, ref oMissing, ref oMissing, ref oMissing,
                            ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing,
                            ref oMissing, ref oMissing,
                            ref oMissing, ref oMissing);
                    
                    tblExtend5.Range.Cut();
                    rngTbl5.PasteAppendTable();

                }
                tbl5.AutoFitBehavior(WdAutoFitBehavior.wdAutoFitFixed);
                tbl5.Rows[1].Range.Bold = 1;
                tbl5.Rows[2].Range.Bold = 1;
                tbl5.Rows[1].Range.Shading.BackgroundPatternColor = myGreen;
                tbl5.Rows[2].Range.Shading.BackgroundPatternColor = myBlue;
                //tbl4.Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;
                tbl5.Rows[2].Cells[2].Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;

                /*string AMOEM_path = @"C:\\AMOEM Documents";
                if (Directory.Exists(AMOEM_path))
                {
                    wordDoc.SaveAs(@"C:\\AMOEM Documents\" + staffid_form + ".docx");

                }
                else
                {
                    Directory.CreateDirectory("C:\\AMOEM Documents");
                    wordDoc.SaveAs(@"C:\AMOEM Documents\" + staffid_form + ".docx");

                }
                */
                wordApp.Visible = true;
                //wordApp.Application.Quit();
                //MessageBox.Show("Saved to C:\\AMOEM Documents\\");
                //System.Diagnostics.Process.Start(@"C:\AMOEM Documents\" + staffid_form + ".docx");

            }
            else 
            {
                MessageBox.Show("Select a Staff first!");
            }
        }

        private void advancedDataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (advancedDataGridView1.Rows.Count > 0)
            {
                if (e.KeyCode == Keys.Down)
                {
                    if ((advancedDataGridView1.CurrentCell.RowIndex + 1) < advancedDataGridView1.Rows.Count)
                    {
                        int row = advancedDataGridView1.CurrentCell.RowIndex + 1;
                        staffid_global = advancedDataGridView1.Rows[row].Cells["Staff ID"].Value.ToString();

                        System.Data.DataTable dt = GetData(@"select * from [Staff] where [Staff ID] = '" + staffid_global + "'").Tables[0];

                        staffid_form = dt.Rows[0]["Staff ID"].ToString();
                        fullname_form = dt.Rows[0]["Full Name"].ToString();
                        position_form = dt.Rows[0]["Position"].ToString();
                        dob_form = string.Format("{0:dd/MMM/yyyy}", dt.Rows[0]["DoB"]);
                        onboard_form = string.Format("{0:dd/MMM/yyyy}", dt.Rows[0]["Onboard"]);
                        phone_form = dt.Rows[0]["Phone"].ToString();
                        email_form = dt.Rows[0]["Email"].ToString();
                        department_form = dt.Rows[0]["Department"].ToString();
                        team_form = dt.Rows[0]["Team"].ToString();
                        sta_form = dt.Rows[0]["STA"].ToString();
                        portrait_form = dt.Rows[0]["portrait"].ToString();
                        outboard_form = string.Format("{0:dd/MMM/yyyy}", dt.Rows[0]["Outboard"]);
                        grade_form = dt.Rows[0]["Grade"].ToString();

                        StaffIDGlobal.StaffIDGlobalString = staffid_global;
                        ShowOverviewData();
                        staffid_global = "";
                    }
                }
                if (e.KeyCode == Keys.Up)
                {
                    if (advancedDataGridView1.CurrentCell.RowIndex > 0)
                    {
                        int row = advancedDataGridView1.CurrentCell.RowIndex - 1;
                        staffid_global = advancedDataGridView1.Rows[row].Cells["Staff ID"].Value.ToString();

                        System.Data.DataTable dt = GetData(@"select * from [Staff] where [Staff ID] = '" + staffid_global + "'").Tables[0];

                        staffid_form = dt.Rows[0]["Staff ID"].ToString();
                        fullname_form = dt.Rows[0]["Full Name"].ToString();
                        position_form = dt.Rows[0]["Position"].ToString();
                        dob_form = string.Format("{0:dd/MMM/yyyy}", dt.Rows[0]["DoB"]);
                        onboard_form = string.Format("{0:dd/MMM/yyyy}", dt.Rows[0]["Onboard"]);
                        phone_form = dt.Rows[0]["Phone"].ToString();
                        email_form = dt.Rows[0]["Email"].ToString();
                        department_form = dt.Rows[0]["Department"].ToString();
                        team_form = dt.Rows[0]["Team"].ToString();
                        sta_form = dt.Rows[0]["STA"].ToString();
                        portrait_form = dt.Rows[0]["portrait"].ToString();
                        outboard_form = string.Format("{0:dd/MMM/yyyy}", dt.Rows[0]["Outboard"]);
                        grade_form = dt.Rows[0]["Grade"].ToString();

                        StaffIDGlobal.StaffIDGlobalString = staffid_global;
                        ShowOverviewData();
                        staffid_global = "";
                    }
                }
            }
        }

        //Auth No TextBox
        private void AuthNoTextBox_TextChanged(object sender, EventArgs e)
        {
            /*authno_global = AuthNoTextBox.Text.ToString();
            if (advancedDataGridView1.DataSource != null && authno_global != "Auth No")
            {
                string filter = "";
                filter += "[" + advancedDataGridView1.Columns["Auth No"].HeaderText.ToString() + "]" + " LIKE '%" + authno_global + "%' ";

                if (fullname_global != "Full Name")
                {
                    filter += "AND ";
                    filter += "[" + advancedDataGridView1.Columns["Full Name"].HeaderText.ToString() + "]" + " LIKE '%" + fullname_global + "%' ";
                }

                if (department_global != "Department")
                {
                    filter += "AND ";
                    filter += advancedDataGridView1.Columns["Department"].HeaderText.ToString() + " LIKE '%" + department_global + "%' ";
                }

                if (staffid_global != "Staff ID")
                {
                    filter += "AND ";
                    filter += "[" + advancedDataGridView1.Columns["Staff ID"].HeaderText.ToString() + "]" + " LIKE '%" + staffid_global + "%' ";
                }

                if (status_global == "Transfered" || status_global == "Working" || status_global == "Quit")
                {
                    filter += "AND ";
                    filter += advancedDataGridView1.Columns["Status"].HeaderText.ToString() + " LIKE '%" + status_global + "%' ";
                }

                if (sta_global != "Station")
                {
                    filter += "AND ";
                    filter += advancedDataGridView1.Columns["STA"].HeaderText.ToString() + " LIKE '%" + sta_global + "%' ";
                }

                if (status_global == "All")
                {
                    filter += "AND (";
                    filter += advancedDataGridView1.Columns["Status"].HeaderText.ToString() + " LIKE '%" + "Transfered" + "%' ";
                    filter += "OR ";
                    filter += advancedDataGridView1.Columns["Status"].HeaderText.ToString() + " LIKE '%" + "Working" + "%' ";
                    filter += "OR ";
                    filter += advancedDataGridView1.Columns["Status"].HeaderText.ToString() + " LIKE '%" + "Quit" + "%') ";
                }

                bindingSource1.Filter = filter;
                advancedDataGridView1.DataSource = bindingSource1;
                label1.Text = string.Format("Total rows: {0}", this.bindingSource1.List.Count);
            }*/
        }

        private void AuthNoTextBox_Click(object sender, EventArgs e)
        {
            if (AuthNoTextBox.Text == "Auth No")
                AuthNoTextBox.Text = "";
            authno_global = AuthNoTextBox.Text.ToString();
        }

        private void AuthNoTextBox_Leave(object sender, EventArgs e)
        {
            if (AuthNoTextBox.Text == "")
                AuthNoTextBox.Text = "Auth No";
            authno_global = AuthNoTextBox.Text.ToString();
        }

        private void AuthNoTextBox_Enter(object sender, EventArgs e)
        {
            authno_global = AuthNoTextBox.Text.ToString();

        }

        private void AuthNoTextBox_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
