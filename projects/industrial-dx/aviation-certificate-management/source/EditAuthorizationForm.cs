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
    public partial class EditAuthorizationForm : Form
    {
        public EditAuthorizationForm()
        {
            InitializeComponent();
        }

        SqlConnection connection = new SqlConnection(ConnectionString.connectionstring);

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

        string GetAuthorization_query = @"select
                                                [AUTHORIZATION].[Staff ID],
                                                [STAFF].[Full Name],
                                                [AUTHORIZATION].[Auth No],
                                                [AUTHORIZATION].[Aircraft/Engine Type],
                                                [AUTHORIZATION].[Cat],
                                                [AUTHORIZATION].[Scope],
                                                [AUTHORIZATION].[Issue],
                                                [AUTHORIZATION].[Expiry],
                                                [AUTHORIZATION].[Type Of Issue],
                                                [AUTHORIZATION].[Status],
                                                [AUTHORIZATION].[Reason Of Invalid],
                                                [AUTHORIZATION].[Date Of Change]
                                                from [AUTHORIZATION] join [STAFF] on [AUTHORIZATION].[Staff ID] = [STAFF].[Staff ID]" +
                                                "order by [AUTHORIZATION].[Staff ID] ASC, [AUTHORIZATION].[Date Of Change] ASC";

        string[] A_320 = {"A320F Type training",
            "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training", "RVSM", "PBN", "AWO",
            "De-icing/Anti-icing"};
        string[] A_787 = {"B787 Type training",
            "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training", "EDTO", "RVSM", "PBN", "AWO",
            "De-icing/Anti-icing", "PBCS"};

        string[] B1_320 = {"A320F Type training",
            "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training", "RVSM", "PBN", "AWO",
            "De-icing/Anti-icing", "RII"};
        string[] B1_787 = {"B787 Type training",
            "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training", "EDTO",  "RVSM", "PBN", "AWO",
            "De-icing/Anti-icing", "RII", "PBCS"};

        string[] B2_320 = {"A320F Type training",
            "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training",  "RVSM", "PBN", "AWO",
            "De-icing/Anti-icing", "RII"};
        string[] B2_787 = {"B787 Type training",
            "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training", "EDTO",  "RVSM", "PBN", "AWO",
            "De-icing/Anti-icing", "RII", "PBCS"};

        string[] Structure_Metallic_320 = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training", "Structure Repair (A320 Metallic)"};
        string[] Structure_Composite_320 = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training", "Structure Repair (A320 Composite)"};
        string[] Structure_Metallic_787 = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training", "Structure Repair (B787 Metallic)"};
        string[] Structure_Composite_787 = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training", "Structure Repair (B787 Composite)"};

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

        string[] CAB = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety", "SPA maintenance procedures training",
            "Aircraft cabin maintenance training"};

        string[] StoreInspector = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group2)", "SPA maintenance procedures training", "Part & Material incoming inspection",
            "Dangerous Good for store staff"};

        string[] AUD = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)","Ramp Safety", "SPA maintenance procedures training","RVSM", "PBN", "RII"};

        string[] MCC_Controller = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "SPA maintenance procedures training", "EDTO",  "RVSM", "PBN", "AWO",
            "De-icing/Anti-icing" };

        string[] Supervisor320 = { "A320F Type training",
            "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety"};
        string[] Supervisor787 = { "B787 Type training",
            "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety"};
        string[] Supervisor190 = { "Aircraft and Engine type training(L3)(ERJ190)",
            "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety"};

        /*string[] TechSupport320 = {"A320F Type training",
            "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security", "SPA maintenance procedures training", "EDTO",  "RVSM", "PBN", "AWO",
            "De-icing/Anti-icing" };
        string[] TechSupport787 = {"B787 Type training",
            "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security", "SPA maintenance procedures training", "EDTO",  "RVSM", "PBN", "AWO",
            "De-icing/Anti-icing" };
        string[] TechSupport190 = {"Aircraft and Engine type training(L3)(ERJ190)",
            "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security", "SPA maintenance procedures training", "EDTO",  "RVSM", "PBN", "AWO",
            "De-icing/Anti-icing" };*/

        string[] StoreKeeper = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group2)"};
        string[] ToolController = {"AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group2)"};
        string[] Planner320 = { "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group2)", "SPA maintenance procedures training"};
        string[] Planner787 = { "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group2)", "SPA maintenance procedures training"};
        string[] Planner190 = { "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group2)", "SPA maintenance procedures training"};
        string[] Mechanic320 = { "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety"};
        string[] Mechanic787 = { "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety"};
        string[] Mechanic190 = { "AMO procedures training", "Safety Management System", "Human Factor",
            "Aviation Security (Group1)", "Ramp Safety"};
        string[] SupportStaff320 = { "Maintenance Support" };
        string[] SupportStaff787 = { "Maintenance Support" };
        string[] SupportStaff190 = { "Maintenance Support" };

        BindingSource BindingSource_EditAuthorizationForm = new BindingSource();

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
                        or COURSE.[Name Of Recurrent Training] = 'AMO procedures training'
                        or COURSE.[Name Of Recurrent Training] = 'BSI on engine: CFM56'
                        or COURSE.[Name Of Recurrent Training] = 'BSI on engine: LEAP-1A'
                        or COURSE.[Name Of Recurrent Training] = 'BSI on engine: V2500'
                        or COURSE.[Name Of Recurrent Training] = 'BSI on engine: GENX'
                        or COURSE.[Name Of Recurrent Training] = 'Dangerous Good for store staff'
                        or COURSE.[Name Of Recurrent Training] = 'Human Factor'
                        or COURSE.[Name Of Recurrent Training] = 'Part & Material incoming inspection'
                        or COURSE.[Name Of Recurrent Training] = 'Ramp Safety'
                        or COURSE.[Name Of Recurrent Training] = 'Safety Management System'
                        or COURSE.[Name Of Recurrent Training] = 'Structure Repair (A320 Metallic)'
                        or COURSE.[Name Of Recurrent Training] = 'Structure Repair (A320 Composite)'
                        or COURSE.[Name Of Recurrent Training] = 'Structure Repair (B787 Metallic)'
                        or COURSE.[Name Of Recurrent Training] = 'Structure Repair (B787 Composite)'
                        or COURSE.[Name Of Recurrent Training] = 'Aircraft cabin maintenance training')
                        then DateAdd(YEAR, 2, COURSE.[End])

                        when (COURSE.[Name Of Recurrent Training] = 'Aviation Security (Group1)'
                        or COURSE.[Name Of Recurrent Training] = 'Aviation Security (Group2)')
                        then DateAdd(YEAR, 3, COURSE.[End]) 
                        end as [Expiry],

                        COURSE.[Course ID] as Proof
                        from TRAINING join COURSE
                        on TRAINING.[Course ID] = COURSE.[Course ID]
                        where [TRAINING].[Staff ID] = '" + StaffID + "'" +
                        "and [COURSE].[Name Of Recurrent Training] = '" + Course + "'" +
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
                    "and [Recurrent Training Required] = '" + Course + "'";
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
                                        "and [Recurrent Training Required] = '" + Course + "'";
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


        // Staff ID Text Box ***************************
        private void StaffIDTextBox_Click(object sender, EventArgs e)
        {
        }

        private void StaffIDTextBox_Leave(object sender, EventArgs e)
        {
        }

        private void StaffIDTextBox_TextChanged(object sender, EventArgs e)
        {
        }

        private void StaffIDTextBox_Enter(object sender, EventArgs e)
        {
        }
        // Authorization Number Text Box ***************************
        private void AuthorizationNumberTextBox_Click(object sender, EventArgs e)
        {
        }

        private void AuthorizationNumberTextBox_Leave(object sender, EventArgs e)
        {
        }

        private void AuthorizationNumberTextBox_TextChanged(object sender, EventArgs e)
        {
        }

        private void AuthorizationNumberTextBox_Enter(object sender, EventArgs e)
        {
        }
        // Aircraft Engine Type Text Box ***************************
        private void AircraftEngineTypeTextBox_Click(object sender, EventArgs e)
        {
        }

        private void AircraftEngineTypeTextBox_Leave(object sender, EventArgs e)
        {
        }

        private void AircraftEngineTypeTextBox_TextChanged(object sender, EventArgs e)
        {
        }

        private void AircraftEngineTypeTextBox_Enter(object sender, EventArgs e)
        {
        }
        
        // Scope Of Authorization Text Box ***************************
        private void ScopeOfAuthorizationTextBox_Click(object sender, EventArgs e)
        {
        }

        private void ScopeOfAuthorizationTextBox_Leave(object sender, EventArgs e)
        {
        }

        private void ScopeOfAuthorizationTextBox_TextChanged(object sender, EventArgs e)
        {
        }

        private void ScopeOfAuthorizationTextBox_Enter(object sender, EventArgs e)
        {
        }
        
        
        
        
        // Reason Of Change To Invalid Text Box ***************************
        private void ReasonOfChangeToInvalidTextBox_Click(object sender, EventArgs e)
        {
        }

        private void ReasonOfChangeToInvalidTextBoxLeave(object sender, EventArgs e)
        {
        }

        private void ReasonOfChangeToInvalidTextBox_TextChanged(object sender, EventArgs e)
        {
        }

        private void ReasonOfChangeToInvalidTextBox_Enter(object sender, EventArgs e)
        {
        }
        

        //Filter on AdvancedDataGridView Zuby ADGV ******************************        

        private void advancedDataGridView_EditAuthorizationForm_SortStringChanged(object sender, EventArgs e)
        {
            this.BindingSource_EditAuthorizationForm.Sort = this.advancedDataGridView_EditAuthorizationForm.SortString;
            label1.Text = string.Format("Total rows: {0}", BindingSource_EditAuthorizationForm.List.Count);

        }

        private void advancedDataGridView_EditAuthorizationForm_FilterStringChanged(object sender, EventArgs e)
        {
            this.BindingSource_EditAuthorizationForm.Filter = this.advancedDataGridView_EditAuthorizationForm.FilterString;
            label1.Text = string.Format("Total rows: {0}", BindingSource_EditAuthorizationForm.List.Count);

        }

        private void EditAuthorizationForm_Load(object sender, EventArgs e)
        {
            DateOfIssue.CustomFormat = " ";
            DateOfExpiry.CustomFormat = " ";
            DateOfChange.CustomFormat = " ";

            this.ActiveControl = null;
            advancedDataGridView_EditAuthorizationForm.DataSource = GetData(GetAuthorization_query).Tables[0];
            BindingSource_EditAuthorizationForm.DataSource = advancedDataGridView_EditAuthorizationForm.DataSource;
            label1.Text = string.Format("Total rows: {0}", BindingSource_EditAuthorizationForm.List.Count);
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

        //Check AuthorizationNo (returns "Autho No" if TRUE)

        string CheckAuthorizationNo(string s)
        {
            string s0 = @"select [Auth No] from [STAMP] where [Auth No] = '" + s + "';";
            if (GetData(s0).Tables[0].Rows.Count > 0)
            {
                return s;
            }
            else
            {
                return "";
            }
        }

        //Show Data ************************************
        private void ShowData(string s)
        {
            advancedDataGridView_EditAuthorizationForm.ClearFilter();
            BindingSource_EditAuthorizationForm.RemoveFilter();
            advancedDataGridView_EditAuthorizationForm.Columns.Clear();
            advancedDataGridView_EditAuthorizationForm.DataSource = GetData(s).Tables[0];
            BindingSource_EditAuthorizationForm.DataSource = advancedDataGridView_EditAuthorizationForm.DataSource;
            label1.Text = string.Format("Total rows: {0}", BindingSource_EditAuthorizationForm.List.Count);
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            if (CheckStaffID(StaffIDTextBox.Text) != "" && CheckAuthorizationNo(AuthorizationNoTextBox.Text) != "")
            {
                SqlCommand cmd = new SqlCommand(@"update [AUTHORIZATION]
            set [Status] = @Status
            , [Reason Of Invalid] = @ReasonOfStatusChangedToInvalid
            , [Date Of Change] = @DateOfChange
            where [Staff ID] = @StaffID and [Auth No] = @AuthorizationNo and [Aircraft/Engine Type] = @AircraftEngineType
            and [Cat] = @Cat and [Scope] = @ScopeOfAuthorization and [Issue] = @DateOfIssue
            and [Expiry] = @DateOfExpiry and [Type Of Issue] = @TypeOfIssue", connection);
                connection.Open();

                cmd.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                cmd.Parameters.AddWithValue("@AuthorizationNo", AuthorizationNoTextBox.Text);
                cmd.Parameters.AddWithValue("@AircraftEngineType", AircraftEngineTypeTextBox.Text);
                cmd.Parameters.AddWithValue("@Cat", CatComboBox.Text);
                cmd.Parameters.AddWithValue("@ScopeOfAuthorization", ScopeOfAuthorizationTextBox.Text);
                cmd.Parameters.AddWithValue("@DateOfIssue", DateOfIssue.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@DateOfExpiry", DateOfExpiry.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@TypeOfIssue", TypeOfIssue.Text);
                cmd.Parameters.AddWithValue("@Status", Status.Text);
                cmd.Parameters.AddWithValue("@ReasonOfStatusChangedToInvalid", ReasonOfStatusChangedToInvalidTextBox.Text);
                if (Status.Text == "Invalid")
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
                [AUTHORIZATION].[Staff ID],
                [STAFF].[Full Name],
                [AUTHORIZATION].[Auth No],
                [AUTHORIZATION].[Aircraft/Engine Type],
                [AUTHORIZATION].[Cat],
                [AUTHORIZATION].[Scope],
                [AUTHORIZATION].[Issue],
                [AUTHORIZATION].[Expiry],
                [AUTHORIZATION].[Type Of Issue],
                [AUTHORIZATION].[Status],
                [AUTHORIZATION].[Reason Of Invalid],
                [AUTHORIZATION].[Date Of Change]
                from [AUTHORIZATION] join [STAFF] on [AUTHORIZATION].[Staff ID] = [STAFF].[Staff ID]
                where [AUTHORIZATION].[Staff ID] = '" + StaffIDTextBox.Text + "'" +
                "order by [AUTHORIZATION].[Date Of Change] ASC";

                if (Status.Text == "Invalid" && !ReasonOfStatusChangedToInvalidTextBox.Text.Contains("Suspend")
                    && !ReasonOfStatusChangedToInvalidTextBox.Text.Contains("Suspended"))
                {
                    if (CatComboBox.Text == "A" && AircraftEngineTypeTextBox.Text.Contains("320"))
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[A 320]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (CatComboBox.Text == "A" && AircraftEngineTypeTextBox.Text.Contains("787"))
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[A 787]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }
 
                    if (CatComboBox.Text == "B1" && AircraftEngineTypeTextBox.Text.Contains("320"))
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[B1 320]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (CatComboBox.Text == "B1" && AircraftEngineTypeTextBox.Text.Contains("787"))
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[B1 787]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }

                    if (CatComboBox.Text == "B2" && AircraftEngineTypeTextBox.Text.Contains("320"))
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[B2 320]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (CatComboBox.Text == "B2" && AircraftEngineTypeTextBox.Text.Contains("787"))
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[B2 787]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }

                    if (CatComboBox.Text == "SR" && ScopeOfAuthorizationTextBox.Text.Contains("Metallic") && AircraftEngineTypeTextBox.Text.Contains("320"))
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[STRUCTURE METALLIC 320]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (CatComboBox.Text == "SR" && ScopeOfAuthorizationTextBox.Text.Contains("Metallic") && AircraftEngineTypeTextBox.Text.Contains("787"))
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[STRUCTURE METALLIC 787]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }

                    if (CatComboBox.Text == "SR" && ScopeOfAuthorizationTextBox.Text.Contains("Composite") && AircraftEngineTypeTextBox.Text.Contains("320"))
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[STRUCTURE COMPOSITE 320]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (CatComboBox.Text == "SR" && ScopeOfAuthorizationTextBox.Text.Contains("Composite") && AircraftEngineTypeTextBox.Text.Contains("787"))
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[STRUCTURE COMPOSITE 787]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }

                    if (CatComboBox.Text == "BSI" && ScopeOfAuthorizationTextBox.Text.Contains("CFM56"))
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[BSI CFM56]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (CatComboBox.Text == "BSI" && ScopeOfAuthorizationTextBox.Text.Contains("LEAP-1A"))
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[BSI LEAP-1A]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (CatComboBox.Text == "BSI" && ScopeOfAuthorizationTextBox.Text.Contains("V2500"))
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[BSI V2500]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (CatComboBox.Text == "BSI" && ScopeOfAuthorizationTextBox.Text.Contains("GENX"))
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[BSI GENX]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }

                    if (CatComboBox.Text == "CAB")
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[CAB]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }
      
                    if (CatComboBox.Text == "SI")
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[STORE INSPECTOR]', '')
                                where [Staff ID] = @StaffID", connection);
                        connection.Open();

                        cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);

                        cmd1.ExecuteNonQuery();

                        connection.Close();
                    }
                    if (CatComboBox.Text == "AUD")
                    {
                        SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] 
                        set [Job Title] = replace([Job Title], '[AUD]', '')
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
                MessageBox.Show("Wrong StaffID or Authorization No!");
            }
        }
        
        private void InsertButton_Click(object sender, EventArgs e)
        {
            if (StaffIDTextBox.Text != "")
            {
                string s0 = @"select * from [AUTHORIZATION] where [Staff ID] = '" + StaffIDTextBox.Text + "' and [Auth No] = '"
                    + AuthorizationNoTextBox.Text + "' and [Aircraft/Engine Type] = '" + AircraftEngineTypeTextBox.Text 
                    + "' and [Cat] = '" + CatComboBox.Text + "' and [Scope] = '" + ScopeOfAuthorizationTextBox.Text 
                    + "' and [Issue] = '" + DateOfIssue.Value.ToString("yyyy-MM-dd") + "' and [Expiry] = '" + DateOfExpiry.Value.ToString("yyyy-MM-dd") 
                    + "' and [Type Of Issue] = '" + TypeOfIssue.Text + "' and [Status] = '" + Status.Text
                    + "' and [Reason Of Invalid] = '" + ReasonOfStatusChangedToInvalidTextBox.Text 
                    + "'";
                if (GetData(s0).Tables[0].Rows.Count > 0)
                {
                    MessageBox.Show("The record has already existed!");
                }
                else
                {
                    if (CheckStaffID(StaffIDTextBox.Text) != "" && CheckAuthorizationNo(AuthorizationNoTextBox.Text) != "")
                    {
                        SqlCommand cmd = new SqlCommand(@"insert into [AUTHORIZATION]([Staff ID], [Auth No], [Aircraft/Engine Type]
                        , [Cat], [Scope], [Issue], [Expiry], [Type Of Issue]
                        , [Status], [Reason Of Invalid], [Date Of Change]) values(@StaffID, @AuthorizationNo
                        , @AircraftEngineType, @Cat, @ScopeOfAuthorization, @DateOfIssue, @DateOfExpiry
                        , @TypeOfIssue, @Status, @ReasonOfStatusChangeToInvalid, @DateOfChange)", connection);
                        connection.Open();
                        cmd.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                        cmd.Parameters.AddWithValue("@AuthorizationNo", AuthorizationNoTextBox.Text);
                        cmd.Parameters.AddWithValue("@AircraftEngineType", AircraftEngineTypeTextBox.Text);
                        cmd.Parameters.AddWithValue("@Cat", CatComboBox.Text);
                        cmd.Parameters.AddWithValue("@ScopeOfAuthorization", ScopeOfAuthorizationTextBox.Text);
                        cmd.Parameters.AddWithValue("@DateOfIssue", DateOfIssue.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@DateOfExpiry", DateOfExpiry.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@TypeOfIssue", TypeOfIssue.Text);
                        cmd.Parameters.AddWithValue("@Status", Status.Text);
                        cmd.Parameters.AddWithValue("@ReasonOfStatusChangeToInvalid", ReasonOfStatusChangedToInvalidTextBox.Text);
                        cmd.Parameters.AddWithValue("@DateOfChange", System.Data.SqlTypes.SqlDateTime.Null);

                        cmd.ExecuteNonQuery();
                        connection.Close();
                        //MessageBox.Show("Insert Successfully");
                        //string s = @"select * from [AUTHORIZATION] where [Staff ID] = '" + StaffIDTextBox.Text + "';";

                        string s = @"select
                            [AUTHORIZATION].[Staff ID],
                            [STAFF].[Full Name],
                            [AUTHORIZATION].[Auth No],
                            [AUTHORIZATION].[Aircraft/Engine Type],
                            [AUTHORIZATION].[Cat],
                            [AUTHORIZATION].[Scope],
                            [AUTHORIZATION].[Issue],
                            [AUTHORIZATION].[Expiry],
                            [AUTHORIZATION].[Type Of Issue],
                            [AUTHORIZATION].[Status],
                            [AUTHORIZATION].[Reason Of Invalid],
                            [AUTHORIZATION].[Date Of Change]
                            from [AUTHORIZATION] join [STAFF] on [AUTHORIZATION].[Staff ID] = [STAFF].[Staff ID]
                            where [AUTHORIZATION].[Staff ID] = '" + StaffIDTextBox.Text + "' " +
                            "order by [AUTHORIZATION].[Date Of Change] ASC";

                        if (CatComboBox.Text == "A" && AircraftEngineTypeTextBox.Text.Contains("320"))
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%A 320%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[A 320]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (Status.Text == "Valid" && TypeOfIssue.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, A_320);
                            }
                        }
                        if (CatComboBox.Text == "A" && AircraftEngineTypeTextBox.Text.Contains("787"))
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%A 787%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[A 787]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (Status.Text == "Valid" && TypeOfIssue.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, A_787);
                            }
                        }

                        if (CatComboBox.Text == "B1" && AircraftEngineTypeTextBox.Text.Contains("320"))
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%B1 320%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[B1 320]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (Status.Text == "Valid" && TypeOfIssue.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, B1_320);
                            }
                        }
                        if (CatComboBox.Text == "B1" && AircraftEngineTypeTextBox.Text.Contains("787"))
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%B1 787%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[B1 787]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (Status.Text == "Valid" && TypeOfIssue.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, B1_787);
                            }
                        }

                        if (CatComboBox.Text == "B2" && AircraftEngineTypeTextBox.Text.Contains("320"))
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%B2 320%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[B2 320]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (Status.Text == "Valid" && TypeOfIssue.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, B2_320);
                            }
                        }
                        if (CatComboBox.Text == "B2" && AircraftEngineTypeTextBox.Text.Contains("787"))
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%B2 787%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[B2 787]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (Status.Text == "Valid" && TypeOfIssue.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, B2_787);
                            }
                        }

                        if (CatComboBox.Text == "SR" && ScopeOfAuthorizationTextBox.Text.Contains("Metallic")
                            && AircraftEngineTypeTextBox.Text.Contains("320"))
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%STRUCTURE METALLIC 320%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[STRUCTURE METALLIC 320]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (Status.Text == "Valid" && TypeOfIssue.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, Structure_Metallic_320);
                            }
                        }
                        if (CatComboBox.Text == "SR" && ScopeOfAuthorizationTextBox.Text.Contains("Composite")
                            && AircraftEngineTypeTextBox.Text.Contains("320"))
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%STRUCTURE COMPOSITE 320%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[STRUCTURE COMPOSITE 320]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (Status.Text == "Valid" && TypeOfIssue.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, Structure_Composite_320);
                            }
                        }
                        if (CatComboBox.Text == "SR" && ScopeOfAuthorizationTextBox.Text.Contains("Metallic")
                            && AircraftEngineTypeTextBox.Text.Contains("787"))
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%STRUCTURE METALLIC 787%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[STRUCTURE METALLIC 787]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (Status.Text == "Valid" && TypeOfIssue.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, Structure_Metallic_787);
                            }
                        }
                        if (CatComboBox.Text == "SR" && ScopeOfAuthorizationTextBox.Text.Contains("Composite")
                            && AircraftEngineTypeTextBox.Text.Contains("787"))
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%STRUCTURE COMPOSITE 787%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[STRUCTURE COMPOSITE 787]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (Status.Text == "Valid" && TypeOfIssue.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, Structure_Composite_787);
                            }
                        }

                        if (CatComboBox.Text == "BSI" && ScopeOfAuthorizationTextBox.Text.Contains("CFM56"))
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%BSI CFM56%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[BSI CFM56]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (Status.Text == "Valid" && TypeOfIssue.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, BSI_CFM56);
                            }
                        }
                        if (CatComboBox.Text == "BSI" && ScopeOfAuthorizationTextBox.Text.Contains("LEAP-1A"))
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%BSI LEAP-1A%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[BSI LEAP-1A]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (Status.Text == "Valid" && TypeOfIssue.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, BSI_LEAP1A);
                            }
                        }
                        if (CatComboBox.Text == "BSI" && ScopeOfAuthorizationTextBox.Text.Contains("V2500"))
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%BSI V2500%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[BSI V2500]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (Status.Text == "Valid" && TypeOfIssue.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, BSI_V2500);
                            }
                        }
                        if (CatComboBox.Text == "BSI" && ScopeOfAuthorizationTextBox.Text.Contains("GENX"))
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%BSI GENX%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[BSI GENX]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (Status.Text == "Valid" && TypeOfIssue.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, BSI_GENX);
                            }
                        }

                        if (CatComboBox.Text == "CAB")
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%CAB%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[CAB]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (Status.Text == "Valid" && TypeOfIssue.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, CAB);
                            }
                        }


                        if (CatComboBox.Text == "SI")
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%STORE INSPECTOR%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[STORE INSPECTOR]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (Status.Text == "Valid" && TypeOfIssue.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, StoreInspector);
                            }
                        }
                        if (CatComboBox.Text == "AUD")
                        {
                            string s2 = @"Select * from [JOB TITLE] where [Staff ID] = '" + StaffIDTextBox.Text + "'" +
                                        " and [Job Title] like '%AUD%'";

                            DataTable dt = GetData(s2).Tables[0];
                            if (dt.Rows.Count < 1)
                            {
                                SqlCommand cmd1 = new SqlCommand(@"update [JOB TITLE] set [Job Title] = [Job Title] + @JobTitle
                                where [Staff ID] = @StaffID", connection);
                                connection.Open();

                                cmd1.Parameters.AddWithValue("@StaffID", StaffIDTextBox.Text);
                                cmd1.Parameters.AddWithValue("@JobTitle", "[AUD]");

                                cmd1.ExecuteNonQuery();

                                connection.Close();
                            }
                            if (Status.Text == "Valid" && TypeOfIssue.Text == "Initial")
                            {
                                InsertQualification(StaffIDTextBox.Text, AUD);
                            }
                        }
                        ShowData(s);

                        MessageBox.Show("Insert Successfully");
                    }
                    else if (CheckStaffID(StaffIDTextBox.Text) == "")
                    {
                        MessageBox.Show("The Staff ID you filled does not exist!");
                    }
                    else if (CheckAuthorizationNo(AuthorizationNoTextBox.Text) == "")
                    {
                        MessageBox.Show("The Authorization you filled does not exist!");
                    }
                }
            }
                        
        }

        private void advancedDataGridView_EditAuthorizationForm_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (advancedDataGridView_EditAuthorizationForm.Rows.Count > 0)
            {
                DateOfIssue.CustomFormat = "dd-MMM-yy";
                DateOfExpiry.CustomFormat = "dd-MMM-yy";
                DateOfChange.CustomFormat = " ";
                int row = advancedDataGridView_EditAuthorizationForm.CurrentCell.RowIndex;

                StaffIDTextBox.Text = advancedDataGridView_EditAuthorizationForm.Rows[row].Cells["Staff ID"].Value.ToString();
                AuthorizationNoTextBox.Text = advancedDataGridView_EditAuthorizationForm.Rows[row].Cells["Auth No"].Value.ToString();
                AircraftEngineTypeTextBox.Text = advancedDataGridView_EditAuthorizationForm.Rows[row].Cells["Aircraft/Engine Type"].Value.ToString();
                CatComboBox.Text = advancedDataGridView_EditAuthorizationForm.Rows[row].Cells["Cat"].Value.ToString();
                ScopeOfAuthorizationTextBox.Text = advancedDataGridView_EditAuthorizationForm.Rows[row].Cells["Scope"].Value.ToString();

                DateOfIssue.Text = advancedDataGridView_EditAuthorizationForm.Rows[row].Cells["Issue"].Value.ToString();

                DateOfExpiry.Text = advancedDataGridView_EditAuthorizationForm.Rows[row].Cells["Expiry"].Value.ToString();

                TypeOfIssue.Text = advancedDataGridView_EditAuthorizationForm.Rows[row].Cells["Type Of Issue"].Value.ToString();
                Status.Text = advancedDataGridView_EditAuthorizationForm.Rows[row].Cells["Status"].Value.ToString();
                ReasonOfStatusChangedToInvalidTextBox.Text = advancedDataGridView_EditAuthorizationForm.Rows[row].Cells["Reason Of Invalid"].Value.ToString();

                //DateOfChange.Text = advancedDataGridView_EditAuthorizationForm.Rows[row].Cells["Date OF Change"].Value.ToString();
            }

        }

        private void ShowAllAuthorizationButton_Click(object sender, EventArgs e)
        {
            ShowData(GetAuthorization_query);           
        }

        private void EditAuthorizationForm_Click(object sender, EventArgs e)
        {
            this.ActiveControl = null;

            StaffIDTextBox.Text = "";
            AuthorizationNoTextBox.Text = "";
            AircraftEngineTypeTextBox.Text = "";
            CatComboBox.Text = "";
            ScopeOfAuthorizationTextBox.Text = "";
            TypeOfIssue.Text = "";
            Status.Text = "";
            ReasonOfStatusChangedToInvalidTextBox.Text = "";
            DateOfIssue.CustomFormat = " ";
            DateOfExpiry.CustomFormat = " ";
            DateOfChange.CustomFormat = " ";
        }

        private void DateOfIssue_ValueChanged(object sender, EventArgs e)
        {
            DateOfIssue.CustomFormat = "dd-MMM-yy";
        }

        private void DateOfExpiry_ValueChanged(object sender, EventArgs e)
        {
            DateOfExpiry.CustomFormat = "dd-MMM-yy";
        }

        private void DateOfChange_ValueChanged(object sender, EventArgs e)
        {
            DateOfChange.CustomFormat = "dd-MMM-yy";
        }

        private void AutoInsertQualificationButton_Click(object sender, EventArgs e)
        {

        }
    }
}
