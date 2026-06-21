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
using Spire.Xls;
using DataTable = System.Data.DataTable;
using System.Reflection;
//using Microsoft.Office.Interop.Excel;

namespace AMOEM
{
    public partial class ReviewAuthForm : Form
    {
        public ReviewAuthForm()
        {
            InitializeComponent();
        }

        SqlConnection connection = new SqlConnection(ConnectionString.connectionstring);

        private void ReviewAuthForm_Load(object sender, EventArgs e)
        {
            this.Bounds = Screen.PrimaryScreen.Bounds;

            this.ActiveControl = null;
            bindingSource1.RemoveFilter();
            advancedDataGridView1.Columns.Clear();
            advancedDataGridView1.DataSource = GetData(GetAuth_query).Tables[0];
            bindingSource1.DataSource = advancedDataGridView1.DataSource;
            label1.Text = string.Format("Total rows: {0}", this.bindingSource1.List.Count);
            ItemNumber();
        }
        private string AircraftEngineType = "";
        private string Cat = "";
        private string Department = "";
        private string Station = "";
        private string Team = "";
        private string Title = "";

        private BindingSource bindingSource1 = new BindingSource();
        //DENSE_RANK() over (order by T.[Full Name]) as [Item],
        private string GetAuth_query = @"select DENSE_RANK() over (order by T.[Full Name]) as [Item],
                                            T.[Full Name],
                                            T.[Department],
                                            T.[STA],
                                            T.[Team],
                                            T.[Auth No/Ref No],
                                            T.[Aircraft/Engine Type],
                                            T.[Cat/Job Position],
                                            T.[Scope/Detail Of Approved Function],
                                            T.[Issue],
                                            T.[Expiry],
                                            T.[Type Of Issue],
                                            T.[Status],
                                            T.[Reason Of Invalid],
                                            T.[Date Of Change]
                                            from 
                                            (
	                                            select
	                                            [STAFF].[Full Name],
	                                            [STAFF].[Department],
	                                            [STAFF].[STA],
	                                            [STAFF].[Team],
	                                            [AUTHORIZATION].[Auth No] as [Auth No/Ref No],
	                                            [AUTHORIZATION].[Aircraft/Engine Type],
	                                            [AUTHORIZATION].[Cat] as [Cat/Job Position],
	                                            [AUTHORIZATION].[Scope] as [Scope/Detail Of Approved Function],
	                                            [AUTHORIZATION].[Issue],
	                                            [AUTHORIZATION].[Expiry],
	                                            [AUTHORIZATION].[Type Of Issue],
	                                            [AUTHORIZATION].[Status],
	                                            [AUTHORIZATION].[Reason Of Invalid],
	                                            [AUTHORIZATION].[Date Of Change]
	                                            from [AUTHORIZATION] join [STAFF] on [AUTHORIZATION].[Staff ID] = [STAFF].[Staff ID]
	                                            union all
	                                            select
	                                            [STAFF].[Full Name],
	                                            [STAFF].[Department],
	                                            [STAFF].[STA],
	                                            [STAFF].[Team],
	                                            [QUALIFIED JOB].[Ref No],
	                                            [QUALIFIED JOB].[Aircraft/Engine Type],
	                                            [QUALIFIED JOB].[Job Position],
	                                            [QUALIFIED JOB].[Detail Of Approved Function],
	                                            [QUALIFIED JOB].[Issue],
	                                            [QUALIFIED JOB].[Expiry],
	                                            [QUALIFIED JOB].[Type Of Issue],
	                                            [QUALIFIED JOB].[Status],
	                                            [QUALIFIED JOB].[Reason Of Invalid],
	                                            [QUALIFIED JOB].[Date Of Change]
	                                            from [QUALIFIED JOB] join [STAFF] on [QUALIFIED JOB].[Staff ID] = [STAFF].[Staff ID]
                                            ) T where T.[Status] = 'Valid' order by [Full Name]";
        private string GetJobTitle_query = @"select 
                                        DENSE_RANK() over (order by T.[Auth No/Ref No]) as [Item],
                                        T.[Staff ID],
                                        T.[Full Name],
                                        T.[Auth No/Ref No],
                                        T.[Aircraft/Engine Type],
                                        T.[Cat/Job Position],
                                        T.[Scope/Detail Of Approved Function],
                                        T.[Status]
                                        from 
                                        (
	                                        select
	                                        [STAFF].[Staff ID],
	                                        [STAFF].[Full Name],
	                                        [AUTHORIZATION].[Auth No] as [Auth No/Ref No],
	                                        [AUTHORIZATION].[Aircraft/Engine Type],
	                                        [AUTHORIZATION].[Cat] as [Cat/Job Position],
                                            [AUTHORIZATION].[Scope] as [Scope/Detail Of Approved Function],
	                                        [AUTHORIZATION].[Status]
	                                        from [AUTHORIZATION] join [STAFF] on [AUTHORIZATION].[Staff ID] = [STAFF].[Staff ID]
	                                        union all
	                                        select
	                                        [STAFF].[Staff ID],
	                                        [STAFF].[Full Name],
	                                        [QUALIFIED JOB].[Ref No],
	                                        [QUALIFIED JOB].[Aircraft/Engine Type],
	                                        [QUALIFIED JOB].[Job Position],
                                            [QUALIFIED JOB].[Detail Of Approved Function],
	                                        [QUALIFIED JOB].[Status]
	                                        from [QUALIFIED JOB] join [STAFF] on [QUALIFIED JOB].[Staff ID] = [STAFF].[Staff ID]
                                        ) T where T.[Status] = 'Valid' order by [Auth No/Ref No]";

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

        //Filter on AdvancedDataGridView Zuby ADGV ******************************        

        private void advancedDataGridView1_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource1.Sort = this.advancedDataGridView1.SortString;
            label1.Text = string.Format("Total rows: {0}", bindingSource1.List.Count);
            ItemNumber();
        }

        private void advancedDataGridView1_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource1.Filter = this.advancedDataGridView1.FilterString;
            label1.Text = string.Format("Total rows: {0}", bindingSource1.List.Count);
            ItemNumber();

        }

        private void advancedDataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (advancedDataGridView1.Rows.Count > 0)
            {
                int row = advancedDataGridView1.CurrentCell.RowIndex;

            }

        }


        private void AircraftEngineTypeComboBox_TextChanged(object sender, EventArgs e)
        {
            AircraftEngineType = AircraftEngineTypeComboBox.Text.ToString();
            if (advancedDataGridView1.DataSource != null && AircraftEngineType != null)
            {
                string filter = "";
                filter += "[" + advancedDataGridView1.Columns["Aircraft/Engine Type"].HeaderText.ToString() + "]" + " LIKE '%" + AircraftEngineType + "%' ";

                if (Cat != null)
                {
                    filter += "AND ";
                    filter += "[" + advancedDataGridView1.Columns["Cat/Job Position"].HeaderText.ToString() + "]" + " LIKE '%" + Cat + "%' ";
                }

                if (Department != null)
                {
                    filter += "AND ";
                    filter += advancedDataGridView1.Columns["Department"].HeaderText.ToString() + " LIKE '%" + Department + "%' ";
                }

                if (Station != null)
                {
                    filter += "AND ";
                    filter += advancedDataGridView1.Columns["STA"].HeaderText.ToString() + " LIKE '%" + Station + "%' ";
                }

                if (Team != null)
                {
                    filter += "AND ";
                    filter += advancedDataGridView1.Columns["Team"].HeaderText.ToString() + " LIKE '%" + Team + "%' ";
                }

                bindingSource1.Filter = filter;
                advancedDataGridView1.DataSource = bindingSource1;
                label1.Text = string.Format("Total rows: {0}", this.bindingSource1.List.Count);
                ItemNumber();

            }
        }

        private void CatComboBox_TextChanged(object sender, EventArgs e)
        {
            Cat = CatComboBox.Text.ToString();
            if (advancedDataGridView1.DataSource != null && Cat != null)
            {
                string filter = "";
                filter += "[" + advancedDataGridView1.Columns["Cat/Job Position"].HeaderText.ToString() + "]" + " LIKE '%" + Cat + "%' ";

                if (AircraftEngineType != null)
                {
                    filter += "AND ";
                    filter += "[" + advancedDataGridView1.Columns["Aircraft/Engine Type"].HeaderText.ToString() + "]" + " LIKE '%" + AircraftEngineType + "%' ";
                }

                if (Department != null)
                {
                    filter += "AND ";
                    filter += advancedDataGridView1.Columns["Department"].HeaderText.ToString() + " LIKE '%" + Department + "%' ";
                }

                if (Station != null)
                {
                    filter += "AND ";
                    filter += advancedDataGridView1.Columns["STA"].HeaderText.ToString() + " LIKE '%" + Station + "%' ";
                }

                if (Team != null)
                {
                    filter += "AND ";
                    filter += advancedDataGridView1.Columns["Team"].HeaderText.ToString() + " LIKE '%" + Team + "%' ";
                }

                bindingSource1.Filter = filter;
                advancedDataGridView1.DataSource = bindingSource1;
                label1.Text = string.Format("Total rows: {0}", this.bindingSource1.List.Count);
                ItemNumber();

            }
        }

        private void DepartmentComboBox_TextChanged(object sender, EventArgs e)
        {
            Department = DepartmentComboBox.Text.ToString();
            if (advancedDataGridView1.DataSource != null && Department != null)
            {
                string filter = "";
                filter += advancedDataGridView1.Columns["Department"].HeaderText.ToString() + " LIKE '%" + Department + "%' ";

                if (AircraftEngineType != null)
                {
                    filter += "AND ";
                    filter += "[" + advancedDataGridView1.Columns["Aircraft/Engine Type"].HeaderText.ToString() + "]" + " LIKE '%" + AircraftEngineType + "%' ";
                }

                if (Cat != null)
                {
                    filter += "AND ";
                    filter += "[" + advancedDataGridView1.Columns["Cat/Job Position"].HeaderText.ToString() + "]" + " LIKE '%" + Cat + "%' ";
                }

                if (Station != null)
                {
                    filter += "AND ";
                    filter += advancedDataGridView1.Columns["STA"].HeaderText.ToString() + " LIKE '%" + Station + "%' ";
                }

                if (Team != null)
                {
                    filter += "AND ";
                    filter += advancedDataGridView1.Columns["Team"].HeaderText.ToString() + " LIKE '%" + Team + "%' ";
                }

                bindingSource1.Filter = filter;
                advancedDataGridView1.DataSource = bindingSource1;
                label1.Text = string.Format("Total rows: {0}", this.bindingSource1.List.Count);
                ItemNumber();

            }
        }

        private void StationComboBox_TextChanged(object sender, EventArgs e)
        {
            Station = StationComboBox.Text.ToString();
            if (advancedDataGridView1.DataSource != null && Station != null)
            {
                string filter = "";
                filter += advancedDataGridView1.Columns["STA"].HeaderText.ToString() + " LIKE '%" + Station + "%' ";

                if (AircraftEngineType != null)
                {
                    filter += "AND ";
                    filter += "[" + advancedDataGridView1.Columns["Aircraft/Engine Type"].HeaderText.ToString() + "]" + " LIKE '%" + AircraftEngineType + "%' ";
                }

                if (Department != null)
                {
                    filter += "AND ";
                    filter += advancedDataGridView1.Columns["Department"].HeaderText.ToString() + " LIKE '%" + Department + "%' ";
                }

                if (Cat != null)
                {
                    filter += "AND ";
                    filter += "[" + advancedDataGridView1.Columns["Cat/Job Position"].HeaderText.ToString() + "]" + " LIKE '%" + Cat + "%' ";
                }

                if (Team != null)
                {
                    filter += "AND ";
                    filter += advancedDataGridView1.Columns["Team"].HeaderText.ToString() + " LIKE '%" + Team + "%' ";
                }

                bindingSource1.Filter = filter;
                advancedDataGridView1.DataSource = bindingSource1;
                label1.Text = string.Format("Total rows: {0}", this.bindingSource1.List.Count);
                ItemNumber();

            }
        }

        private void TeamComboBox_TextChanged(object sender, EventArgs e)
        {
            Team = TeamComboBox.Text.ToString();
            if (advancedDataGridView1.DataSource != null && Team != null)
            {
                string filter = "";
                filter += advancedDataGridView1.Columns["Team"].HeaderText.ToString() + " LIKE '%" + Team + "%' ";

                if (AircraftEngineType != null)
                {
                    filter += "AND ";
                    filter += "[" + advancedDataGridView1.Columns["Aircraft/Engine Type"].HeaderText.ToString() + "]" + " LIKE '%" + AircraftEngineType + "%' ";
                }

                if (Department != null)
                {
                    filter += "AND ";
                    filter += advancedDataGridView1.Columns["Department"].HeaderText.ToString() + " LIKE '%" + Department + "%' ";
                }

                if (Station != null)
                {
                    filter += "AND ";
                    filter += advancedDataGridView1.Columns["STA"].HeaderText.ToString() + " LIKE '%" + Station + "%' ";
                }

                if (Cat != null)
                {
                    filter += "AND ";
                    filter += "[" + advancedDataGridView1.Columns["Cat/Job Position"].HeaderText.ToString() + "]" + " LIKE '%" + Cat + "%' ";
                }

                bindingSource1.Filter = filter;
                advancedDataGridView1.DataSource = bindingSource1;
                label1.Text = string.Format("Total rows: {0}", this.bindingSource1.List.Count);
                ItemNumber();

            }
        }


        private void ReviewAuthForm_Click(object sender, EventArgs e)
        {
            //bindingSource1.RemoveFilter();
        }

        private void copyAlltoClipboard()
        {
            advancedDataGridView1.SelectAll();
            DataObject dataObj = advancedDataGridView1.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void ExportButton_Click(object sender, EventArgs e)
        {
            copyAlltoClipboard();
            Microsoft.Office.Interop.Excel.Application xlexcel;
            Microsoft.Office.Interop.Excel.Workbook xlWorkBook;
            Microsoft.Office.Interop.Excel.Worksheet xlWorkSheet;
            object misValue = System.Reflection.Missing.Value;
            xlexcel = new Microsoft.Office.Interop.Excel.Application();
            xlWorkBook = xlexcel.Workbooks.Add(misValue);
            xlWorkSheet = (Microsoft.Office.Interop.Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);
            Microsoft.Office.Interop.Excel.Range CR = (Microsoft.Office.Interop.Excel.Range)xlWorkSheet.Cells[1, 1];
            CR.Select();
            xlWorkSheet.PasteSpecial(CR, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, true);
            xlWorkSheet.Cells[1, 1].EntireRow.Font.Bold = true;
            xlWorkSheet.Columns.AutoFit();
            xlexcel.Visible = true;
        }

        private void PrintButton_Click(object sender, EventArgs e)
        {
            //OBJECT OF MISSING "NULL VALUE"

            Object oMissing = System.Reflection.Missing.Value;
            string root = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            String temp1 = "\\Bamboo Airways\\Maintenance Centre - AMO QA Team\\AMO Employees Management Application\\";
            String temp2 = "\\Bamboo Airways\\Maintenance Centre - Tài liệu\\AMO QA Team\\AMO Employees Management Application\\";
            String temp3 = "D:\\LCD - Onedrive\\Bamboo Airways\\Maintenance Centre - AMO QA Team\\AMO Employees Management Application\\";
            String name = "AUTHORIZATION_OFFICIAL2.dotx";
            Object oTemplatePath = "";

            if (File.Exists(root + temp1 + name))
            {
                oTemplatePath = root + temp1 + name;
            }
            else if (File.Exists(root + temp2 + name))
            {
                oTemplatePath = root + temp2 + name;
            }
            else if (File.Exists(temp3 + name))
            {
                oTemplatePath = temp3 + name;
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
            dt1 = GetData(GetAuth_query).Tables[0];
            string s1 = string.Join(Environment.NewLine,
                dt1.Rows.OfType<DataRow>().Select(x => string.Join(";", x.ItemArray)));
            s1 = s1.Replace(" 12:00:00 AM", "");
            int r = bindingSource1.List.Count;
            int c = 15;

            //wordApp.Visible = true;

            // Color for deader ////////////////////
            Color c1 = Color.FromArgb(197, 224, 179);
            var myGreen = (Microsoft.Office.Interop.Word.WdColor)(c1.R + 0x100 * c1.G + 0x10000 * c1.B);
            Color c2 = Color.FromArgb(222, 234, 246);
            var myBlue = (Microsoft.Office.Interop.Word.WdColor)(c2.R + 0x100 * c2.G + 0x10000 * c2.B);

            // String to Table1 ////////////////////////////////
            Table tbl1 = wordDoc.Tables[1];
            Range Tbl1Rng = tbl1.Range;
            Tbl1Rng.Collapse(WdCollapseDirection.wdCollapseEnd);

            if (s1 != "")
            {
                //string tableData1 = s1;

                Range TemplateRng = wordDoc.Content;
                TemplateRng.Collapse(WdCollapseDirection.wdCollapseEnd);
                //Table ExtendTbl = TemplateRng.Tables.Add(TemplateRng, 1, c);
                //Range ExtendTbleRng = ExtendTbl.Range;
                //ExtendTbleRng.Collapse(WdCollapseDirection.wdCollapseEnd);
                copyAlltoClipboard();
                TemplateRng.Paste();
                //rng1.Text = tableData1;
                /*Table tblExtend1 = rng1.ConvertToTable(";", ref oMissing, ref oMissing, ref oMissing, ref oMissing,
                        ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing, ref oMissing,
                        ref oMissing, ref oMissing,
                        ref oMissing, ref oMissing);*/

                Table tbl2 = wordDoc.Tables[2];
                tbl2.Columns[15].Cells.Delete();
                tbl2.Columns[14].Cells.Delete();
                tbl2.Columns[13].Cells.Delete();
                tbl2.Columns[12].Cells.Delete();
                tbl2.Columns[10].Cells.Delete();
                tbl2.Range.Cut();
                Tbl1Rng.PasteAppendTable();
            }

            tbl1.AutoFitBehavior(WdAutoFitBehavior.wdAutoFitContent);
            tbl1.Rows[2].Cells.Delete();

            tbl1.Rows[1].Range.Bold = 1;
            tbl1.Rows[2].Range.Bold = 1;
            tbl1.Rows[1].Range.Shading.BackgroundPatternColor = myGreen;
            tbl1.Rows[2].Range.Shading.BackgroundPatternColor = myBlue;
            int tbl1_total_row = tbl1.Rows.Count;
            tbl1.Cell(2, 0).Range.Text = "Item";
            /*for (int i = 3; i <= tbl1_total_row; i++)
            {
                tbl1.Cell(i, 0).Range.Text = (i - 2).ToString();
            }
            */
            
            string temp = "";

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

                    if (fieldName == "title")
                    {
                        myMergeField.Select();
                        wordApp.Selection.TypeText(Title);
                    }

                    if (fieldName == "today")
                    {
                        myMergeField.Select();
                        wordApp.Selection.TypeText(DateTime.Now.ToString("dd/MMM/yyyy H:mm:ss" + " UTC" + "zzz"));
                        temp = DateTime.Now.ToString("dd-MMM-yyyy H-mm-ss");
                    }

                }

            }
            wordApp.Visible = true;

            /*string AMOEM_path = "C:\\AMOEM Documents";
            if (Directory.Exists(AMOEM_path))
            {
                wordDoc.ExportAsFixedFormat("C:\\AMOEM Documents\\" + temp + ".pdf", WdExportFormat.wdExportFormatPDF, false, WdExportOptimizeFor.wdExportOptimizeForOnScreen,
                    WdExportRange.wdExportAllDocument, 1, 1, WdExportItem.wdExportDocumentContent, true, true,
                    WdExportCreateBookmarks.wdExportCreateHeadingBookmarks, true, true, false, ref oMissing);
                wordDoc.SaveAs("C:\\AMOEM Documents\\" + temp + ".docx");
            }
            else
            {
                Directory.CreateDirectory("C:\\AMOEM Documents");
                wordDoc.ExportAsFixedFormat("C:\\AMOEM Documents\\" + temp + ".pdf", WdExportFormat.wdExportFormatPDF, false, WdExportOptimizeFor.wdExportOptimizeForOnScreen,
                    WdExportRange.wdExportAllDocument, 1, 1, WdExportItem.wdExportDocumentContent, true, true,
                    WdExportCreateBookmarks.wdExportCreateHeadingBookmarks, true, true, false, ref oMissing);
                wordDoc.SaveAs("C:\\AMOEM Documents\\" + temp + ".docx");
            }
            */
            //wordApp.Application.Quit();
            //MessageBox.Show("The Report has been saved to C:\\AMOEM Documents\\");
            //System.Diagnostics.Process.Start(@"C:\AMOEM Documents\" + temp + ".pdf");

        }

        private void TitleTextBox_TextChanged(object sender, EventArgs e)
        {
            Title = TitleTextBox.Text.ToString();
        }

        private void ItemNumber()
        {
            //bindingSource1.DataSource = advancedDataGridView1.DataSource;
            int r = advancedDataGridView1.Rows.Count;
            //DataTable dt = new DataTable();
            //dt = (advancedDataGridView1.DataSource as DataTable);
            if (advancedDataGridView1.Rows.Count > 0)
            {
                advancedDataGridView1.Rows[0].Cells[0].Value = 1;
                int temp = 1;
                for (int i = 1; i < r; i++)
                {
                    if (advancedDataGridView1.Rows[i].Cells[1].Value.ToString() != advancedDataGridView1.Rows[i - 1].Cells[1].Value.ToString())
                    {
                        temp = temp + 1;
                        advancedDataGridView1.Rows[i].Cells[0].Value = temp;
                    }
                    else
                    {
                        advancedDataGridView1.Rows[i].Cells[0].Value = temp;
                    }
                }
            }

        }

        private void ReviewAuthForm_Load_1(object sender, EventArgs e)
        {

        }

        // button1 Disabled 
        private void button1_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = GetData(GetJobTitle_query).Tables[0];
            int r = dt.Rows.Count;
            for (int i = 0; i < r; i++)
            {
                if (dt.Rows[i][5].ToString() == "A")
                {
                    if (dt.Rows[i][4].ToString().Contains("320"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[A 320]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (dt.Rows[i][4].ToString().Contains("787"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[A 787]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (dt.Rows[i][4].ToString().Contains("190"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[A 190]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                }
                else if (dt.Rows[i][5].ToString() == "AUD")
                {
                    SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                    where [Staff ID] = @StaffID", connection);
                    connection.Open();

                    cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                    cmd.Parameters.AddWithValue("@JobTitle", "[AUD]");

                    cmd.ExecuteNonQuery();

                    connection.Close();
                }
                else if (dt.Rows[i][5].ToString() == "B1")
                {
                    if (dt.Rows[i][4].ToString().Contains("320"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[B1 320]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (dt.Rows[i][4].ToString().Contains("787"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[B1 787]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (dt.Rows[i][4].ToString().Contains("190"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[B1 190]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                }
                else if (dt.Rows[i][5].ToString() == "B2")
                {
                    if (dt.Rows[i][4].ToString().Contains("320"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[B2 320]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (dt.Rows[i][4].ToString().Contains("787"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[B2 787]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (dt.Rows[i][4].ToString().Contains("190"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[B2 190]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                }
                else if (dt.Rows[i][5].ToString() == "BSI")
                {
                    if (dt.Rows[i][6].ToString().Contains("CFM56"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[BSI CFM56]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (dt.Rows[i][6].ToString().Contains("LEAP-1A"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[BSI LEAP-1A]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (dt.Rows[i][6].ToString().Contains("V2500"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[BSI V2500]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (dt.Rows[i][6].ToString().Contains("GENX"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[BSI GENX]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                }
                else if (dt.Rows[i][5].ToString() == "MCC CONTROLLER")
                {
                    SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                    connection.Open();

                    cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                    cmd.Parameters.AddWithValue("@JobTitle", "[MCC CONTROLLER]");

                    cmd.ExecuteNonQuery();

                    connection.Close();
                }
                else if (dt.Rows[i][5].ToString() == "MECHANIC")
                {
                    if (dt.Rows[i][4].ToString().Contains("320"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[MECHANIC 320]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (dt.Rows[i][4].ToString().Contains("787"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[MECHANIC 787]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (dt.Rows[i][4].ToString().Contains("190"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[MECHANIC 190]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                }
                else if (dt.Rows[i][5].ToString() == "PLANNER")
                {
                    if (dt.Rows[i][4].ToString().Contains("320"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[PLANNER 320]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (dt.Rows[i][4].ToString().Contains("787"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[PLANNER 787]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (dt.Rows[i][4].ToString().Contains("190"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[PLANNER 190]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                }
                else if (dt.Rows[i][5].ToString() == "SI")
                {
                    SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                    connection.Open();

                    cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                    cmd.Parameters.AddWithValue("@JobTitle", "[Store Inspector]");

                    cmd.ExecuteNonQuery();

                    connection.Close();
                }
                else if (dt.Rows[i][5].ToString() == "SR")
                {
                    if (dt.Rows[i][6].ToString().Contains("Metallic"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[Structure Metallic]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (dt.Rows[i][6].ToString().Contains("Composite"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[Structure Composite]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                }
                else if (dt.Rows[i][5].ToString() == "STORE KEEPER")
                {
                    SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                    connection.Open();

                    cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                    cmd.Parameters.AddWithValue("@JobTitle", "[STORE KEEPER]");

                    cmd.ExecuteNonQuery();

                    connection.Close();
                }
                else if (dt.Rows[i][5].ToString() == "SUPERVISOR")
                {
                    if (dt.Rows[i][4].ToString().Contains("320"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[SUPERVISOR 320]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (dt.Rows[i][4].ToString().Contains("787"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[SUPERVISOR 787]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (dt.Rows[i][4].ToString().Contains("190"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[SUPERVISOR 190]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                }
                else if (dt.Rows[i][5].ToString() == "SUPPORT STAFF")
                {
                    if (dt.Rows[i][4].ToString().Contains("320"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[SUPPORT STAFF 320]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (dt.Rows[i][4].ToString().Contains("787"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[SUPPORT STAFF 787]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (dt.Rows[i][4].ToString().Contains("190"))
                    {
                        SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                        cmd.Parameters.AddWithValue("@JobTitle", "[SUPPORT STAFF 190]");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                }
                else if (dt.Rows[i][5].ToString() == "TOOL CONTROLLER")
                {
                    SqlCommand cmd = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                        where [Staff ID] = @StaffID", connection);
                    connection.Open();

                    cmd.Parameters.AddWithValue("@StaffID", dt.Rows[i][1].ToString());
                    cmd.Parameters.AddWithValue("@JobTitle", "[TOOL CONTROLLER]");

                    cmd.ExecuteNonQuery();

                    connection.Close();
                }
            }
            MessageBox.Show("DONE");
        }
        

    }
}
