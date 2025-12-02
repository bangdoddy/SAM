CREATE TABLE [dbo].[Appointments](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[reffno] [varchar](20) NOT NULL,
	[nama_lembaga] [varchar](50) NOT NULL,
	[nama_kegiatan] [varchar](50) NOT NULL,
	[pic] [varchar](50) NOT NULL,
	[pic_number] [varchar](20) NULL,
	[start_date] [date] NOT NULL,
	[end_date] [date] NOT NULL,
	[start_time] [time](7) NOT NULL,
	[end_time] [time](7) NOT NULL,
	[duration] [int] NOT NULL,
	[product_id] [int] NOT NULL,
	[status] [int] NOT NULL,
	[remark] [varchar](100) NULL,
	[filepath] [varchar](1000) NULL,
	[created_by] [varchar](20) NOT NULL,
	[created_date] [date] NOT NULL,
 CONSTRAINT [PK_Appointments] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO



ALTER TABLE [dbo].[Appointments] ADD  CONSTRAINT [DF_Table_1_appointment_date]  DEFAULT (getdate()) FOR [start_date]
GO
ALTER TABLE [dbo].[Appointments] ADD  CONSTRAINT [DF_Appointment_duration]  DEFAULT ((0)) FOR [duration]
GO
ALTER TABLE [dbo].[Appointments] ADD  CONSTRAINT [DF_Appointment_created_date]  DEFAULT (getdate()) FOR [created_date]
GO


ALTER TABLE [dbo].[Appointments]  WITH CHECK ADD  CONSTRAINT [FK_Appointment_Products] FOREIGN KEY([product_id])
REFERENCES [dbo].[Products] ([id])
GO
ALTER TABLE [dbo].[Appointments] CHECK CONSTRAINT [FK_Appointment_Products]
GO



ALTER Procedure [dbo].[sp_Dashboard]
(
		@Userid varchar(20) = NULL,
		@Groupname varchar(30) = NULL,
		@Startdate date = NULL,
		@Enddate date = NULL,
		@STATE varchar(30) = NULL,
		@ErrMsg Varchar(8000) OUTPUT	
)

AS
BEGIN 
		IF UPPER(@STATE) = 'DASHBOARDCOLDCALLING'
				BEGIN
					if @Groupname <> 'SUPERADMIN' 
						begin
							select COUNT(x.reffno) tot_coldcalling, x.created_by FROM cold_calling x WITH(NOLOCK)
							WHERE x.created_by = @Userid  AND (x.start_date >= @Startdate AND x.end_date <= @Enddate)
							Group by x.created_by
						end
					else
						begin
							select COUNT(x.reffno) tot_coldcalling, x.created_by FROM cold_calling x WITH(NOLOCK)
							WHERE (x.start_date >= @Startdate AND x.end_date <= @Enddate)
							Group by x.created_by
						end
				END
		ELSE IF UPPER(@STATE) = 'DASHBOARDPROPOSAL'
				BEGIN
					if @Groupname <> 'SUPERADMIN' 
						begin
							select COUNT(x.reffno) tot_proposal, x.created_by FROM Proposal x WITH(NOLOCK)
							WHERE x.created_by = @Userid AND (x.start_date >= @Startdate AND x.end_date <= @Enddate) Group by x.created_by
						end
					else
						begin
							select COUNT(x.reffno) tot_proposal, x.created_by FROM Proposal x WITH(NOLOCK) 
							WHERE  (x.start_date >= @Startdate AND x.end_date <= @Enddate) Group by x.created_by
						end
				END
				ELSE IF UPPER(@STATE) = 'DASHBOARDAPPOINTMENT'
				BEGIN
					if @Groupname <> 'SUPERADMIN' 
						begin
							select COUNT(x.reffno) tot_appointment, x.created_by FROM Appointments x WITH(NOLOCK)
							WHERE x.created_by = @Userid AND (x.start_date >= @Startdate AND x.end_date <= @Enddate) Group by x.created_by
						end
					else
						begin
							select COUNT(x.reffno) tot_appointment, x.created_by FROM Appointments x WITH(NOLOCK) 
							WHERE  (x.start_date >= @Startdate AND x.end_date <= @Enddate) Group by x.created_by
						end
				END
		ELSE IF UPPER(@STATE) = 'DASHBOARDPRESENTATION'
				BEGIN
					if @Groupname <> 'SUPERADMIN' 
						begin
							select COUNT(x.reffno) tot_proposal, x.created_by FROM Presentation_hdr x WITH(NOLOCK)
							WHERE x.created_by = @Userid AND (x.start_date >= @Startdate AND x.end_date <= @Enddate) Group by x.created_by
						end
					else
						begin
							select COUNT(x.reffno) tot_presentation, x.created_by FROM Presentation_hdr x WITH(NOLOCK) 
							WHERE (x.start_date >= @Startdate AND x.end_date <= @Enddate) Group by x.created_by
						end	
				END
		ELSE IF UPPER(@STATE) = 'SELECTBYDATE'
				BEGIN
					if @Groupname <> 'SUPERADMIN' 
						begin
							select info.start_date tanggal, SUM(info.tot_activity) activity   from
							(
							select x.start_date,  COUNT(x.reffno) tot_activity, x.created_by FROM Cold_calling x WITH(NOLOCK) 
							group by x.start_date, x.created_by
							union all
							select x.start_date,  COUNT(x.reffno) tot_activity, x.created_by FROM Proposal x WITH(NOLOCK) 
							group by x.start_date, x.created_by
							union all
							select x.start_date,  COUNT(x.reffno) tot_activity, x.created_by FROM Appointments x WITH(NOLOCK) 
							group by x.start_date, x.created_by
							union all
							select x.start_date,  COUNT(x.reffno) tot_activity, x.created_by FROM Presentation_hdr x WITH(NOLOCK) 
							group by x.start_date, x.created_by) info
							where (info.start_date between @Startdate and @Enddate) AND info.created_by = @Userid
							group by info.start_date
						end
					else
						begin
							select info.start_date tanggal, SUM(info.tot_activity) activity   from
							(
							select x.start_date,  COUNT(x.reffno) tot_activity, x.created_by FROM Cold_calling x WITH(NOLOCK) 
							group by x.start_date, x.created_by
							union all
							select x.start_date,  COUNT(x.reffno) tot_activity, x.created_by FROM Proposal x WITH(NOLOCK) 
							group by x.start_date, x.created_by
							union all
							select x.start_date,  COUNT(x.reffno) tot_activity, x.created_by FROM Appointments x WITH(NOLOCK) 
							group by x.start_date, x.created_by
							union all
							select x.start_date,  COUNT(x.reffno) tot_activity, x.created_by FROM Presentation_hdr x WITH(NOLOCK) 
							group by x.start_date, x.created_by) info
							where info.start_date between @Startdate and @Enddate
							group by info.start_date
						end	
				END
	END
GO







/****** Object:  StoredProcedure [dbo].[sp_Appointment]    Script Date: 4/28/2025 7:24:12 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
 /****** Script for SelectTopNRows command from SSMS  ******/
 
----------------------------------------------------------------------------------------------------------------------------
--
--	Function Name   			: 
--	Description					: SP FOR CRUD USERS
--	Created by 		  			: Grafik
--	Created Date 	  			: 28/04/2025
--  Modify By			  		: -
--	Modification date			: -
--  Version 					: 1.0.0 
----------------------------------------------------------------------------------------------------------------------------
--
--	Description of Modification :  
--
----------------------------------------------------------------------------------------------------------------------------
--
-- Date Modification			: - Description Update
-- ex : 21/01/2020				: - Description
--
--
--
--
--
----------------------------------------------------------------------------------------------------------------------------


CREATE Procedure [dbo].[sp_Appointment]
(
		@Reffno varchar(6) = NULL,
		-- @Calldate datetime = NULL,
		@Appointment varchar(50) = NULL,
		@Institution varchar(50) = NULL,
		@Picname varchar(30) = NULL,
		@Picnumber varchar(20) = NULL,
		@Startdate date = NULL,
		@Enddate date = NULL,
		@Starttime time = NULL,
		@Endtime time = NULL,
		@Productid int = NULL,
		@Duration int = NULL,
		@Status int = NULL,
		--@Substatus int = NULL,
		@Remark varchar(100) = NULL,
		@Userid varchar(20) = NULL,
		@Groupname varchar(30) = NULL,
		@STATE varchar(30) = NULL,
		@ErrMsg Varchar(8000) OUTPUT,
		@LastID int = NULL OUTPUT,
		@Attachments Attachments_detail readonly
)

AS
BEGIN 
	BEGIN TRY
    BEGIN TRANSACTION
		IF UPPER(@STATE) = 'SELECT'
				BEGIN
					if @Groupname = 'SUPERADMIN' 
						begin
							select ROW_NUMBER() OVER(order by x.id desc) RowNumber, x.reffno, x.nama_lembaga,x.nama_kegiatan, x.pic, x.pic_number,x.product_id,  x.start_date AS tanggal,
							FORMAT(x.start_date,'dd-MMM-yyyy') start_date, FORMAT(x.end_date,'dd-MMM-yyyy') end_date, x.duration, x.remark,x.status AS 'status', s.status_name FROM Appointments x WITH(NOLOCK)
							INNER JOIN Products y WITH(NOLOCK) ON x.product_id = y.id
							INNER JOIN Statuses s WITH(NOLOCK) ON s.id = x.status
						end
					else
						begin
							select ROW_NUMBER() OVER(order by x.id desc) RowNumber, x.reffno, x.nama_lembaga,x.nama_kegiatan, x.pic, x.pic_number,x.product_id,  x.start_date AS tanggal,
							FORMAT(x.start_date,'dd-MMM-yyyy') start_date, FORMAT(x.end_date,'dd-MMM-yyyy') end_date, x.duration, x.remark,x.status AS 'status',s.status_name FROM Appointments x WITH(NOLOCK)
							INNER JOIN Products y WITH(NOLOCK) ON x.product_id = y.id WHERE X.created_by = @Userid
							INNER JOIN Statuses s WITH(NOLOCK) ON S.id = x.status
						end
				END
		ELSE IF UPPER(@STATE) = 'SELECTATTACHMENTS'
				BEGIN
					select ROW_NUMBER() OVER(order by x.id desc) RowNumber, x.id, x.filepath FROM Attachments x WITH(NOLOCK)
					INNER JOIN Appointments y WITH(NOLOCK) ON x.proposal_id = y.id
					WHERE y.reffno = @Reffno
				END
		ELSE IF UPPER(@STATE) = 'INSERT'
				BEGIN
					DECLARE @urut int;
					DECLARE @nourut varchar(10);
					
					SELECT @urut=COALESCE(MAX(id),0)+1 FROM Proposal WHERE YEAR(GETDATE()) = 2025;
 
					SET @nourut = 'B'+FORMAT(@urut,'D5');

					insert into Appointments(reffno, nama_lembaga,nama_kegiatan, pic, pic_number, product_id, start_date, end_date,start_time,end_time, duration,status, remark, created_by)
					values (@nourut, @Institution,@Appointment, @Picname, @Picnumber, @Productid, @Startdate, @Enddate,@Starttime,@Endtime, @Duration,@Status, @Remark, @Userid)

					set @LastID = SCOPE_IDENTITY()

					insert into Attachments (coldcalling_id, proposal_id, presentation_id, appointment_id, filepath) 
					select coldcalling_id, @LastID, presentation_id, appointment_id, filepath from @Attachments
				END
		ELSE IF UPPER(@STATE) = 'INSERTATTACHMENT'
				BEGIN	
					insert into Attachments (coldcalling_id, proposal_id, presentation_id, appointment_id, filepath) 
					select * from @Attachments
				END
		ELSE IF UPPER(@STATE) = 'UPDATE'
				BEGIN
					UPDATE Appointments SET nama_lembaga = @Institution,nama_kegiatan= @Appointment, pic = @Picname, pic_number = @Picnumber, duration = @Duration, product_id = @Productid,
					start_date = @Startdate, end_date = @Enddate,start_time=@Starttime,end_time=@Endtime, status = @Status,remark = @Remark WHERE reffno = @Reffno		
				END
		ELSE IF UPPER(@STATE) = 'DELETE'
				BEGIN
					DELETE FROM Appointments WHERE reffno = @Reffno		
				END

	COMMIT TRANSACTION

	set @ErrMsg = 'Success'

	END TRY
	BEGIN CATCH        
		IF @@TRANCOUNT > 0
		BEGIN
			ROLLBACK TRANSACTION 
		END
		
		-- Raise an error with the details of the exception
		DECLARE @ErrSeverity int

		SELECT @ErrMsg = ERROR_MESSAGE(),
			 @ErrSeverity = ERROR_SEVERITY()

		RAISERROR(@ErrMsg, @ErrSeverity, 1)
	END CATCH
	
	RETURN @@ERROR
	END
GO