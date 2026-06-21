using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using Spire.Xls;
using System.IO;
using ADGV;

namespace AMOEM
{
    public partial class ExpiryForm : Form
    {
        public ExpiryForm()
        {
            InitializeComponent();
		}

        private BindingSource bindingSource1 = new BindingSource();
        private BindingSource bindingSource2 = new BindingSource();
        private BindingSource bindingSource3 = new BindingSource();
		private BindingSource bindingSource4 = new BindingSource();
		private BindingSource bindingSource5 = new BindingSource();
		private BindingSource bindingSource6 = new BindingSource();
		private BindingSource bindingSource7 = new BindingSource();
		private BindingSource bindingSource8 = new BindingSource();
		private BindingSource bindingSource9 = new BindingSource();
		private BindingSource bindingSource10 = new BindingSource();
		private BindingSource bindingSource11 = new BindingSource();
		private BindingSource bindingSource12 = new BindingSource();
		private string GetAuthoExpiry_query = @"select [STAFF].[Staff ID]
		, [STAFF].[Full Name]
		, [AUTHORIZATION].[Auth No]
		, [AUTHORIZATION].[Aircraft/Engine Type]
		, [AUTHORIZATION].[Cat]
		, [AUTHORIZATION].[Scope]
		, [AUTHORIZATION].[Issue]
		, [AUTHORIZATION].[Expiry]
		, [AUTHORIZATION].[Type Of Issue]
		, [AUTHORIZATION].[Status]
		, [AUTHORIZATION].[Reason Of Invalid]
		, [AUTHORIZATION].[Date Of Change]
		, DATEDIFF(day, GETDATE(), [AUTHORIZATION].[Expiry]) as [Day Left]
         from [AUTHORIZATION]
        inner join [STAFF] on [STAFF].[Staff ID] = [AUTHORIZATION].[Staff ID]
        where [AUTHORIZATION].[Status] = 'Valid'
        and [STAFF].[Status] = 'Working'
		and [AUTHORIZATION].[Expiry] < '"; //insert expiry date later
        private string GetLicenceExpiry_query = @"select [STAFF].[Staff ID]
		, [STAFF].[Full Name]
		, [LICENCE].[Licence No]
		, [LICENCE].[Aircraft/Engine Type]
		, [LICENCE].[Cat]
		, [LICENCE].[Issue]
		, [LICENCE].[Expiry]
		, [LICENCE].[Remark]
		, DATEDIFF(day, GETDATE(), [LICENCE].[Expiry]) as [Day Left]
        from [LICENCE]
        inner join [STAFF] on [STAFF].[Staff ID] = [LICENCE].[Staff ID]
        where [LICENCE].[Remark] = 'Current'
        and [STAFF].[Status] = 'Working'
		and [LICENCE].[Expiry] < '"; //insert expiry date later
		/*private string GetQualificationExpiry_query = @"select distinct [QUALIFICATION].[Staff ID]
        ,[STAFF].[Full Name]
        ,[QUALIFICATION].[Recurrent Training Required]
        ,[QUALIFICATION].[Last Train]
        ,[QUALIFICATION].[Expiry]
        ,[QUALIFICATION].[Proof]
        , DATEDIFF(day, GETDATE(), [QUALIFICATION].[Expiry]) as [Day Left]
        from [QUALIFICATION]
        join [STAFF] on [QUALIFICATION].[Staff ID] = STAFF.[Staff ID]
        where  (DATEDIFF(day, GETDATE(), [QUALIFICATION].[Expiry]) < 60)
        and [STAFF].[Status] = 'Working'";*/

		private string GetQualificationExpiry_query = @"Select 
			QUALIFICATION.[Staff ID],
			STAFF.[Full Name],
			QUALIFICATION.[Recurrent Training Required],
			QUALIFICATION.[Last Train],
			QUALIFICATION.[Expiry],
			QUALIFICATION.Proof,
			DATEDIFF(day, GETDATE(), [QUALIFICATION].[Expiry]) as [Day Left]
			from
			QUALIFICATION join [JOB TITLE]
			on
			QUALIFICATION.[Staff ID] = [JOB TITLE].[Staff ID]
			join STAFF on QUALIFICATION.[Staff ID] = [STAFF].[Staff ID]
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
		                or QUALIFICATION.[Recurrent Training Required] = 'Ground Handling')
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
		                ( QUALIFICATION.[Recurrent Training Required] = 'Aviation Security (Group2)'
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
			AND STAFF.[Status] = 'Working'
			AND Expiry < '"; //insert Expiry later
		private string GetJobExpiry_query = @"select [STAFF].[Staff ID]
		, [STAFF].[Full Name]
		, [QUALIFIED JOB].[Job Position]
		, [QUALIFIED JOB].[Ref No]
		, [QUALIFIED JOB].[Aircraft/Engine Type]
		, [QUALIFIED JOB].[Detail Of Approved Function]
		, [QUALIFIED JOB].[Issue]
		, [QUALIFIED JOB].[Expiry]
		, [QUALIFIED JOB].[Status]
		, [QUALIFIED JOB].[Reason Of Invalid]
		, [QUALIFIED JOB].[Date Of Change]
		, [QUALIFIED JOB].[Type of Issue]
		, DATEDIFF(day, GETDATE(), [QUALIFIED JOB].[Expiry]) as [Day Left]
         from [QUALIFIED JOB]
        inner join [STAFF] on [STAFF].[Staff ID] = [QUALIFIED JOB].[Staff ID]
        where [QUALIFIED JOB].[Status] = 'Valid'
        and [STAFF].[Status] = 'Working'
		and [QUALIFIED JOB].[Expiry] < '"; //insert expiry date later
										   //DATEADD(DAY, 60, GETDATE())
		private string GetContractor_query = @"SELECT 
    [Contractor].[ApprovalNumber],
    [Contractor].[Organisation],
    [Contractor].[Address],
    [Contractor].[Type],
    [Contractor].[ScopeOfApproval],
    [Contractor].[Contact],
    [Contractor].[IssueDate],
    [Contractor].[ExpiryDate],
    [Contractor].[Status],
    [Contractor].[ReasonOfInvalid],
    DATEDIFF(day, GETDATE(), [Contractor].[ExpiryDate]) AS [Day Left]
    FROM [Contractor]
    WHERE [Contractor].[Status] = 'Valid'
    AND [Contractor].[ExpiryDate] <' ";

		private string GetCAR_query = @"SELECT 
    [CAR].[Auditee name],
    [CAR].[CAR No.],
    [CAR].[Report No.],
    [CAR].[Non-conformity Desc.],
    [CAR].[Level],
    [CAR].[NC Cause],
    [CAR].[Classification],
    [CAR].[Raising date],
    [CAR].[Expiry],
    [CAR].[Status],
    [CAR].[Close date],
    DATEDIFF(day, GETDATE(), [CAR].[Expiry]) AS [Day Left]
    FROM [CAR]
    WHERE [CAR].[Status] = 'Opening'
    AND [CAR].[Expiry] <' ";

	private string GetIR_query = @"SELECT 
    [IR].[IR No],
    [IR].[Date of report],
    [IR].[Source],
    [IR].[Subject],
    [IR].[NC Cause],
    [IR].[Classification],
    [IR].[Status],
    [IR].[Closed date]
    FROM [IR]
    WHERE [IR].[Status] = 'Opening' ";


		private string GetMOR_query = @"SELECT 
     [MOR].[MOR No],
    [MOR].[Occurrence description],
    [MOR].[Date of report],
    [MOR].[Report by],
    [MOR].[Cat],
    [MOR].[Deadline],
    [MOR].[Status],
    [MOR].[Closed date],
    DATEDIFF(day, GETDATE(), [MOR].[Deadline]) AS [Day Left]
    FROM [MOR]
    WHERE [MOR].[Status] = 'Opening'
    AND [MOR].[Deadline] <'";

		private string GetQN_query = @"SELECT 
    [QN].[QN No],
    [QN].[Subject],
    [QN].[Applicability],
    [QN].[Issue date],
    [QN].[R&S Deadline],
     [QN].[Status]
    FROM [QN]
    WHERE [QN].[Status] = 'Opening' ";

		private string GetConcession_query = @"SELECT 
     [CONCESSION].[Concession No],
    [CONCESSION].[Detail],
    [CONCESSION].[Requested by],
    [CONCESSION].[Approved by],
    [CONCESSION].[Request date],
    [CONCESSION].[Expired date],
    [CONCESSION].[Status],
    [CONCESSION].[Closed date],
    DATEDIFF(day, GETDATE(), [CONCESSION].[Expired date]) AS [Day Left]
    FROM [CONCESSION]
    WHERE [CONCESSION].[Status] = 'Opening'
    AND [CONCESSION].[Expired date] <'";

		private string GetChangeManagement_query = @"SELECT 
    [Change Management].[Change Assessment Report No],
    [Change Management].[Report by],
    [Change Management].[Change Description],
    [Change Management].[Assessment],
    [Change Management].[HIRA Related],
    [Change Management].[Action taken],
    [Change Management].[Status],
    [Change Management].[Due date],
[Change Management].[Closed date],
    DATEDIFF(day, GETDATE(), [Change Management].[Due date]) AS [Day Left]
    FROM [Change Management]
    WHERE [Change Management].[Status] = 'Opening'
    AND [Change Management].[Due date] <'";

		private string GetHIRA_query = @"SELECT 
    [HIRA].[HIRA No],
    [HIRA].[Department related],
    [HIRA].[Safety event],
    [HIRA].[Identified hazard],
    [HIRA].[Risk index],
    [HIRA].[Risk tolerability],
    [HIRA].[Action code],
    [HIRA].[Mitigation],
    [HIRA].[Responsible],
    [HIRA].[Status],
    [HIRA].[Due date],
[HIRA].[Closed date],
    DATEDIFF(day, GETDATE(), [HIRA].[Due date]) AS [Day Left]
    FROM [HIRA]
    WHERE [HIRA].[Status] = 'Opening'
    AND [HIRA].[Due date] <'";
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


        
        // Sort and Filter ADGV 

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

        private void advancedDataGridView2_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource2.Sort = this.advancedDataGridView2.SortString;
            label2.Text = string.Format("Total rows: {0}", bindingSource2.List.Count);

        }

        private void advancedDataGridView2_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource2.Filter = this.advancedDataGridView2.FilterString;
            label2.Text = string.Format("Total rows: {0}", bindingSource2.List.Count);

        }

        private void advancedDataGridView3_SortStringChanged(object sender, EventArgs e)
        {
            this.bindingSource3.Sort = this.advancedDataGridView3.SortString;
            label3.Text = string.Format("Total rows: {0}", bindingSource3.List.Count);

        }

        private void advancedDataGridView3_FilterStringChanged(object sender, EventArgs e)
        {
            this.bindingSource3.Filter = this.advancedDataGridView3.FilterString;
            label3.Text = string.Format("Total rows: {0}", bindingSource3.List.Count);

        }

		private void advancedDataGridView4_SortStringChanged(object sender, EventArgs e)
		{
			this.bindingSource4.Sort = this.advancedDataGridView4.SortString;
			label5.Text = string.Format("Total rows: {0}", bindingSource4.List.Count);

		}

		private void advancedDataGridView4_FilterStringChanged(object sender, EventArgs e)
		{
			this.bindingSource4.Filter = this.advancedDataGridView4.FilterString;
			label5.Text = string.Format("Total rows: {0}", bindingSource4.List.Count);

		}

		private void advancedDataGridView5_SortStringChanged(object sender, EventArgs e)
		{
			this.bindingSource5.Sort = this.advancedDataGridView5.SortString;
			label6.Text = string.Format("Total rows: {0}", bindingSource5.List.Count);

		}

		private void advancedDataGridView5_FilterStringChanged(object sender, EventArgs e)
		{
			this.bindingSource5.Filter = this.advancedDataGridView5.FilterString;
			label6.Text = string.Format("Total rows: {0}", bindingSource5.List.Count);

		}

		private void advancedDataGridView6_SortStringChanged(object sender, EventArgs e)
		{
			this.bindingSource6.Sort = this.advancedDataGridView6.SortString;
			label7.Text = string.Format("Total rows: {0}", bindingSource6.List.Count);

		}

		private void advancedDataGridView6_FilterStringChanged(object sender, EventArgs e)
		{
			this.bindingSource6.Filter = this.advancedDataGridView6.FilterString;
			label7.Text = string.Format("Total rows: {0}", bindingSource6.List.Count);

		}

		private void advancedDataGridView7_SortStringChanged(object sender, EventArgs e)
		{
			this.bindingSource7.Sort = this.advancedDataGridView7.SortString;
			label8.Text = string.Format("Total rows: {0}", bindingSource7.List.Count);

		}

		private void advancedDataGridView7_FilterStringChanged(object sender, EventArgs e)
		{
			this.bindingSource7.Filter = this.advancedDataGridView7.FilterString;
			label8.Text = string.Format("Total rows: {0}", bindingSource7.List.Count);

		}

		private void advancedDataGridView8_SortStringChanged(object sender, EventArgs e)
		{
			this.bindingSource8.Sort = this.advancedDataGridView8.SortString;
			label9.Text = string.Format("Total rows: {0}", bindingSource8.List.Count);

		}

		private void advancedDataGridView8_FilterStringChanged(object sender, EventArgs e)
		{
			this.bindingSource8.Filter = this.advancedDataGridView8.FilterString;
			label9.Text = string.Format("Total rows: {0}", bindingSource8.List.Count);

		}

		private void advancedDataGridView9_SortStringChanged(object sender, EventArgs e)
		{
			this.bindingSource9.Sort = this.advancedDataGridView9.SortString;
			label10.Text = string.Format("Total rows: {0}", bindingSource9.List.Count);

		}

		private void advancedDataGridView9_FilterStringChanged(object sender, EventArgs e)
		{
			this.bindingSource9.Filter = this.advancedDataGridView9.FilterString;
			label10.Text = string.Format("Total rows: {0}", bindingSource9.List.Count);

		}

		private void advancedDataGridView10_SortStringChanged(object sender, EventArgs e)
		{
			this.bindingSource10.Sort = this.advancedDataGridView10.SortString;
			label11.Text = string.Format("Total rows: {0}", bindingSource10.List.Count);

		}

		private void advancedDataGridView10_FilterStringChanged(object sender, EventArgs e)
		{
			this.bindingSource10.Filter = this.advancedDataGridView10.FilterString;
			label11.Text = string.Format("Total rows: {0}", bindingSource10.List.Count);

		}

		private void advancedDataGridView11_SortStringChanged(object sender, EventArgs e)
		{
			this.bindingSource11.Sort = this.advancedDataGridView11.SortString;
			label12.Text = string.Format("Total rows: {0}", bindingSource11.List.Count);

		}

		private void advancedDataGridView11_FilterStringChanged(object sender, EventArgs e)
		{
			this.bindingSource11.Filter = this.advancedDataGridView11.FilterString;
			label12.Text = string.Format("Total rows: {0}", bindingSource11.List.Count);

		}


		private void advancedDataGridView12_SortStringChanged(object sender, EventArgs e)
		{
			this.bindingSource12.Sort = this.advancedDataGridView12.SortString;
			label13.Text = string.Format("Total rows: {0}", bindingSource12.List.Count);

		}

		private void advancedDataGridView12_FilterStringChanged(object sender, EventArgs e)
		{
			this.bindingSource12.Filter = this.advancedDataGridView12.FilterString;
			label13.Text = string.Format("Total rows: {0}", bindingSource12.List.Count);

		}
		// Get Incoming Expiry


		private void PrintToExcelButton_Click(object sender, EventArgs e)
        {

            Workbook wb = new Workbook();
			Worksheet ws1 = wb.Worksheets.Add("Authorization Expiry");
			Worksheet ws2 = wb.Worksheets.Add("Licence Expiry");
			Worksheet ws3 = wb.Worksheets.Add("Continuation Training Expiry");
			Worksheet ws4 = wb.Worksheets.Add("Qualified Job Expiry");
			Worksheet ws5 = wb.Worksheets.Add("Contractor_Supplier Expiry");
			Worksheet ws6 = wb.Worksheets.Add("CAR Expiry");
			Worksheet ws7 = wb.Worksheets.Add("IR Opening");
			Worksheet ws8 = wb.Worksheets.Add("MOR Expiry");
			Worksheet ws9 = wb.Worksheets.Add("QN Opening");
			Worksheet ws10 = wb.Worksheets.Add("Concession Expiry");
			Worksheet ws11 = wb.Worksheets.Add("Change Management Expiry");
			Worksheet ws12 = wb.Worksheets.Add("HIRA Expiry");
			//Worksheet ws4 = wb.Worksheets[3];

			//Create datatable from the dataset
			var datestring = Expiry.Value.ToString("yyyy-MM-dd");
			DataTable dataTable1 = new DataTable();
			dataTable1 = GetData(GetAuthoExpiry_query + datestring + "'").Tables[0];
            DataTable dataTable2 = new DataTable();
            dataTable2 = GetData(GetLicenceExpiry_query + datestring + "'").Tables[0];
            DataTable dataTable3 = new DataTable();
            dataTable3 = GetData(GetQualificationExpiry_query + datestring + "'").Tables[0];
			DataTable dataTable4 = new DataTable();
			dataTable4 = GetData(GetJobExpiry_query + datestring + "'").Tables[0];
			DataTable dataTable5 = new DataTable();
			dataTable5 = GetData(GetContractor_query + datestring + "'").Tables[0];
			DataTable dataTable6 = new DataTable();
			dataTable6 = GetData(GetCAR_query + datestring + "'").Tables[0];
			DataTable dataTable7 = new DataTable();
			dataTable7 = GetData(GetIR_query).Tables[0];
			DataTable dataTable8 = new DataTable();
			dataTable8 = GetData(GetMOR_query + datestring + "'").Tables[0];
			DataTable dataTable9 = new DataTable();
			dataTable9 = GetData(GetQN_query).Tables[0];
			DataTable dataTable10 = new DataTable();
			dataTable10 = GetData(GetConcession_query + datestring + "'").Tables[0];
			DataTable dataTable11 = new DataTable();
			dataTable11 = GetData(GetChangeManagement_query + datestring + "'").Tables[0];
			DataTable dataTable12 = new DataTable();
			dataTable12 = GetData(GetHIRA_query + datestring + "'").Tables[0];
			ws1.InsertDataTable( dataTable1, true, 1, 1);
            ws2.InsertDataTable(dataTable2, true, 1, 1);
            ws3.InsertDataTable(dataTable3, true, 1, 1);
			ws4.InsertDataTable(dataTable4, true, 1, 1);
			ws5.InsertDataTable(dataTable5, true, 1, 1);
			ws6.InsertDataTable(dataTable6, true, 1, 1);
			ws7.InsertDataTable(dataTable7, true, 1, 1);
			ws8.InsertDataTable(dataTable8, true, 1, 1);
			ws9.InsertDataTable(dataTable9, true, 1, 1);
			ws10.InsertDataTable(dataTable10, true, 1, 1);
			ws11.InsertDataTable(dataTable11, true, 1, 1);
			ws12.InsertDataTable(dataTable12, true, 1, 1);
			//	ws1.Name = "Authorization Expiry";
			//   ws2.Name = "Licence Expiry";
			// ws3.Name = "Qualification Expiry";
			//ws4.Name = "Qualified Job Expiry";
			//	ws5.Name = "Contractor_Supplier Expiry";
			//ws6.Name = "CAR Expiry";
			//ws7.Name = "IR Opening";
			//	ws8.Name = "MOR Expiry";
			//	ws9.Name = "QN Opening";
			//	ws10.Name = "Concession Expiry";
			//	ws11.Name = "Change Management Expiry";

			ws1.Range["A1:K1"].Style.Font.IsBold = true;
            ws2.Range["A1:I1"].Style.Font.IsBold = true;
            ws3.Range["A1:G1"].Style.Font.IsBold = true;
			ws4.Range["A1:M1"].Style.Font.IsBold = true;
			ws5.Range["A1:J1"].Style.Font.IsBold = true;
			ws6.Range["A1:L1"].Style.Font.IsBold = true;
			ws7.Range["A1:H1"].Style.Font.IsBold = true;
			ws8.Range["A1:I1"].Style.Font.IsBold = true;
			ws9.Range["A1:F1"].Style.Font.IsBold = true;
			ws10.Range["A1:I1"].Style.Font.IsBold = true;
			ws11.Range["A1:J1"].Style.Font.IsBold = true;
			ws12.Range["A1:M1"].Style.Font.IsBold = true;

			ws1.AllocatedRange.AutoFitColumns();
            ws2.AllocatedRange.AutoFitColumns();
            ws3.AllocatedRange.AutoFitColumns();
			ws4.AllocatedRange.AutoFitColumns();
			ws5.AllocatedRange.AutoFitColumns();
			ws6.AllocatedRange.AutoFitColumns();
			ws7.AllocatedRange.AutoFitColumns();
			ws8.AllocatedRange.AutoFitColumns();
			ws9.AllocatedRange.AutoFitColumns();
			ws10.AllocatedRange.AutoFitColumns();
			ws11.AllocatedRange.AutoFitColumns();
			ws12.AllocatedRange.AutoFitColumns();
			string AMOEM_path = "C:\\AMOEM Documents";
            if (Directory.Exists(AMOEM_path))
            {
                wb.SaveToFile(@"C:\AMOEM Documents\IncomingExpiryDueDate" + datestring + ".xlsx", Spire.Xls.ExcelVersion.Version2010);
            }
            else
            {
                Directory.CreateDirectory("C:\\AMOEM Documents");
                wb.SaveToFile(@"C:\AMOEM Documents\IncomingExpiryDueDate" + datestring + ".xlsx", Spire.Xls.ExcelVersion.Version2010);
            }
            
            MessageBox.Show("Exported to C:\\AMOEM Documents\\IncomingExpiryDueDate" + datestring + ".xlsx");
            System.Diagnostics.Process.Start(@"C:\AMOEM Documents\IncomingExpiryDueDate" + datestring + ".xlsx");

        }

 /*       private void ExpiryForm_Load(object sender, EventArgs e)
        {
            this.ActiveControl = null;
            int current_tab = tabControl1.SelectedIndex;
			var datestring = Expiry.Value.ToString("yyyy-MM-dd");
			if (current_tab == 0)
            {
				advancedDataGridView1.ClearFilter();
				bindingSource1.RemoveFilter();
                advancedDataGridView1.Columns.Clear();
                advancedDataGridView1.DataSource = GetData(GetAuthoExpiry_query + datestring + "'").Tables[0];
                bindingSource1.DataSource = advancedDataGridView1.DataSource;
                label1.Text = string.Format("Total rows: {0}", this.bindingSource1.List.Count);
            }
            else if (current_tab == 1)
            {
				advancedDataGridView2.ClearFilter();
				bindingSource2.RemoveFilter();
                advancedDataGridView2.Columns.Clear();
                advancedDataGridView2.DataSource = GetData(GetLicenceExpiry_query + datestring + "'").Tables[0];
                bindingSource2.DataSource = advancedDataGridView2.DataSource;
                label2.Text = string.Format("Total rows: {0}", this.bindingSource2.List.Count);
            }
            else if (current_tab == 2)
            {
				advancedDataGridView3.ClearFilter();
				bindingSource3.RemoveFilter();
                advancedDataGridView3.Columns.Clear();
                advancedDataGridView3.DataSource = GetData(GetQualificationExpiry_query + datestring + "'").Tables[0];
                bindingSource3.DataSource = advancedDataGridView3.DataSource;
                label3.Text = string.Format("Total rows: {0}", this.bindingSource3.List.Count);
            }
			else if (current_tab == 3)
			{
				advancedDataGridView4.ClearFilter();
				bindingSource4.RemoveFilter();
				advancedDataGridView4.Columns.Clear();
				advancedDataGridView4.DataSource = GetData(GetJobExpiry_query + datestring + "'").Tables[0];
				bindingSource4.DataSource = advancedDataGridView4.DataSource;
				label5.Text = string.Format("Total rows: {0}", this.bindingSource4.List.Count);
			}
			else if (current_tab == 4) // Tab Contractor
			{
				advancedDataGridView5.ClearFilter();
				bindingSource5.RemoveFilter();
				advancedDataGridView5.Columns.Clear();
				advancedDataGridView5.DataSource = GetData(GetContractor_query + datestring + "'").Tables[0];
				bindingSource5.DataSource = advancedDataGridView5.DataSource;
				label6.Text = string.Format("Total rows: {0}", this.bindingSource5.List.Count);
			}
			else if (current_tab == 5) // Tab CAR
			{
				advancedDataGridView6.ClearFilter();
				bindingSource6.RemoveFilter();
				advancedDataGridView6.Columns.Clear();
				advancedDataGridView6.DataSource = GetData(GetCAR_query + datestring + "'").Tables[0];
				bindingSource6.DataSource = advancedDataGridView6.DataSource;
				label7.Text = string.Format("Total rows: {0}", this.bindingSource6.List.Count);
			}
			else if (current_tab == 6) // Tab IR
			{
				advancedDataGridView7.ClearFilter();
				bindingSource7.RemoveFilter();
				advancedDataGridView7.Columns.Clear();
				advancedDataGridView7.DataSource = GetData(GetIR_query).Tables[0];
				bindingSource7.DataSource = advancedDataGridView7.DataSource;
				label8.Text = string.Format("Total rows: {0}", this.bindingSource7.List.Count);
			}
			else if (current_tab == 7) // Tab MOR
			{
				advancedDataGridView8.ClearFilter();
				bindingSource8.RemoveFilter();
				advancedDataGridView8.Columns.Clear();
				advancedDataGridView8.DataSource = GetData(GetMOR_query + datestring + "'").Tables[0];
				bindingSource8.DataSource = advancedDataGridView8.DataSource;
				label9.Text = string.Format("Total rows: {0}", this.bindingSource8.List.Count);
			}
			else if (current_tab == 8) // Tab QN
			{
				advancedDataGridView9.ClearFilter();
				bindingSource9.RemoveFilter();
				advancedDataGridView9.Columns.Clear();
				advancedDataGridView9.DataSource = GetData(GetQN_query).Tables[0];
				bindingSource9.DataSource = advancedDataGridView9.DataSource;
				label10.Text = string.Format("Total rows: {0}", this.bindingSource9.List.Count);
			}

			
		}

		private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int current_tab = tabControl1.SelectedIndex;
			var datestring = Expiry.Value.ToString("yyyy-MM-dd");
			if (current_tab == 0)
            {
				advancedDataGridView1.ClearFilter();
				bindingSource1.RemoveFilter();
                advancedDataGridView1.Columns.Clear();
                advancedDataGridView1.DataSource = GetData(GetAuthoExpiry_query + datestring + "'").Tables[0];
                bindingSource1.DataSource = advancedDataGridView1.DataSource;
                label1.Text = string.Format("Total rows: {0}", this.bindingSource1.List.Count);
            }
            else if (current_tab == 1)
            {
				advancedDataGridView2.ClearFilter();
				bindingSource2.RemoveFilter();
                advancedDataGridView2.Columns.Clear();
                advancedDataGridView2.DataSource = GetData(GetLicenceExpiry_query + datestring + "'").Tables[0];
                bindingSource2.DataSource = advancedDataGridView2.DataSource;
                label2.Text = string.Format("Total rows: {0}", this.bindingSource2.List.Count);
            }
            else if (current_tab == 2)
            {
				advancedDataGridView3.ClearFilter();
				bindingSource3.RemoveFilter();
                advancedDataGridView3.Columns.Clear();
                advancedDataGridView3.DataSource = GetData(GetQualificationExpiry_query + datestring + "'").Tables[0];
                bindingSource3.DataSource = advancedDataGridView3.DataSource;
                label3.Text = string.Format("Total rows: {0}", this.bindingSource3.List.Count);
            }
			else if (current_tab == 3)
			{
				advancedDataGridView4.ClearFilter();
				bindingSource4.RemoveFilter();
				advancedDataGridView4.Columns.Clear();
				advancedDataGridView4.DataSource = GetData(GetJobExpiry_query + datestring + "'").Tables[0];
				bindingSource4.DataSource = advancedDataGridView4.DataSource;
				label5.Text = string.Format("Total rows: {0}", this.bindingSource4.List.Count);
			}
			else if (current_tab == 4) // Tab Contractor
			{
				advancedDataGridView5.ClearFilter();
				bindingSource5.RemoveFilter();
				advancedDataGridView5.Columns.Clear();
				advancedDataGridView5.DataSource = GetData(GetContractor_query + datestring + "'").Tables[0];
				bindingSource5.DataSource = advancedDataGridView5.DataSource;
				label6.Text = string.Format("Total rows: {0}", this.bindingSource5.List.Count);
			}
			else if (current_tab == 5) // Tab CAR
			{
				advancedDataGridView6.ClearFilter();
				bindingSource6.RemoveFilter();
				advancedDataGridView6.Columns.Clear();
				advancedDataGridView6.DataSource = GetData(GetCAR_query + datestring + "'").Tables[0];
				bindingSource6.DataSource = advancedDataGridView6.DataSource;
				label7.Text = string.Format("Total rows: {0}", this.bindingSource6.List.Count);
			}
			else if (current_tab == 6) // Tab IR
			{
				advancedDataGridView7.ClearFilter();
				bindingSource7.RemoveFilter();
				advancedDataGridView7.Columns.Clear();
				advancedDataGridView7.DataSource = GetData(GetIR_query).Tables[0];
				bindingSource7.DataSource = advancedDataGridView7.DataSource;
				label8.Text = string.Format("Total rows: {0}", this.bindingSource7.List.Count);
			}
			else if (current_tab == 7) // Tab MOR
			{
				advancedDataGridView8.ClearFilter();
				bindingSource8.RemoveFilter();
				advancedDataGridView8.Columns.Clear();
				advancedDataGridView8.DataSource = GetData(GetMOR_query + datestring + "'").Tables[0];
				bindingSource8.DataSource = advancedDataGridView8.DataSource;
				label9.Text = string.Format("Total rows: {0}", this.bindingSource8.List.Count);
			}
			else if (current_tab == 8) // Tab QN
			{
				advancedDataGridView9.ClearFilter();
				bindingSource9.RemoveFilter();
				advancedDataGridView9.Columns.Clear();
				advancedDataGridView9.DataSource = GetData(GetQN_query).Tables[0];
				bindingSource9.DataSource = advancedDataGridView9.DataSource;
				label10.Text = string.Format("Total rows: {0}", this.bindingSource9.List.Count);
			}


		}
 */
		private void advancedDataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
		/*
				private void Expiry_ValueChanged(object sender, EventArgs e)
				{
					int current_tab = tabControl1.SelectedIndex;
					var datestring = Expiry.Value.ToString("yyyy-MM-dd");
					if (current_tab == 0)
					{
						advancedDataGridView1.ClearFilter();
						bindingSource1.RemoveFilter();
						advancedDataGridView1.Columns.Clear();
						advancedDataGridView1.DataSource = GetData(GetAuthoExpiry_query + datestring + "'").Tables[0];
						bindingSource1.DataSource = advancedDataGridView1.DataSource;
						label1.Text = string.Format("Total rows: {0}", this.bindingSource1.List.Count);
					}
					else if (current_tab == 1)
					{
						advancedDataGridView2.ClearFilter();
						bindingSource2.RemoveFilter();
						advancedDataGridView2.Columns.Clear();
						advancedDataGridView2.DataSource = GetData(GetLicenceExpiry_query + datestring + "'").Tables[0];
						bindingSource2.DataSource = advancedDataGridView2.DataSource;
						label2.Text = string.Format("Total rows: {0}", this.bindingSource2.List.Count);
					}
					else if (current_tab == 2)
					{
						advancedDataGridView3.ClearFilter();
						bindingSource3.RemoveFilter();
						advancedDataGridView3.Columns.Clear();
						advancedDataGridView3.DataSource = GetData(GetQualificationExpiry_query + datestring + "'").Tables[0];
						bindingSource3.DataSource = advancedDataGridView3.DataSource;
						label3.Text = string.Format("Total rows: {0}", this.bindingSource3.List.Count);
					}
					else if (current_tab == 3)
					{
						advancedDataGridView4.ClearFilter();
						bindingSource4.RemoveFilter();
						advancedDataGridView4.Columns.Clear();
						advancedDataGridView4.DataSource = GetData(GetJobExpiry_query + datestring + "'").Tables[0];
						bindingSource4.DataSource = advancedDataGridView4.DataSource;
						label5.Text = string.Format("Total rows: {0}", this.bindingSource4.List.Count);
					}
					else if (current_tab == 4) // Tab Contractor
					{
						advancedDataGridView5.ClearFilter();
						bindingSource5.RemoveFilter();
						advancedDataGridView5.Columns.Clear();
						advancedDataGridView5.DataSource = GetData(GetContractor_query + datestring + "'").Tables[0];
						bindingSource5.DataSource = advancedDataGridView5.DataSource;
						label6.Text = string.Format("Total rows: {0}", this.bindingSource5.List.Count);
					}
					else if (current_tab == 5) // Tab CAR
					{
						advancedDataGridView6.ClearFilter();
						bindingSource6.RemoveFilter();
						advancedDataGridView6.Columns.Clear();
						advancedDataGridView6.DataSource = GetData(GetCAR_query + datestring + "'").Tables[0];
						bindingSource6.DataSource = advancedDataGridView6.DataSource;
						label7.Text = string.Format("Total rows: {0}", this.bindingSource6.List.Count);
					}
					else if (current_tab == 6) // Tab IR
					{
						advancedDataGridView7.ClearFilter();
						bindingSource7.RemoveFilter();
						advancedDataGridView7.Columns.Clear();
						advancedDataGridView7.DataSource = GetData(GetIR_query).Tables[0];
						bindingSource7.DataSource = advancedDataGridView7.DataSource;
						label8.Text = string.Format("Total rows: {0}", this.bindingSource7.List.Count);
					}
					else if (current_tab == 7) // Tab MOR
					{
						advancedDataGridView8.ClearFilter();
						bindingSource8.RemoveFilter();
						advancedDataGridView8.Columns.Clear();
						advancedDataGridView8.DataSource = GetData(GetMOR_query + datestring + "'").Tables[0];
						bindingSource8.DataSource = advancedDataGridView8.DataSource;
						label9.Text = string.Format("Total rows: {0}", this.bindingSource8.List.Count);
					}
					else if (current_tab == 8) // Tab QN
					{
						advancedDataGridView9.ClearFilter();
						bindingSource9.RemoveFilter();
						advancedDataGridView9.Columns.Clear();
						advancedDataGridView9.DataSource = GetData(GetQN_query).Tables[0];
						bindingSource9.DataSource = advancedDataGridView9.DataSource;
						label10.Text = string.Format("Total rows: {0}", this.bindingSource9.List.Count);
					}


				}*/
		// Tạo phương thức chung để nạp dữ liệu và áp dụng bộ lọc cột cho AdvancedDataGridView
		private void LoadTabData(AdvancedDataGridView advGrid, BindingSource bindingSource, Label label, string query, bool useDateFilter)
		{
			advGrid.ClearFilter();
			bindingSource.RemoveFilter();
			advGrid.Columns.Clear();

			string finalQuery = useDateFilter ? query + Expiry.Value.ToString("yyyy-MM-dd") + "'" : query;

			var table = GetData(finalQuery).Tables[0];
			advGrid.DataSource = table;
			bindingSource.DataSource = table;
			label.Text = string.Format("Total rows: {0}", bindingSource.List.Count);

			advGrid.AutoGenerateContextFilters = true;

			advGrid.FilterStringChanged += (s, e) =>
			{
				bindingSource.Filter = advGrid.FilterString;
				label.Text = string.Format("Total rows: {0}", bindingSource.List.Count);
			};

			advGrid.SortStringChanged += (s, e) =>
			{
				bindingSource.Sort = advGrid.SortString;
				label.Text = string.Format("Total rows: {0}", bindingSource.List.Count);
			};
		}

		private void ExpiryForm_Load(object sender, EventArgs e)
		{
			this.ActiveControl = null;
			LoadCurrentTab();
		}

		private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
		{
			LoadCurrentTab();
		}

		private void Expiry_ValueChanged(object sender, EventArgs e)
		{
			LoadCurrentTab();
		}

		private void LoadCurrentTab()
		{
			int current_tab = tabControl1.SelectedIndex;
			switch (current_tab)
			{
				case 0:
					LoadTabData(advancedDataGridView1, bindingSource1, label1, GetAuthoExpiry_query, true);
					break;
				case 1:
					LoadTabData(advancedDataGridView2, bindingSource2, label2, GetLicenceExpiry_query, true);
					break;
				case 2:
					LoadTabData(advancedDataGridView3, bindingSource3, label3, GetQualificationExpiry_query, true);
					break;
				case 3:
					LoadTabData(advancedDataGridView4, bindingSource4, label5, GetJobExpiry_query, true);
					break;
				case 4:
					LoadTabData(advancedDataGridView5, bindingSource5, label6, GetContractor_query, true);
					break;
				case 5:
					LoadTabData(advancedDataGridView6, bindingSource6, label7, GetCAR_query, true);
					break;
				case 6:
					LoadTabData(advancedDataGridView7, bindingSource7, label8, GetIR_query, false); // KHÔNG dùng ngày
					break;
				case 7:
					LoadTabData(advancedDataGridView8, bindingSource8, label9, GetMOR_query, true);
					break;
				case 8:
					LoadTabData(advancedDataGridView9, bindingSource9, label10, GetQN_query, false); // KHÔNG dùng ngày
					break;
				case 9:
					LoadTabData(advancedDataGridView10, bindingSource10, label11, GetConcession_query, true); 
					break;
				case 10:
					LoadTabData(advancedDataGridView11, bindingSource11, label12, GetChangeManagement_query, true);
					break;
				case 11:
					LoadTabData(advancedDataGridView12, bindingSource12, label13, GetHIRA_query, true);
					break;
			}
		}




	}
}
