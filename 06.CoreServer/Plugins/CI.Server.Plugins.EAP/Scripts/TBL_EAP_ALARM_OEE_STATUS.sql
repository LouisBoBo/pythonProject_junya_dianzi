USE [CIMOM]
GO

IF OBJECT_ID(N'dbo.TBL_EAP_ALARM', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TBL_EAP_ALARM](
        [CID] [bigint] NOT NULL,
        [CMACHINE_CODE] [varchar](256) NULL,
        [CERROR_NO] [varchar](256) NULL,
        [CERROR_MESSAGE] [varchar](max) NULL,
        [CALERT_LEVEL] [int] NULL,
        [CSTART_TIME] [datetime] NULL,
        [CEND_TIME] [datetime] NULL,
        [CITEM_NO] [varchar](256) NULL,
        [CLOT_NO] [varchar](256) NULL,
        [CALARM_ID] [varchar](256) NULL,
        [CDATETIME_CREATED] [datetime] NULL,
        CONSTRAINT [PK_TBL_EAP_ALARM] PRIMARY KEY CLUSTERED ([CID] ASC)
    )
END
GO

IF OBJECT_ID(N'dbo.TBL_EAP_OEE', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TBL_EAP_OEE](
        [CID] [bigint] NOT NULL,
        [CDEVICE_ID] [int] NULL,
        [CSHIFT_DATE] [datetime] NULL,
        [CSHIFT_NO] [varchar](256) NULL,
        [CWORK] [decimal](18, 4) NULL,
        [CTOTAL] [decimal](18, 4) NULL,
        [COEE] [float] NULL,
        [CMACHINE_CODE] [varchar](256) NULL,
        [CDATETIME_MODIFIED] [datetime] NULL,
        CONSTRAINT [PK_TBL_EAP_OEE] PRIMARY KEY CLUSTERED ([CID] ASC)
    )
END
GO

IF OBJECT_ID(N'dbo.TBL_EAP_STATUS', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TBL_EAP_STATUS](
        [CID] [bigint] NOT NULL,
        [CDEVICE_ID] [int] NOT NULL,
        [CMACHINE_TIME] [datetime] NULL,
        [CMACHINE_NAME] [varchar](256) NULL,
        [CMACHINE_USER] [varchar](256) NULL,
        [CFILE_NAME] [varchar](256) NULL,
        [CTEXT] [varchar](max) NULL,
        [CSTATUS] [int] NULL,
        [CDEVICE_TIME] [datetime] NULL,
        [CTIME_DIFFERENCE] [float] NULL,
        [CMANUAL_STATUS] [int] NULL,
        [CUNIT_STATUS] [varchar](256) NULL,
        [CSTATUS_START_TIME] [datetime] NULL,
        [CDURATION] [decimal](18, 4) NULL,
        [CQTY] [decimal](18, 4) NULL,
        [CPROGRESS] [decimal](18, 4) NULL,
        [CLOT] [varchar](256) NULL,
        [CITEM_NO] [varchar](256) NULL,
        [CVERSION] [varchar](256) NULL,
        [COEE] [float] NULL,
        [CEXTRA] [varchar](max) NULL,
        [CREMARK] [varchar](max) NULL,
        [CDATETIME_MODIFIED] [datetime] NULL,
        CONSTRAINT [PK_TBL_EAP_STATUS] PRIMARY KEY CLUSTERED ([CID] ASC)
    )
END
GO
