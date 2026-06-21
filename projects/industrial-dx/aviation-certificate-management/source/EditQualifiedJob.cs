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
using AMOEM;

namespace AMOEM
{
    public partial class EditQualifiedJobForm : Form
    {


        string GetQualifiedJob_query = @"select
                [STAFF].[Staff ID],
                [STAFF].[Full Name],
                [QUALIFIED JOB].[Job Position],
                [QUALIFIED JOB].[Ref No],
                [QUALIFIED JOB].[Aircraft/Engine Type],
                [QUALIFIED JOB].[Detail Of Approved Function],
                [QUALIFIED JOB].[Issue],
                [QUALIFIED JOB].[Expiry],
                [QUALIFIED JOB].[Status],
                [QUALIFIED JOB].[Type Of Issue],
                [QUALIFIED JOB].[Reason Of Invalid],
                [QUALIFIED JOB].[Date Of Change]
                from [QUALIFIED JOB] join [STAFF] on [QUALIFIED JOB].[Staff ID] = [STAFF].[Staff ID]" ;

        string[] A_320 = {"A320F Type training",
            "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training",  "RVSM", "PBN", "AWO",
            "De-icing/Anti-icing"};
        string[] A_787 = {"B787 Type training",
            "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training", "EDTO",  "RVSM", "PBN", "AWO",
            "De-icing/Anti-icing", "PBCS"};
        string[] A_190 = {"Aircraft and Engine type training(L3)(ERJ190)",
            "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training",  "RVSM", "PBN", "AWO",
            "De-icing/Anti-icing"};

        string[] B1_320 = {"A320F Type training",
            "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training",  "RVSM", "PBN", "AWO",
            "De-icing/Anti-icing", "RII"};
        string[] B1_787 = {"B787 Type training",
            "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training", "EDTO",  "RVSM", "PBN", "AWO",
            "De-icing/Anti-icing", "RII", "PBCS"};
        string[] B1_190 = {"Aircraft and Engine type training(L3)(ERJ190)",
            "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training",  "RVSM", "PBN", "AWO",
            "De-icing/Anti-icing", "RII"};

        string[] B2_320 = {"A320F Type training",
            "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training",  "RVSM", "PBN", "AWO",
            "De-icing/Anti-icing", "RII"};
        string[] B2_787 = {"B787 Type training",
            "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training", "EDTO",  "RVSM", "PBN", "AWO",
            "De-icing/Anti-icing", "RII", "PBCS"};
        string[] B2_190 = {"Aircraft and Engine type training(L3)(ERJ190)",
            "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training",  "RVSM", "PBN", "AWO",
            "De-icing/Anti-icing", "RII"};

        string[] Structure_Metallic_320 = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training", "Structure Repair (A320 Metallic)"};
        string[] Structure_Composite_320 = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training", "Structure Repair (A320 Composite)"};
        string[] Structure_Metallic_787 = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training", "Structure Repair (B787 Metallic)"};
        string[] Structure_Composite_787 = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training", "Structure Repair (B787 Composite)"};
        string[] Structure_Metallic_190 = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training", "Structure Repair (Sheet Metal ERJ190)"};
        string[] Structure_Composite_190 = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training", "Structure Repair (Composite Material ERJ190)"};

        string[] BSI_CFM56 = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training",
            "BSI on engine: CFM56"};
        string[] BSI_LEAP1A = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training",
            "BSI on engine: LEAP-1A"};
        string[] BSI_V2500 = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training",
            "BSI on engine: V2500"};
        string[] BSI_GENX = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training",
            "BSI on engine: GENX"};

        string[] StoreInspector = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group2)", "SPA maintenance procedures training", "Part & Material incoming inspection)",
            "Dangerous Good Awareness", "PBN", "AWO"};

        string[] AUD = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "SPA maintenance procedures training"};


        string[] TechService320 = {"A320F Type training",
            "AMO procedures training", "Safety Management System", "Human Factor","Ramp Safety",
            "Aviation Security (Group1)", "SPA maintenance procedures training", "RVSM", "PBN", "AWO",
            "De-icing/Anti-icing", "RII" };
        string[] TechService787 = {"B787 Type training",
           "AMO procedures training", "Safety Management System", "Human Factor","Ramp Safety",
            "Aviation Security (Group1)", "SPA maintenance procedures training", "RVSM", "PBN", "AWO",
            "De-icing/Anti-icing", "RII", "PBCS", "EDTO"};

        string[] MCC_Controller = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "SPA maintenance procedures training", "RVSM", "PBN", "AWO",
            "De-icing/Anti-icing", "RII", "PBCS", "EDTO" };

        string[] MaintenanceRecord_Controller = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group2)", "SPA maintenance procedures training"};

        string[] QualifiedMechanic = { "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "Ground Handling"};

        string[] Supervisor = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety",  "SPA maintenance procedures training"};

        string[] SQE = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety",  "SPA maintenance procedures training"};

        string[] StoreKeeper = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group2)", "Dangerous Good for store staff"};

        string[] ToolController = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group2)"};

        string[] AMOstaff = { "AMO procedures training", "Safety Management System", "Aviation Security (Group1)", "Ramp Safety", "Human Factor" };

        string[] RampDriver1 = { "Aviation Security (Group2)", "Dangerous Good Awareness", "Kiến thức chung Hàng không dân dụng", "Điều khiển xe ô tô thông thường"};
        string[] RampDriver4 = { "Aviation Security (Group2)", "Dangerous Good Awareness", "Kiến thức chung Hàng không dân dụng", "Vận hành thiết bị cấp điện cho tàu bay"};
        string[] RampDriver3 = {  "Aviation Security (Group2)", "Dangerous Good Awareness", "Kiến thức chung Hàng không dân dụng", "Điều khiển xe bán tải kéo rơ moóc"};
        string[] RampDriver2 = { "Aviation Security (Group2)", "Dangerous Good Awareness", "Kiến thức chung Hàng không dân dụng", "Điều khiển xe đầu kéo"};

        SqlConnection connection = new SqlConnection(ConnectionString.connectionstring);
        BindingSource bindingSource1 = new BindingSource();

        private void EditQualifiedJob_Load(object sender, EventArgs e)
        {
            this.Bounds = Screen.PrimaryScreen.Bounds;

            IssueDate.CustomFormat = " ";
            ExpiryDate.CustomFormat = " ";
            DateOfChange.CustomFormat = " ";

            this.ActiveControl = null;
            advancedDataGridView1.DataSource = GetData(GetQualifiedJob_query).Tables[0];
            bindingSource1.DataSource = advancedDataGridView1.DataSource;
            label1.Text = string.Format("Total rows: {0}", bindingSource1.List.Count);
        }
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

        public EditQualifiedJobForm()
        {
            InitializeComponent();
        }


        private void advancedDataGridView1_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource1.Filter = this.advancedDataGridView1.FilterString;
            label1.Text = string.Format("Total rows: {0}", bindingSource1.List.Count);

        }

        private void advancedDataGridView1_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource1.Sort = this.advancedDataGridView1.SortString;
            label1.Text = string.Format("Total rows: {0}", bindingSource1.List.Count);
        }

        private void advancedDataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (advancedDataGridView1.Rows.Count > 0)
            {
                IssueDate.CustomFormat = "dd-MMM-yy";
                ExpiryDate.CustomFormat = "dd-MMM-yy";
                DateOfChange.CustomFormat = " ";
                int row = advancedDataGridView1.CurrentCell.RowIndex;

                StaffIDTextBox.Text = advancedDataGridView1.Rows[row].Cells["Staff ID"].Value.ToString();
                JobPositionComboBox.Text = advancedDataGridView1.Rows[row].Cells["Job Position"].Value.ToString();
                RefNoTextBox.Text = advancedDataGridView1.Rows[row].Cells["Ref No"].Value.ToString();
                AircraftEngineComboBox.Text = advancedDataGridView1.Rows[row].Cells["Aircraft/Engine Type"].Value.ToString();

                DetailComboBox.Text = advancedDataGridView1.Rows[row].Cells["Detail Of Approved Function"].Value.ToString();

                IssueDate.Text = advancedDataGridView1.Rows[row].Cells["Issue"].Value.ToString();

                ExpiryDate.Text = advancedDataGridView1.Rows[row].Cells["Expiry"].Value.ToString();
                StatusComboBox.Text = advancedDataGridView1.Rows[row].Cells["Status"].Value.ToString();
                ReasonOfInvalidTextBox.Text = advancedDataGridView1.Rows[row].Cells["Reason Of Invalid"].Value.ToString();
                TypeOfIssueTextBox.Text = advancedDataGridView1.Rows[row].Cells["Type Of Issue"].Value.ToString();
                //DateOfChange.Text = advancedDataGridView1.Rows[row].Cells["Date Of Change"].Value.ToString();
            }
        }

        //Check StaffID (returns "Staff ID" if TRUE)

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
        // Auto insert Qualification
        private void InsertQualification(string StaffID, string[] CourseList)
        {
            foreach (string Course in CourseList)
            {
                string s0 = @"select TOP 1
                        TRAINING.[Staff ID],
                        COURSE.[Name Of Recurrent Training] as [Recurrent Training Required],
                        COURSE.[End] as [Last Train],

                        Case

                        when COURSE.[Name Of Recurrent Training] = 'SPA maintenance procedures training'
                        or COURSE.[Name Of Recurrent Training] = 'AWO'
                        or COURSE.[Name Of Recurrent Training] = 'De-icing/Anti-icing'
                        or COURSE.[Name Of Recurrent Training] = 'EDTO'
                        or COURSE.[Name Of Recurrent Training] = 'RII'
                        or COURSE.[Name Of Recurrent Training] = 'PBN'
                        or COURSE.[Name Of Recurrent Training] = 'RVSM'
                        or COURSE.[Name Of Recurrent Training] = 'PBCS'
                        then DateAdd(YEAR, 1, COURSE.[End])
                
                        when (COURSE.[Name Of Recurrent Training] = 'A320F Type training'
                        or COURSE.[Name Of Recurrent Training] = 'B787 Type training'
                        or COURSE.[Name Of Recurrent Training] = 'Ground Handling'
                        or COURSE.[Name Of Recurrent Training] = 'AMO procedures training'
                        or COURSE.[Name Of Recurrent Training] = 'BSI on engine: CFM56'
                        or COURSE.[Name Of Recurrent Training] = 'BSI on engine: LEAP-1A'
                        or COURSE.[Name Of Recurrent Training] = 'BSI on engine: V2500'
                        or COURSE.[Name Of Recurrent Training] = 'BSI on engine: GENX'
                        or COURSE.[Name Of Recurrent Training] = 'Dangerous Good Awareness'
                        or COURSE.[Name Of Recurrent Training] = 'Dangerous Good for store staff'
                        or COURSE.[Name Of Recurrent Training] = 'Human Factor'
                        or COURSE.[Name Of Recurrent Training] = 'Part & Material incoming inspection)'
                        or COURSE.[Name Of Recurrent Training] = 'Ramp Safety'
                        or COURSE.[Name Of Recurrent Training] = 'Safety Management System'
                        or COURSE.[Name Of Recurrent Training] = 'Structure Repair (A320 Metallic)'
                        or COURSE.[Name Of Recurrent Training] = 'Structure Repair (A320 Composite)'
                        or COURSE.[Name Of Recurrent Training] = 'Structure Repair (B787 Metallic)'
                        or COURSE.[Name Of Recurrent Training] = 'Structure Repair (B787 Composite)')
                        then DateAdd(YEAR, 2, COURSE.[End])

                        when (COURSE.[Name Of Recurrent Training] = 'Aviation Security (Group1)'
                        or COURSE.[Name Of Recurrent Training] = N'Aviation Security (Group2)'
                        or COURSE.[Name Of Recurrent Training] = N'Kiến thức chung Hàng không dân dụng'
                        or COURSE.[Name Of Recurrent Training] = N'Vận hành thiết bị cấp điện cho tàu bay'
                        or COURSE.[Name Of Recurrent Training] = N'Điều khiển xe bán tải kéo rơ moóc'
                        or COURSE.[Name Of Recurrent Training] = N'Điều khiển xe đầu kéo'
                        or COURSE.[Name Of Recurrent Training] = N'Điều khiển xe ô tô thông thường')
                        then DateAdd(YEAR, 3, COURSE.[End]) 

                        end as [Expiry],

                        COURSE.[Course ID] as Proof
                        from TRAINING join COURSE
                        on TRAINING.[Course ID] = COURSE.[Course ID]
                        where [TRAINING].[Staff ID] = '" + StaffID + "'" +
                        "and [COURSE].[Name Of Recurrent Training] = N'" + Course + "'" +
                        "order by COURSE.[End] DESC";

                if (GetData(s0).Tables[0].Rows.Count > 0)
                {
                    DataTable T = GetData(s0).Tables[0];
                    DateTime LastTrain = DateTime.Parse(T.Rows[0][2].ToString());
                    DateTime Expiry = DateTime.Parse(T.Rows[0][3].ToString());
                    string Proof = T.Rows[0][4].ToString();

                    /*if (DateTime.Today > Expiry)
                    {
                        MessageBox.Show("Course: " + Course + " Expired");
                    }*/

                    string s1 = @"Select * from [QUALIFICATION] where [Staff ID] = '" + StaffID + "'" +
                    "and [Recurrent Training Required] = N'" + Course + "'";
                    if (GetData(s1).Tables[0].Rows.Count > 0)
                    {
                        SqlCommand cmd = new SqlCommand(@"update [QUALIFICATION]
                    set [Last Train] = @LastTrain, [Expiry] = @DateOfExpiry, [Proof] = @ProofOfCompletion
                    where [Staff ID] = @StaffID and [Recurrent Training Required] = @RecurrentTrainingRequired", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", StaffID);
                        cmd.Parameters.AddWithValue("@RecurrentTrainingRequired", Course);
                        cmd.Parameters.AddWithValue("@LastTrain", LastTrain);
                        cmd.Parameters.AddWithValue("@DateOfExpiry", Expiry);
                        cmd.Parameters.AddWithValue("@ProofOfCompletion", Proof);

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                    else
                    {
                        SqlCommand cmd = new SqlCommand(@"insert into [QUALIFICATION] ([Staff ID], [Recurrent Training Required]
                        , [Last Train], [Expiry], [Proof]) values(@StaffID, @RecurrentTrainingRequired
                        , @LastTrain, @DateOfExpiry, @ProofOfCompletion)", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", StaffID);
                        cmd.Parameters.AddWithValue("@RecurrentTrainingRequired", Course);
                        cmd.Parameters.AddWithValue("@LastTrain", LastTrain);
                        cmd.Parameters.AddWithValue("@DateOfExpiry", Expiry);
                        cmd.Parameters.AddWithValue("@ProofOfCompletion", Proof);

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }

                }

                else
                {
                    //MessageBox.Show("Missing Course: " + Course);

                    string s2 = @"Select * from [QUALIFICATION] where [Staff ID] = '" + StaffID + "'" +
                                        "and [Recurrent Training Required] = N'" + Course + "'";
                    if (GetData(s2).Tables[0].Rows.Count > 0)
                    {
                        SqlCommand cmd = new SqlCommand(@"update [QUALIFICATION]
                    set [Last Train] = @LastTrain, [Expiry] = @DateOfExpiry, [Proof] = @ProofOfCompletion
                    where [Staff ID] = @StaffID and [Recurrent Training Required] = @RecurrentTrainingRequired", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", StaffID);
                        cmd.Parameters.AddWithValue("@RecurrentTrainingRequired", Course);
                        cmd.Parameters.AddWithValue("@LastTrain", "");
                        cmd.Parameters.AddWithValue("@DateOfExpiry", "");
                        cmd.Parameters.AddWithValue("@ProofOfCompletion", "Missing");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                    else
                    {
                        SqlCommand cmd = new SqlCommand(@"insert into [QUALIFICATION] ([Staff ID], [Recurrent Training Required]
                        , [Last Train], [Expiry], [Proof]) values(@StaffID, @RecurrentTrainingRequired
                        , @LastTrain, @DateOfExpiry, @ProofOfCompletion)", connection);
                        connection.Open();

                        cmd.Parameters.AddWithValue("@StaffID", StaffID);
                        cmd.Parameters.AddWithValue("@RecurrentTrainingRequired", Course);
                        cmd.Parameters.AddWithValue("@LastTrain", "");
                        cmd.Parameters.AddWithValue("@DateOfExpiry", "");
                        cmd.Parameters.AddWithValue("@ProofOfCompletion", "Missing");

                        cmd.ExecuteNonQuery();

                        connection.Close();
                    }
                }
            }
        }

        //Show Data ************************************
        private void ShowData(string s)
        {
            advancedDataGridView1.ClearFilter();
            bindingSource1.RemoveFilter();
            advancedDataGridView1.Columns.Clear();
            advancedDataGridView1.DataSource = GetData(s).Tables[0];
            bindingSource1.DataSource = advancedDataGridView1.DataSource;
            label1.Text = string.Format("Total rows: {0}", bindingSource1.List.Count);
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            if (CheckStaffID(StaffIDTextBox.Text) != "")
            {
                SqlCommand cmd = new SqlCommand(@"update [QUALIFIED JOB]
            set [Status] = @Status
            , [Reason Of Invalid] = @ReasonOfInvalid
            , [Date Of Change] = @DateOfChange
            where [Staff ID] = @StaffID and [Job Position] = @JobPosition and [Ref No] = @RefNo and [Aircraft/Engine Type] = @AircraftEngineType
            and [Detail Of Approved Function] = @Detail and [Issue] = @Issue 
            and [Expiry] = @Expiry" , connection);
                connection.Open();

                cmd.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                cmd.Parameters.AddWithValue("@JobPosition", JobPositionComboBox.Text);
                cmd.Parameters.AddWithValue("@RefNo", RefNoTextBox.Text);
                cmd.Parameters.AddWithValue("@AircraftEngineType", AircraftEngineComboBox.Text);
                cmd.Parameters.AddWithValue("@Detail", DetailComboBox.Text);
                cmd.Parameters.AddWithValue("@Issue", IssueDate.Value);
                cmd.Parameters.AddWithValue("@Expiry", ExpiryDate.Value);
                cmd.Parameters.AddWithValue("@Status", StatusComboBox.Text);
                cmd.Parameters.AddWithValue("@ReasonOfInvalid", ReasonOfInvalidTextBox.Text);
                if (StatusComboBox.Text == "Invalid")
                {
                    cmd.Parameters.AddWithValue("@DateOfChange", DateOfChange.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@DateOfChange", System.Data.SqlTypes.SqlDateTime.Null);
                }

                cmd.ExecuteNonQuery();
                connection.Close();
                //MessageBox.Show("Update Successfully");
                //string s = @"select * from [AUTHORIZATION] where [Staff ID] = '" + StaffIDTextBox.Text + "';";
                string s = @"select
                [STAFF].[Staff ID],
                [STAFF].[Full Name],
                [QUALIFIED JOB].[Job Position],
                [QUALIFIED JOB].[Ref No],
                [QUALIFIED JOB].[Aircraft/Engine Type],
                [QUALIFIED JOB].[Detail Of Approved Function],
                [QUALIFIED JOB].[Issue],
                [QUALIFIED JOB].[Expiry],
                [QUALIFIED JOB].[Status],
                [QUALIFIED JOB].[Type Of Issue],
                [QUALIFIED JOB].[Reason Of Invalid],
                [QUALIFIED JOB].[Date Of Change]
                from [QUALIFIED JOB] join [STAFF] on [QUALIFIED JOB].[Staff ID] = [STAFF].[Staff ID]
                where [QUALIFIED JOB].[Staff ID] = '" + StaffIDTextBox.Text + "'"; 

                if (StatusComboBox.Text == "Invalid" && !ReasonOfInvalidTextBox.Text.Contains("Suspend")
                    && !ReasonOfInvalidTextBox.Text.Contains("Suspended"))
                {
                    if (JobPositionComboBox.Text == "SUPERVISOR" && AircraftEngineComboBox.Text.Contains("320"))
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[SUPERVISOR 320]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (JobPositionComboBox.Text == "SUPERVISOR" && AircraftEngineComboBox.Text.Contains("787"))
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[SUPERVISOR 787]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }

                    if (JobPositionComboBox.Text == "MCC CONTROLLER")
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[MCC CONTROLLER]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }

                    if (JobPositionComboBox.Text == "QUALIFIED MECHANICS" && AircraftEngineComboBox.Text.Contains("320"))
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[MECHANIC 320]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (JobPositionComboBox.Text == "QUALIFIED MECHANICS" && AircraftEngineComboBox.Text.Contains("787"))
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[MECHANIC 787]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }
 
                    if (JobPositionComboBox.Text == "STORE KEEPER")
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[STORE KEEPER]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (JobPositionComboBox.Text == "TOOL CONTROLLER")
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[TOOL CONTROLLER]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (JobPositionComboBox.Text == "TECH SERVICE ENGINEER" && AircraftEngineComboBox.Text.Contains("320"))
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[TECH SERVICE 320]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (JobPositionComboBox.Text == "TECH SERVICE ENGINEER" && AircraftEngineComboBox.Text.Contains("787"))
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[TECH SERVICE 787]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }
      
                    if (JobPositionComboBox.Text == "MAINTENANCE RECORD CONTROLLER")
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[MAINTENANCE RECORD CONTROLLER]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (JobPositionComboBox.Text == "AMO STAFF")
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[AMO STAFF]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }
      
                    if (JobPositionComboBox.Text == "RAMP DRIVER-1")
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[RAMP DRIVER-1]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (JobPositionComboBox.Text == "RAMP DRIVER-2")
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[RAMP DRIVER-2]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (JobPositionComboBox.Text == "RAMP DRIVER-3")
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[RAMP DRIVER-3]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (JobPositionComboBox.Text == "RAMP DRIVER-4")
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[RAMP DRIVER-4]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (JobPositionComboBox.Text == "SAFETY & QUALITY ENGINEER")
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[SQE]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }
                }

                ShowData(s);
                MessageBox.Show("Update Successfully");
            }
            else
            {
                MessageBox.Show("Wrong StaffID!");
            }
        }

        private void ShowAllQualifiedJobButton_Click(object sender, EventArgs e)
        {
            ShowData(GetQualifiedJob_query);
        }


        private void IssueDate_ValueChanged(object sender, EventArgs e)
        {
            IssueDate.CustomFormat = "dd-MMM-yy";
        }

        private void ExpiryDate_ValueChanged(object sender, EventArgs e)
        {
            ExpiryDate.CustomFormat = "dd-MMM-yy";
        }

        private void DateOfChange_ValueChanged(object sender, EventArgs e)
        {
            DateOfChange.CustomFormat = "dd-MMM-yy";
        }

        private void EditQualifiedJob_Click(object sender, EventArgs e)
        {
            this.ActiveControl = null;

            StaffIDTextBox.Text = "";
            JobPositionComboBox.Text = "";
            RefNoTextBox.Text = "";
            AircraftEngineComboBox.Text = "";
            DetailComboBox.Text = "";
            IssueDate.CustomFormat = " ";
            ExpiryDate.CustomFormat = " ";
            StatusComboBox.Text = "";
            ReasonOfInvalidTextBox.Text = "";
            DateOfChange.CustomFormat = " ";
            TypeOfIssueTextBox.Text = "";
        }

        private void InsertButton_Click(object sender, EventArgs e)
        {
            if (StaffIDTextBox.Text != "")
            {
                string s0 = @"select * from [QUALIFIED JOB] where [Staff ID] = '" + StaffIDTextBox.Text 
                    + "' and [Job Position] = '" + JobPositionComboBox.Text
                    + "' and [Aircraft/Engine Type] = '" + AircraftEngineComboBox.Text
                    + "' and [Detail Of Approved Function] = '" + DetailComboBox.Text
                    + "' and [Status] = '" + StatusComboBox.Text
                    + "'";
                if (GetData(s0).Tables[0].Rows.Count > 0)
                {
                    MessageBox.Show("The record has already existed!");
                }
                else
                {
                    if (CheckStaffID(StaffIDTextBox.Text) != "")
                    {

                        SqlCommand cmd = new SqlCommand(@"insert into [QUALIFIED JOB]([Staff ID], [Job Position]
                        , [Ref No], [Aircraft/Engine Type],[Detail Of Approved Function], [Issue], [Expiry]
                        , [Status], [Reason Of Invalid], [Date Of Change], [Type Of Issue]) values(@StaffID
                        , @JobPosition, @RefNo, @AircraftEngineType, @Detail, @Issue
                        , @Expiry, @Status, @ReasonOfInvalid, @DateOfChange, @TypeOfIssue)", connection);
                        connection.Open();
                        cmd.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                        cmd.Parameters.AddWithValue("@JobPosition", JobPositionComboBox.Text);
                        cmd.Parameters.AddWithValue("@RefNo", RefNoTextBox.Text);
                        cmd.Parameters.AddWithValue("@AircraftEngineType", AircraftEngineComboBox.Text);
                        cmd.Parameters.AddWithValue("@Detail", DetailComboBox.Text);
                        cmd.Parameters.AddWithValue("@Issue", IssueDate.Value);
                        cmd.Parameters.AddWithValue("@Expiry", ExpiryDate.Value);
                        cmd.Parameters.AddWithValue("@Status", StatusComboBox.Text);
                        cmd.Parameters.AddWithValue("@ReasonOfInvalid", ReasonOfInvalidTextBox.Text);
                        cmd.Parameters.AddWithValue("@DateOfChange", System.Data.SqlTypes.SqlDateTime.Null);
                        cmd.Parameters.AddWithValue("@TypeOfIssue", TypeOfIssueTextBox.Text);

                        cmd.ExecuteNonQuery();
                        connection.Close();
                        //MessageBox.Show("Insert Successfully");
                        //string s = @"select * from [AUTHORIZATION] where [Staff ID] = '" + StaffIDTextBox.Text + "';";
                        string s = @"select
                            [STAFF].[Staff ID],
                            [STAFF].[Full Name],
                            [QUALIFIED JOB].[Job Position],
                            [QUALIFIED JOB].[Ref No],
                            [QUALIFIED JOB].[Aircraft/Engine Type],
                            [QUALIFIED JOB].[Detail Of Approved Function],
                            [QUALIFIED JOB].[Issue],
                            [QUALIFIED JOB].[Expiry],
                            [QUALIFIED JOB].[Status],
                            [QUALIFIED JOB].[Type Of Issue],
                            [QUALIFIED JOB].[Reason Of Invalid],
                            [QUALIFIED JOB].[Date Of Change]
                            from [QUALIFIED JOB] join[STAFF] on [QUALIFIED JOB].[Staff ID] = [STAFF].[Staff ID]
                            where [QUALIFIED JOB].[Staff ID] = '" + StaffIDTextBox.Text + "'";

                        if (JobPositionComboBox.Text == "SUPERVISOR" && AircraftEngineComboBox.Text.Contains("320"))
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%SUPERVISOR 320%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[SUPERVISOR 320]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (StatusComboBox.Text == "Valid" && TypeOfIssueTextBox.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, Supervisor);
                            }
                        }
                        if (JobPositionComboBox.Text == "SUPERVISOR" && AircraftEngineComboBox.Text.Contains("787"))
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%SUPERVISOR 787%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[SUPERVISOR 787]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (StatusComboBox.Text == "Valid" && TypeOfIssueTextBox.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, Supervisor);
                            }
                        }

                        if (JobPositionComboBox.Text == "MCC CONTROLLER")
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%MCC CONTROLLER%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[MCC CONTROLLER]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (StatusComboBox.Text == "Valid" && TypeOfIssueTextBox.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, MCC_Controller);
                            }
                        }

                        if (JobPositionComboBox.Text == "QUALIFIED MECHANICS" && AircraftEngineComboBox.Text.Contains("320"))
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%MECHANIC 320%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[MECHANIC 320]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (StatusComboBox.Text == "Valid" && TypeOfIssueTextBox.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, QualifiedMechanic);
                            }
                        }
                        if (JobPositionComboBox.Text == "QUALIFIED MECHANICS" && AircraftEngineComboBox.Text.Contains("787"))
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%MECHANIC 787%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[MECHANIC 787]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (StatusComboBox.Text == "Valid" && TypeOfIssueTextBox.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, QualifiedMechanic);
                            }
                        }

                        if (JobPositionComboBox.Text == "STORE KEEPER")
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%STORE KEEPER%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[STORE KEEPER]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (StatusComboBox.Text == "Valid" && TypeOfIssueTextBox.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, StoreKeeper);
                            }
                        }
                        if (JobPositionComboBox.Text == "TOOL CONTROLLER")
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%TOOL CONTROLLER%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[TOOL CONTROLLER]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (StatusComboBox.Text == "Valid" && TypeOfIssueTextBox.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, ToolController);
                            }

                        }
                        if (JobPositionComboBox.Text == "TECH SERVICE ENGINEER" && AircraftEngineComboBox.Text.Contains("320"))
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%TECH SERVICE 320%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[TECH SERVICE 320]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (StatusComboBox.Text == "Valid" && TypeOfIssueTextBox.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, TechService320);
                            }
                        }
                        if (JobPositionComboBox.Text == "TECH SERVICE ENGINEER" && AircraftEngineComboBox.Text.Contains("787"))
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%TECH SERVICE 787%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[TECH SERVICE 787]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (StatusComboBox.Text == "Valid" && TypeOfIssueTextBox.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, TechService787);
                            }
                        }

                        if (JobPositionComboBox.Text == "MAINTENANCE RECORD CONTROLLER")
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%MAINTENANCE RECORD CONTROLLER%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[MAINTENANCE RECORD CONTROLLER]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (StatusComboBox.Text == "Valid" && TypeOfIssueTextBox.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, MaintenanceRecord_Controller);
                            }
                        }
                        if (JobPositionComboBox.Text == "AMO STAFF")
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%AMO STAFF%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[AMO STAFF]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (StatusComboBox.Text == "Valid" && TypeOfIssueTextBox.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, AMOstaff);
                            }
                        }
 
                        if (JobPositionComboBox.Text == "RAMP DRIVER-1")
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%RAMP DRIVER-1%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[RAMP DRIVER-1]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (StatusComboBox.Text == "Valid" && TypeOfIssueTextBox.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, RampDriver1);
                            }
                        }
                        if (JobPositionComboBox.Text == "RAMP DRIVER-2")
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%RAMP DRIVER-2%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[RAMP DRIVER-2]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (StatusComboBox.Text == "Valid" && TypeOfIssueTextBox.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, RampDriver2);
                            }
                        }
                        if (JobPositionComboBox.Text == "RAMP DRIVER-3")
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%RAMP DRIVER-3%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[RAMP DRIVER-3]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (StatusComboBox.Text == "Valid" && TypeOfIssueTextBox.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, RampDriver3);
                            }
                        }
                        if (JobPositionComboBox.Text == "RAMP DRIVER-4")
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%RAMP DRIVER-4%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[RAMP DRIVER-4]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (StatusComboBox.Text == "Valid" && TypeOfIssueTextBox.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, RampDriver4);
                            }
                        }
                        if (JobPositionComboBox.Text == "SAFETY & QUALITY ENGINEER")
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%SQE%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[SQE]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (StatusComboBox.Text == "Valid" && TypeOfIssueTextBox.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, SQE);
                            }
                        }
                        ShowData(s);
                        MessageBox.Show("Insert Successfully");
                    }
                    else if (CheckStaffID(StaffIDTextBox.Text) == "")
                    {
                        MessageBox.Show("The Staff ID you filled does not exist!");
                    }
                }
            }
        }

        

        private void AutoInsertQualificationButton_Click(object sender, EventArgs e)
        {
            DataTable dt1 = new DataTable();
            string s0 = "select * from [JOB TITLE]";
            dt1 = GetData(s0).Tables[0];
            int row = dt1.Rows.Count;
            for (int i = 0; i < row; i++)
            {
                string staffid = dt1.Rows[i][0].ToString();
                string job = dt1.Rows[i][1].ToString();

                /*if (job.Contains("A 320"))
                {
                    InsertQualification(staffid, A_320);
                }
                if (job.Contains("A 787"))
                {
                    InsertQualification(staffid, A_787);
                }
                if (job.Contains("A 190"))
                {
                    InsertQualification(staffid, A_190);
                }
                if (job.Contains("AUD"))
                {
                    InsertQualification(staffid, AUD);
                }
                if (job.Contains("B1 320"))
                {
                    InsertQualification(staffid, B1_320);
                }
                if (job.Contains("B1 787"))
                {
                    InsertQualification(staffid, B1_787);
                }
                if (job.Contains("B1 190"))
                {
                    InsertQualification(staffid, B1_190);
                }
                if (job.Contains("B2 320"))
                {
                    InsertQualification(staffid, B2_320);
                }
                if (job.Contains("B2 787"))
                {
                    InsertQualification(staffid, B2_787);
                }
                if (job.Contains("B2 190"))
                {
                    InsertQualification(staffid, B2_190);
                }
                if (job.Contains("BSI CFM56"))
                {
                    InsertQualification(staffid, BSI_CFM56);
                }
                if (job.Contains("BSI LEAP-1A"))
                {
                    InsertQualification(staffid, BSI_LEAP1A);
                }
                if (job.Contains("BSI V2500"))
                {
                    InsertQualification(staffid, BSI_V2500);
                }
                if (job.Contains("BSI GENX"))
                {
                    InsertQualification(staffid, BSI_GENX);
                }
                if (job.Contains("MCC CONTROLLER"))
                {
                    InsertQualification(staffid, MCC_Controller);
                }
                if (job.Contains("MECHANIC 320"))
                {
                    InsertQualification(staffid, Mechanic320);
                }
                if (job.Contains("MECHANIC 787"))
                {
                    InsertQualification(staffid, Mechanic787);
                }
                if (job.Contains("MECHANIC 190"))
                {
                    InsertQualification(staffid, Mechanic190);
                }
                if (job.Contains("PLANNER 320"))
                {
                    InsertQualification(staffid, Planner320);
                }
                if (job.Contains("PLANNER 787"))
                {
                    InsertQualification(staffid, Planner787);
                }
                if (job.Contains("PLANNER 190"))
                {
                    InsertQualification(staffid, Planner190);
                }
                if (job.Contains("STORE INSPECTOR"))
                {
                    InsertQualification(staffid, StoreInspector);
                }
                if (job.Contains("STRUCTURE METALLIC 320"))
                {
                    InsertQualification(staffid, Structure_Metallic_320);
                }
                if (job.Contains("STRUCTURE COMPOSITE 320"))
                {
                    InsertQualification(staffid, Structure_Composite_320);
                }*/
                if (job.Contains("STRUCTURE METALLIC 787"))
                {
                    InsertQualification(staffid, Structure_Metallic_787);
                }
                if (job.Contains("STRUCTURE COMPOSITE 787"))
                {
                    InsertQualification(staffid, Structure_Composite_787);
                }
                /*if (job.Contains("STRUCTURE METALLIC 190"))
                {
                    InsertQualification(staffid, Structure_Metallic_190);
                }
                if (job.Contains("STRUCTURE COMPOSITE 190"))
                {
                    InsertQualification(staffid, Structure_Composite_190);
                }
                if (job.Contains("STORE KEEPER"))
                {
                    InsertQualification(staffid, StoreKeeper);
                }
                if (job.Contains("SUPERVISOR 320"))
                {
                    InsertQualification(staffid, Supervisor320);
                }
                if (job.Contains("SUPERVISOR 787"))
                {
                    InsertQualification(staffid, Supervisor787);
                }
                if (job.Contains("SUPERVISOR 190"))
                {
                    InsertQualification(staffid, Supervisor190);
                }
                if (job.Contains("SUPPORT STAFF 320"))
                {
                    InsertQualification(staffid, SupportStaff320);
                }
                if (job.Contains("SUPPORT STAFF 787"))
                {
                    InsertQualification(staffid, SupportStaff787);
                }
                if (job.Contains("SUPPORT STAFF 190"))
                {
                    InsertQualification(staffid, SupportStaff190);
                }
                if (job.Contains("TOOL CONTROLLER"))
                {
                    InsertQualification(staffid, ToolController);
                }*/
            }
            MessageBox.Show("DONE");
        }

        private void advancedDataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            /*if (e.KeyCode == Keys.Space)
            {
                AutoInsertQualificationButton_Click(this, new EventArgs());
            }*/
        }

        private void AircraftEngineComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void JobPositionComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
