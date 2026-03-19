USE [master]
GO
/****** Object:  Database [ApiDocumentationDb]    Script Date: 13-03-2026 11:23:12 ******/
CREATE DATABASE [ApiDocumentationDb]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'ApiDocumentationDb', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL15.MSSQLSERVER\MSSQL\DATA\ApiDocumentationDb.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'ApiDocumentationDb_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL15.MSSQLSERVER\MSSQL\DATA\ApiDocumentationDb_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT
GO
ALTER DATABASE [ApiDocumentationDb] SET COMPATIBILITY_LEVEL = 150
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [ApiDocumentationDb].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [ApiDocumentationDb] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [ApiDocumentationDb] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [ApiDocumentationDb] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [ApiDocumentationDb] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [ApiDocumentationDb] SET ARITHABORT OFF 
GO
ALTER DATABASE [ApiDocumentationDb] SET AUTO_CLOSE OFF 
GO
ALTER DATABASE [ApiDocumentationDb] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [ApiDocumentationDb] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [ApiDocumentationDb] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [ApiDocumentationDb] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [ApiDocumentationDb] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [ApiDocumentationDb] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [ApiDocumentationDb] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [ApiDocumentationDb] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [ApiDocumentationDb] SET  ENABLE_BROKER 
GO
ALTER DATABASE [ApiDocumentationDb] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [ApiDocumentationDb] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [ApiDocumentationDb] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [ApiDocumentationDb] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [ApiDocumentationDb] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [ApiDocumentationDb] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [ApiDocumentationDb] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [ApiDocumentationDb] SET RECOVERY FULL 
GO
ALTER DATABASE [ApiDocumentationDb] SET  MULTI_USER 
GO
ALTER DATABASE [ApiDocumentationDb] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [ApiDocumentationDb] SET DB_CHAINING OFF 
GO
ALTER DATABASE [ApiDocumentationDb] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [ApiDocumentationDb] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [ApiDocumentationDb] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [ApiDocumentationDb] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
EXEC sys.sp_db_vardecimal_storage_format N'ApiDocumentationDb', N'ON'
GO
ALTER DATABASE [ApiDocumentationDb] SET QUERY_STORE = OFF
GO
USE [ApiDocumentationDb]
GO
/****** Object:  Table [dbo].[__EFMigrationsHistory]    Script Date: 13-03-2026 11:23:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[__EFMigrationsHistory](
	[MigrationId] [nvarchar](150) NOT NULL,
	[ProductVersion] [nvarchar](32) NOT NULL,
 CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY CLUSTERED 
(
	[MigrationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AppConfiguration]    Script Date: 13-03-2026 11:23:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AppConfiguration](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[SpecsDirectory] [nvarchar](256) NOT NULL,
	[RefreshOnScalarRequest] [bit] NOT NULL,
	[ScalarRoute] [nvarchar](256) NOT NULL,
	[PageTitle] [nvarchar](512) NOT NULL,
	[FaviconPath] [nvarchar](512) NULL,
	[Theme] [nvarchar](64) NOT NULL,
	[Layout] [nvarchar](64) NOT NULL,
	[ForceDarkMode] [bit] NULL,
	[HideSearch] [bit] NOT NULL,
	[ShowOperationId] [bit] NOT NULL,
	[HideDeveloperTools] [bit] NOT NULL,
	[ExpandAllTags] [bit] NOT NULL,
	[SortTagsAlphabetically] [bit] NOT NULL,
	[SortOperationsByMethod] [bit] NOT NULL,
	[ProxyUrl] [nvarchar](1024) NULL,
	[MetaTitle] [nvarchar](256) NULL,
	[MetaDescription] [nvarchar](512) NULL,
	[IntroHtml] [nvarchar](max) NULL,
	[HeaderLogoPath] [nvarchar](512) NULL,
	[CustomToolbarHtml] [nvarchar](max) NULL,
	[CreatedOn] [datetime2](7) NOT NULL,
	[IsActive] [bit] NOT NULL,
	[UpdatedOn] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ProjectConfiguration]    Script Date: 13-03-2026 11:23:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ProjectConfiguration](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](128) NOT NULL,
	[Title] [nvarchar](256) NOT NULL,
	[OpenApiUrl] [nvarchar](1024) NOT NULL,
	[Description] [nvarchar](max) NULL,
	[SwaggerUiUrl] [nvarchar](1024) NULL,
	[DisplayOrder] [int] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedOn] [datetime2](7) NOT NULL,
	[UpdatedOn] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[RefreshToken]    Script Date: 13-03-2026 11:23:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RefreshToken](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UserId] [int] NOT NULL,
	[Token] [nvarchar](256) NOT NULL,
	[ExpiresAtUtc] [datetime2](7) NOT NULL,
	[CreatedAtUtc] [datetime2](7) NOT NULL,
	[RevokedAtUtc] [datetime2](7) NULL,
	[IsActive] [bit] NOT NULL,
	[UpdatedOn] [datetime2](7) NULL,
	[IsPersistent] [bit] NOT NULL,
 CONSTRAINT [PK_RefreshToken] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[UserProjectRights]    Script Date: 13-03-2026 11:23:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[UserProjectRights](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UserId] [int] NOT NULL,
	[ProjectId] [int] NOT NULL,
	[CreatedOn] [datetime2](7) NOT NULL,
	[IsActive] [bit] NOT NULL,
	[UpdatedOn] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Users]    Script Date: 13-03-2026 11:23:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UserName] [nvarchar](128) NOT NULL,
	[PasswordHash] [nvarchar](256) NOT NULL,
	[Role] [nvarchar](64) NOT NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedAtUtc] [datetime2](7) NOT NULL,
	[UpdatedAtUtc] [datetime2](7) NULL,
	[EmailId] [nvarchar](256) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20260228234245_AddRefreshToken', N'8.0.11')
GO
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20260228234640_AddIsActiveCreatedOnUpdatedOnToAllTables', N'8.0.11')
GO
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20260228235800_AddEmailIdToUsers', N'8.0.11')
GO
SET IDENTITY_INSERT [dbo].[AppConfiguration] ON 
GO
INSERT [dbo].[AppConfiguration] ([Id], [SpecsDirectory], [RefreshOnScalarRequest], [ScalarRoute], [PageTitle], [FaviconPath], [Theme], [Layout], [ForceDarkMode], [HideSearch], [ShowOperationId], [HideDeveloperTools], [ExpandAllTags], [SortTagsAlphabetically], [SortOperationsByMethod], [ProxyUrl], [MetaTitle], [MetaDescription], [IntroHtml], [HeaderLogoPath], [CustomToolbarHtml], [CreatedOn], [IsActive], [UpdatedOn]) VALUES (1, N'OpenApiSpecs', 1, N'/api-docs', N'Contec Global - API Documentation', NULL, N'default', N'modern', 0, 0, 0, 1, 0, 0, 0, NULL, NULL, NULL, NULL, N'/logo.png', NULL, CAST(N'2026-02-28T23:46:57.0900000' AS DateTime2), 1, CAST(N'2026-03-02T12:18:29.4464237' AS DateTime2))
GO
SET IDENTITY_INSERT [dbo].[AppConfiguration] OFF
GO
SET IDENTITY_INSERT [dbo].[ProjectConfiguration] ON 
GO
INSERT [dbo].[ProjectConfiguration] ([Id], [Name], [Title], [OpenApiUrl], [Description], [SwaggerUiUrl], [DisplayOrder], [IsActive], [CreatedOn], [UpdatedOn]) VALUES (1, N'LIS_RP_DEV', N'Dev - Resident Permit - Liberia', N'http://192.168.5.207:1002/swagger/docs/v1', N'<p><strong>APIs for the <em><u>Resident Permit</u> </em>system (Liberia). Use these endpoints to submit and manage permit applications.</strong></p>', N'http://192.168.5.207:1002/swagger', 0, 1, CAST(N'2026-02-28T23:46:56.9900000' AS DateTime2), CAST(N'2026-03-02T11:44:27.8204954' AS DateTime2))
GO
INSERT [dbo].[ProjectConfiguration] ([Id], [Name], [Title], [OpenApiUrl], [Description], [SwaggerUiUrl], [DisplayOrder], [IsActive], [CreatedOn], [UpdatedOn]) VALUES (2, N'SMS_DEV', N'Dev - School Management System', N'http://192.168.5.209:1008/swagger/v1/swagger.json', N'APIs for the **School Management System**. Covers students, classes, and reporting.', N'http://192.168.5.209:1008/swagger', 1, 1, CAST(N'2026-02-28T23:46:56.9900000' AS DateTime2), NULL)
GO
INSERT [dbo].[ProjectConfiguration] ([Id], [Name], [Title], [OpenApiUrl], [Description], [SwaggerUiUrl], [DisplayOrder], [IsActive], [CreatedOn], [UpdatedOn]) VALUES (3, N'NPF_DEV', N'Dev - Nigerian Police Force', N'http://192.168.5.206:8081/swagger/v1/swagger.json', N'APIs for the **Nigerian Police Force**. Covers police operations, personnel, and reporting.', N'http://192.168.5.206:8081/swagger/index.html', 2, 1, CAST(N'2026-02-28T23:46:56.9900000' AS DateTime2), NULL)
GO
INSERT [dbo].[ProjectConfiguration] ([Id], [Name], [Title], [OpenApiUrl], [Description], [SwaggerUiUrl], [DisplayOrder], [IsActive], [CreatedOn], [UpdatedOn]) VALUES (6, N'LIS_RP_QA', N'QA - Resident Permit - Liberia', N'http://192.168.5.207:1004/swagger/docs/v1', N'APIs for the **Resident Permit** system (Liberia). Use these endpoints to submit and manage permit applications.', N' http://192.168.5.207:1004/swagger/ui/index', 3, 1, CAST(N'2026-02-28T23:46:56.9900000' AS DateTime2), NULL)
GO
INSERT [dbo].[ProjectConfiguration] ([Id], [Name], [Title], [OpenApiUrl], [Description], [SwaggerUiUrl], [DisplayOrder], [IsActive], [CreatedOn], [UpdatedOn]) VALUES (8, N'SMS_QA', N'QA - School Management System', N'http://192.168.5.206:1008/swagger/v1/swagger.json', N'APIs for the **School Management System**. Covers students, classes, and reporting.', N'http://192.168.5.206:1008/swagger/index.html', 4, 1, CAST(N'2026-02-28T23:46:56.9900000' AS DateTime2), NULL)
GO
INSERT [dbo].[ProjectConfiguration] ([Id], [Name], [Title], [OpenApiUrl], [Description], [SwaggerUiUrl], [DisplayOrder], [IsActive], [CreatedOn], [UpdatedOn]) VALUES (9, N'NPF_QA', N'QA - Nigerian Police Force', N'http://192.168.5.207:9091/swagger/v1/swagger.json', N'APIs for the **Nigerian Police Force**. Covers police operations, personnel, and reporting.', N'http://192.168.5.207:9091/swagger/index.html
', 5, 1, CAST(N'2026-02-28T23:46:56.9900000' AS DateTime2), CAST(N'2026-03-02T11:26:50.4725072' AS DateTime2))
GO
SET IDENTITY_INSERT [dbo].[ProjectConfiguration] OFF
GO
SET IDENTITY_INSERT [dbo].[RefreshToken] ON 
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (1, 1, N'C9NtKmoqSBsBl59MbKClYYMl3sAbNZOyCbCqAWYdEoaNZzXZKwvJXyvCsubD8vnoLCutlYcXqc2K/1mwnzSoAg==', CAST(N'2026-03-07T23:55:34.4027672' AS DateTime2), CAST(N'2026-02-28T23:55:34.4036756' AS DateTime2), CAST(N'2026-02-28T23:55:40.7016699' AS DateTime2), 0, CAST(N'2026-02-28T23:55:40.7023101' AS DateTime2), 1)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (2, 1, N'EZAsiTri7dtAG5JEsI49c31R7G9XbUEoJcFIeiBvCu6ZaXgDVsPD0YcjaSWHrrAjVO8sE8JIXm5sAXa14q8BXA==', CAST(N'2026-03-07T23:55:58.8099931' AS DateTime2), CAST(N'2026-02-28T23:55:58.8099963' AS DateTime2), CAST(N'2026-02-28T23:56:04.7430648' AS DateTime2), 0, CAST(N'2026-02-28T23:56:04.7430692' AS DateTime2), 1)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (3, 1, N'oSV3fWixCUhRfeB17jqGDDaYXj+YipU0CJC9XkemboatYPBFvR4E8PzDwP/rb+VLxLw3MWnh9aQDRJOjNAg92w==', CAST(N'2026-03-01T12:23:24.8567657' AS DateTime2), CAST(N'2026-03-01T00:23:24.8573006' AS DateTime2), CAST(N'2026-03-01T00:23:29.0163109' AS DateTime2), 0, CAST(N'2026-03-01T00:23:29.0166276' AS DateTime2), 0)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (4, 1, N'uYKlSXtiSzeiugKrf4pH8+37JnuISsnyWcx2UqFWncRGJBlAlFjTH/IRUkxNw2pu+8VUjDwgbIlamT2dbJjzJg==', CAST(N'2026-03-08T00:23:51.3001163' AS DateTime2), CAST(N'2026-03-01T00:23:51.3003138' AS DateTime2), CAST(N'2026-03-01T00:24:18.8629218' AS DateTime2), 0, CAST(N'2026-03-01T00:24:18.8630041' AS DateTime2), 1)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (5, 1, N'KuvJaEi72wIhOH2+yt8IyYcF5Yd/DnIUPw/VL8Zx0v20oGSAlxRRp5VntoeNsp49tFnGAD8ipWoMkIDs1lrOrQ==', CAST(N'2026-03-01T12:24:40.1780824' AS DateTime2), CAST(N'2026-03-01T00:24:40.1784799' AS DateTime2), CAST(N'2026-03-02T13:30:59.1382317' AS DateTime2), 0, CAST(N'2026-03-02T13:30:59.1384186' AS DateTime2), 0)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (6, 1, N'+pMGFK4tml4tfvfIJAJu++9dvagh/E7leNpzCbJtBcdLG7mrnXI6V/bcXYOCgCtBrRwF/I8k6crhTo6I/ElfFg==', CAST(N'2026-03-08T00:27:48.4827058' AS DateTime2), CAST(N'2026-03-01T00:27:48.4843574' AS DateTime2), CAST(N'2026-03-01T06:57:38.9841024' AS DateTime2), 0, CAST(N'2026-03-01T06:57:38.9842291' AS DateTime2), 1)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (7, 1, N'5lpJtFB1DWIGQsE+FWEobzLCxIr0WAKgA3VmW3KygYzL2CgrbB9/E99zjSQw69G34m8ZCjZQH8/9YmXvbWTMiA==', CAST(N'2026-03-08T06:57:39.2739878' AS DateTime2), CAST(N'2026-03-01T06:57:39.2747551' AS DateTime2), CAST(N'2026-03-01T07:15:39.1181880' AS DateTime2), 0, CAST(N'2026-03-01T07:15:39.1184053' AS DateTime2), 1)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (8, 1, N'rkUEBiriOH7eI9Eenm78e3X1DG6ko7u/SB6u2uuAX42b+LY92sE/FeBW4RufNBQK+nD+9g6WL1fpLcjic9YYoA==', CAST(N'2026-03-08T07:15:39.4686967' AS DateTime2), CAST(N'2026-03-01T07:15:39.4693033' AS DateTime2), CAST(N'2026-03-01T07:32:40.8618850' AS DateTime2), 0, CAST(N'2026-03-01T07:32:40.8618857' AS DateTime2), 1)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (9, 1, N'RLl+ji8j9MmPevmKKyzE3TAogJUP+30xMUeGxiew2knJ5Nad6bpD0WTfwxn05e0ElIC6FzHywkbtaOBqvT07og==', CAST(N'2026-03-08T07:32:40.9024148' AS DateTime2), CAST(N'2026-03-01T07:32:40.9024221' AS DateTime2), CAST(N'2026-03-01T09:20:01.6308672' AS DateTime2), 0, CAST(N'2026-03-01T09:20:01.6311255' AS DateTime2), 1)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (10, 1, N'0Gu4KxGLxTr3wG++E99VdLkXIq83KbzECDqp8g/1LakcNvctiozBfTPdvp3nKCp/EWgNkeiLdY43KAAXsUb8Bw==', CAST(N'2026-03-08T09:20:01.9300982' AS DateTime2), CAST(N'2026-03-01T09:20:01.9307172' AS DateTime2), CAST(N'2026-03-01T09:35:14.0833804' AS DateTime2), 0, CAST(N'2026-03-01T09:35:14.0836489' AS DateTime2), 1)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (11, 1, N'7hp/fjmnfwR+Juo13WV3VSBH19tApPqLqcWOdI8wsxX1u59dWZaCj1P8gQEHE6k3m74thu5YJX8jjJN3o2PtFw==', CAST(N'2026-03-08T09:35:14.4126543' AS DateTime2), CAST(N'2026-03-01T09:35:14.4133244' AS DateTime2), CAST(N'2026-03-01T09:50:21.8079538' AS DateTime2), 0, CAST(N'2026-03-01T09:50:21.8080977' AS DateTime2), 1)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (12, 1, N'ZITJIz1XA1omiSgxXYVdrQO0ShAFt+2VsXso7pN+ScuE7w2QRxJaIDiP8y7HrsAHXcaZKug5vpXihaAQnM/L0g==', CAST(N'2026-03-08T09:50:22.0150792' AS DateTime2), CAST(N'2026-03-01T09:50:22.0159584' AS DateTime2), CAST(N'2026-03-01T10:07:14.0303671' AS DateTime2), 0, CAST(N'2026-03-01T10:07:14.0306171' AS DateTime2), 1)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (13, 1, N'drntYj5EcDRUkKDOTXJMdro9gX4+/PnefHYGmkb5JlI6Hslt4hUvJtXCSzqKVMcMpKxJ3K35slS/Xbh4WO2pVw==', CAST(N'2026-03-08T10:07:14.3246577' AS DateTime2), CAST(N'2026-03-01T10:07:14.3250583' AS DateTime2), CAST(N'2026-03-02T09:56:53.4428691' AS DateTime2), 0, CAST(N'2026-03-02T09:56:53.4430767' AS DateTime2), 1)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (14, 1, N'PHYnZMUaRZf9u1s9DCjXbF6nSbgxqXvBrfYLa/mnqG1hBcSoUPbe81EgSDsyEZST/z9Av7fDln+dlVPg/bExKA==', CAST(N'2026-03-09T09:56:53.6515102' AS DateTime2), CAST(N'2026-03-02T09:56:53.6526687' AS DateTime2), CAST(N'2026-03-02T10:12:50.5246504' AS DateTime2), 0, CAST(N'2026-03-02T10:12:50.5248355' AS DateTime2), 1)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (15, 1, N'DYGFTUTx56bvTUnWnfZfZZQbLtzFefsJzYplHJDVKFD2UewmedXBlZiJhWR1/PBoouoUOA6weZBT2CwiGAEUyA==', CAST(N'2026-03-09T10:12:50.7456077' AS DateTime2), CAST(N'2026-03-02T10:12:50.7459883' AS DateTime2), CAST(N'2026-03-02T10:28:33.5738768' AS DateTime2), 0, CAST(N'2026-03-02T10:28:33.5739923' AS DateTime2), 1)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (16, 1, N'wzYy1zRpuGcqcDBnDpqc9M/6FadBAwDypwqA5Iu2Yyr1+PNO5mCAaQrP4GyxeMMvTDUG/4DF+NRAUd9eY3Jgsw==', CAST(N'2026-03-09T10:28:33.8128053' AS DateTime2), CAST(N'2026-03-02T10:28:33.8133882' AS DateTime2), CAST(N'2026-03-02T10:52:14.7248398' AS DateTime2), 0, CAST(N'2026-03-02T10:52:14.7249825' AS DateTime2), 1)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (17, 1, N'LyxVik6MgV8LyOdeqljsT7FoyfsK9Yq7QuYf0LgnK+rrgU3/i+L8w6QwBJlap213qTvSbXcqDwgdt5P+L9jGMA==', CAST(N'2026-03-09T10:52:15.0401512' AS DateTime2), CAST(N'2026-03-02T10:52:15.0409896' AS DateTime2), CAST(N'2026-03-02T11:18:03.8590790' AS DateTime2), 0, CAST(N'2026-03-02T11:18:03.8591845' AS DateTime2), 1)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (18, 1, N'3kdaAAg3Zv1Jv4rhYFdm3jLPk3dCvGhQ7tb0KCp9l1+JSLg5IUCAq5uNMOBXiYOWv5RF9796/aoivxVym7v2aQ==', CAST(N'2026-03-09T11:18:04.0809586' AS DateTime2), CAST(N'2026-03-02T11:18:04.0829439' AS DateTime2), CAST(N'2026-03-02T11:33:26.7388667' AS DateTime2), 0, CAST(N'2026-03-02T11:33:26.7390282' AS DateTime2), 1)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (19, 1, N'UOzsCbCIEERVMKJnDXDxpboKuzUTEtLbZcefYSRmNGIRETRcvrSecbOXffHptx1ZPIdES3DovPXaNocgR9ckGQ==', CAST(N'2026-03-09T11:33:26.9610302' AS DateTime2), CAST(N'2026-03-02T11:33:26.9616114' AS DateTime2), CAST(N'2026-03-02T11:49:02.6644075' AS DateTime2), 0, CAST(N'2026-03-02T11:49:02.6645637' AS DateTime2), 1)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (20, 1, N'bNrfezBaokobPZrX8s9IZCofhru6miomeRmB391xU9Ug8+ZWA5hCEoTDW2WQevQNXZ+7J3Tfq3oOBEacAeYLsw==', CAST(N'2026-03-09T11:49:02.8659629' AS DateTime2), CAST(N'2026-03-02T11:49:02.8663991' AS DateTime2), CAST(N'2026-03-02T12:13:56.1699673' AS DateTime2), 0, CAST(N'2026-03-02T12:13:56.1701246' AS DateTime2), 1)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (21, 1, N'7Zbfoa4enzLNkct1gtXZ9Arj2ptrQ3OrDPXx9WaT9OhvMkhq0N/Dv/FGSknKiM7V47i5jxpO0ZvGIEeChvA3Eg==', CAST(N'2026-03-09T12:13:56.4677407' AS DateTime2), CAST(N'2026-03-02T12:13:56.4686672' AS DateTime2), CAST(N'2026-03-02T13:17:09.0335238' AS DateTime2), 0, CAST(N'2026-03-02T13:17:09.0339746' AS DateTime2), 1)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (22, 1, N'0ovj5Z0Ccwa/S8SDN5vDZ5dqRdYEZuSzpWFgI/2jsANbSPHTlQGDlftcI6khjhauXrTtwFVhBZVgVDJ/tIQuTg==', CAST(N'2026-03-09T13:17:09.2616974' AS DateTime2), CAST(N'2026-03-02T13:17:09.2621188' AS DateTime2), CAST(N'2026-03-02T13:30:59.1385500' AS DateTime2), 0, CAST(N'2026-03-02T13:30:59.1385503' AS DateTime2), 1)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (23, 2, N'x5c/bR4/AAMiOG6yGNGcCmkyyVlJMyaspDWKRxljSZ8wb35NGGKPRcTvpQB6e7owjkSYiJWmTY08WBKO2Srb0Q==', CAST(N'2026-03-03T01:31:10.0054809' AS DateTime2), CAST(N'2026-03-02T13:31:10.0058947' AS DateTime2), CAST(N'2026-03-10T08:32:38.1108936' AS DateTime2), 0, CAST(N'2026-03-10T08:32:38.1108941' AS DateTime2), 0)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (24, 1, N'sxkAdhOu53U/DAd5bILSqmx1IvPCz4s5khgjMjtODJomu9sY/oUokblZuZCjTKHsU0ibU5iPXb5sFhUyIGR8ew==', CAST(N'2026-03-10T20:30:01.2417948' AS DateTime2), CAST(N'2026-03-10T08:30:01.2424557' AS DateTime2), CAST(N'2026-03-10T08:30:28.0745634' AS DateTime2), 0, CAST(N'2026-03-10T08:30:28.0747116' AS DateTime2), 0)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (25, 2, N'jF8TX51yaRkxLJ1PaWrXI0W3xvFIGHQxL/iq6b0Av6+QcmgcU4vKXa65fShnMrbJy6O8cCwvO9TC0U57r4+PTQ==', CAST(N'2026-03-10T20:31:08.3327233' AS DateTime2), CAST(N'2026-03-10T08:31:08.3327250' AS DateTime2), CAST(N'2026-03-10T08:32:38.1108942' AS DateTime2), 0, CAST(N'2026-03-10T08:32:38.1108943' AS DateTime2), 0)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (26, 2, N'Rv7OfL7wRsBJZm01H/hGsHyNPN+2BDvRTT/oSSBjbCYWA01tafL36duvWvJljl/oD69w99tldoIMnnJTMpqGNA==', CAST(N'2026-03-10T20:44:52.0619300' AS DateTime2), CAST(N'2026-03-10T08:44:52.0620282' AS DateTime2), NULL, 1, NULL, 0)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (27, 2, N'QSGDH0uyAfiEFe5ln2WU+ymoJy6bmcDIzBBSqLD0XIOZLrIx2D/2FH55J0AKJ4f98Uv1vBQu/IMm7LM0gHx5Yw==', CAST(N'2026-03-10T20:45:07.7849690' AS DateTime2), CAST(N'2026-03-10T08:45:07.7849702' AS DateTime2), NULL, 1, NULL, 0)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (28, 2, N'sD0bnH2DuP/eltDMsYodcBDkAsAkeZYxanV9Azhbhgl51nAUeJjBjniFOnNtIGV6boTPqaThtqeXIFK63LhZWA==', CAST(N'2026-03-10T20:45:34.0163352' AS DateTime2), CAST(N'2026-03-10T08:45:34.0163362' AS DateTime2), NULL, 1, NULL, 0)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (29, 2, N'lbLbNyleKeWG1qtuqOY7mNlw412C8L84GFF8CiFF+uezCb+IZw9CQaZZzrL11KEqiKolI3Bf9YD12nk88VFO3Q==', CAST(N'2026-03-10T20:45:51.4735574' AS DateTime2), CAST(N'2026-03-10T08:45:51.4735586' AS DateTime2), NULL, 1, NULL, 0)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (30, 2, N'HSgfw7dlikV5YAfkRR+Vz7CscwvEWAu7wbwWVsRNeQI0IwSOENf2o4TQENiV9vESPo5uL9cVg9fAD7ivXXZ/Rg==', CAST(N'2026-03-10T20:46:11.6233801' AS DateTime2), CAST(N'2026-03-10T08:46:11.6233813' AS DateTime2), NULL, 1, NULL, 0)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (31, 2, N'/p4Ia77bGYfToGqpiYrs+H6OwCNcuJ+5KYrcx5qmEtgerWaTqARKWoHU4uvxd1IwabIEKlEqcReM+W/uTtJ5mQ==', CAST(N'2026-03-10T20:47:03.6148975' AS DateTime2), CAST(N'2026-03-10T08:47:03.6148987' AS DateTime2), NULL, 1, NULL, 0)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (32, 2, N'3PECaoAGTXNdgmBJ0SDSK5mxkHxWVgoE4B5tDi8LPxpAn9ynuKkO0lX1IcYDcBm0XTZ1S8ZBzeOx9HBzkYnoxg==', CAST(N'2026-03-10T20:47:13.3908645' AS DateTime2), CAST(N'2026-03-10T08:47:13.3908656' AS DateTime2), NULL, 1, NULL, 0)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (33, 2, N'2ilhZyq6YsOXASbLbQ9CiRGJEjKMN1VlzzNNSuLKqMcZrDB7+IebCoz4TSptxXL5hwPJ+iLSHszqcXeLaBpzjg==', CAST(N'2026-03-10T20:47:30.0189022' AS DateTime2), CAST(N'2026-03-10T08:47:30.0189032' AS DateTime2), NULL, 1, NULL, 0)
GO
INSERT [dbo].[RefreshToken] ([Id], [UserId], [Token], [ExpiresAtUtc], [CreatedAtUtc], [RevokedAtUtc], [IsActive], [UpdatedOn], [IsPersistent]) VALUES (34, 2, N'fxd+uqRnzf63jeVV82rYQx4vc3JWOd0wbAKGWO9fd4afP/SMqElMGWsaKSsGQJFzm/OsegNuqgj7SvGaROLCZQ==', CAST(N'2026-03-10T20:49:12.3432731' AS DateTime2), CAST(N'2026-03-10T08:49:12.3432743' AS DateTime2), NULL, 1, NULL, 0)
GO
SET IDENTITY_INSERT [dbo].[RefreshToken] OFF
GO
SET IDENTITY_INSERT [dbo].[UserProjectRights] ON 
GO
INSERT [dbo].[UserProjectRights] ([Id], [UserId], [ProjectId], [CreatedOn], [IsActive], [UpdatedOn]) VALUES (1, 2, 1, CAST(N'2026-03-02T10:20:12.9313373' AS DateTime2), 1, NULL)
GO
INSERT [dbo].[UserProjectRights] ([Id], [UserId], [ProjectId], [CreatedOn], [IsActive], [UpdatedOn]) VALUES (3, 1, 2, CAST(N'2026-03-02T10:52:54.5134385' AS DateTime2), 1, NULL)
GO
INSERT [dbo].[UserProjectRights] ([Id], [UserId], [ProjectId], [CreatedOn], [IsActive], [UpdatedOn]) VALUES (4, 1, 3, CAST(N'2026-03-02T10:52:54.5151411' AS DateTime2), 1, NULL)
GO
INSERT [dbo].[UserProjectRights] ([Id], [UserId], [ProjectId], [CreatedOn], [IsActive], [UpdatedOn]) VALUES (5, 1, 6, CAST(N'2026-03-02T10:52:54.5153478' AS DateTime2), 1, NULL)
GO
INSERT [dbo].[UserProjectRights] ([Id], [UserId], [ProjectId], [CreatedOn], [IsActive], [UpdatedOn]) VALUES (6, 1, 8, CAST(N'2026-03-02T10:52:54.5156269' AS DateTime2), 1, NULL)
GO
INSERT [dbo].[UserProjectRights] ([Id], [UserId], [ProjectId], [CreatedOn], [IsActive], [UpdatedOn]) VALUES (7, 1, 9, CAST(N'2026-03-02T10:52:54.5157862' AS DateTime2), 1, NULL)
GO
INSERT [dbo].[UserProjectRights] ([Id], [UserId], [ProjectId], [CreatedOn], [IsActive], [UpdatedOn]) VALUES (8, 1, 1, CAST(N'2026-03-02T13:27:51.8355635' AS DateTime2), 1, NULL)
GO
SET IDENTITY_INSERT [dbo].[UserProjectRights] OFF
GO
SET IDENTITY_INSERT [dbo].[Users] ON 
GO
INSERT [dbo].[Users] ([Id], [UserName], [PasswordHash], [Role], [IsActive], [CreatedAtUtc], [UpdatedAtUtc], [EmailId]) VALUES (1, N'admin', N'$2a$11$Az2u8Bu3dCLdNFsdwE/bxeebJMv3Riz2DK2ZafHEUfVBwSFToGBOC', N'Admin', 1, CAST(N'2026-02-28T23:07:34.5826454' AS DateTime2), CAST(N'2026-03-02T13:27:51.8119656' AS DateTime2), N'admin@admin.com')
GO
INSERT [dbo].[Users] ([Id], [UserName], [PasswordHash], [Role], [IsActive], [CreatedAtUtc], [UpdatedAtUtc], [EmailId]) VALUES (2, N'Shaheer', N'$2a$11$dLV4XKgK0miLYlWTbQ1K5ufeejTOAm.Np3bPTxW7wcRJjmnTu4IqG', N'User', 1, CAST(N'2026-03-02T10:20:12.5096252' AS DateTime2), CAST(N'2026-03-02T10:29:10.4332223' AS DateTime2), N'Shaheer@gmail.com')
GO
SET IDENTITY_INSERT [dbo].[Users] OFF
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_ProjectConfiguration_Name]    Script Date: 13-03-2026 11:23:14 ******/
CREATE UNIQUE NONCLUSTERED INDEX [IX_ProjectConfiguration_Name] ON [dbo].[ProjectConfiguration]
(
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_RefreshToken_Token]    Script Date: 13-03-2026 11:23:14 ******/
CREATE UNIQUE NONCLUSTERED INDEX [IX_RefreshToken_Token] ON [dbo].[RefreshToken]
(
	[Token] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_RefreshToken_UserId]    Script Date: 13-03-2026 11:23:14 ******/
CREATE NONCLUSTERED INDEX [IX_RefreshToken_UserId] ON [dbo].[RefreshToken]
(
	[UserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ_UserProjectRights_UserId_ProjectId]    Script Date: 13-03-2026 11:23:14 ******/
ALTER TABLE [dbo].[UserProjectRights] ADD  CONSTRAINT [UQ_UserProjectRights_UserId_ProjectId] UNIQUE NONCLUSTERED 
(
	[UserId] ASC,
	[ProjectId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_Users_EmailId]    Script Date: 13-03-2026 11:23:14 ******/
CREATE UNIQUE NONCLUSTERED INDEX [IX_Users_EmailId] ON [dbo].[Users]
(
	[EmailId] ASC
)
WHERE ([EmailId] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_Users_UserName]    Script Date: 13-03-2026 11:23:14 ******/
CREATE UNIQUE NONCLUSTERED INDEX [IX_Users_UserName] ON [dbo].[Users]
(
	[UserName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[AppConfiguration] ADD  DEFAULT (N'OpenApiSpecs') FOR [SpecsDirectory]
GO
ALTER TABLE [dbo].[AppConfiguration] ADD  DEFAULT ((1)) FOR [RefreshOnScalarRequest]
GO
ALTER TABLE [dbo].[AppConfiguration] ADD  DEFAULT (N'/api-docs') FOR [ScalarRoute]
GO
ALTER TABLE [dbo].[AppConfiguration] ADD  DEFAULT (N'API Documentation') FOR [PageTitle]
GO
ALTER TABLE [dbo].[AppConfiguration] ADD  DEFAULT (N'default') FOR [Theme]
GO
ALTER TABLE [dbo].[AppConfiguration] ADD  DEFAULT (N'modern') FOR [Layout]
GO
ALTER TABLE [dbo].[AppConfiguration] ADD  DEFAULT ((0)) FOR [HideSearch]
GO
ALTER TABLE [dbo].[AppConfiguration] ADD  DEFAULT ((0)) FOR [ShowOperationId]
GO
ALTER TABLE [dbo].[AppConfiguration] ADD  DEFAULT ((1)) FOR [HideDeveloperTools]
GO
ALTER TABLE [dbo].[AppConfiguration] ADD  DEFAULT ((0)) FOR [ExpandAllTags]
GO
ALTER TABLE [dbo].[AppConfiguration] ADD  DEFAULT ((0)) FOR [SortTagsAlphabetically]
GO
ALTER TABLE [dbo].[AppConfiguration] ADD  DEFAULT ((0)) FOR [SortOperationsByMethod]
GO
ALTER TABLE [dbo].[AppConfiguration] ADD  DEFAULT (getutcdate()) FOR [CreatedOn]
GO
ALTER TABLE [dbo].[AppConfiguration] ADD  DEFAULT (CONVERT([bit],(1))) FOR [IsActive]
GO
ALTER TABLE [dbo].[ProjectConfiguration] ADD  DEFAULT ((0)) FOR [DisplayOrder]
GO
ALTER TABLE [dbo].[ProjectConfiguration] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[ProjectConfiguration] ADD  DEFAULT (getutcdate()) FOR [CreatedOn]
GO
ALTER TABLE [dbo].[RefreshToken] ADD  DEFAULT (getutcdate()) FOR [CreatedAtUtc]
GO
ALTER TABLE [dbo].[RefreshToken] ADD  DEFAULT (CONVERT([bit],(1))) FOR [IsActive]
GO
ALTER TABLE [dbo].[RefreshToken] ADD  DEFAULT ((1)) FOR [IsPersistent]
GO
ALTER TABLE [dbo].[UserProjectRights] ADD  DEFAULT (getutcdate()) FOR [CreatedOn]
GO
ALTER TABLE [dbo].[UserProjectRights] ADD  DEFAULT (CONVERT([bit],(1))) FOR [IsActive]
GO
ALTER TABLE [dbo].[Users] ADD  DEFAULT (N'User') FOR [Role]
GO
ALTER TABLE [dbo].[Users] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Users] ADD  DEFAULT (getutcdate()) FOR [CreatedAtUtc]
GO
ALTER TABLE [dbo].[RefreshToken]  WITH CHECK ADD  CONSTRAINT [FK_RefreshToken_Users_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[Users] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[RefreshToken] CHECK CONSTRAINT [FK_RefreshToken_Users_UserId]
GO
ALTER TABLE [dbo].[UserProjectRights]  WITH CHECK ADD  CONSTRAINT [FK_UserProjectRights_ProjectConfiguration] FOREIGN KEY([ProjectId])
REFERENCES [dbo].[ProjectConfiguration] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[UserProjectRights] CHECK CONSTRAINT [FK_UserProjectRights_ProjectConfiguration]
GO
ALTER TABLE [dbo].[UserProjectRights]  WITH CHECK ADD  CONSTRAINT [FK_UserProjectRights_Users] FOREIGN KEY([UserId])
REFERENCES [dbo].[Users] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[UserProjectRights] CHECK CONSTRAINT [FK_UserProjectRights_Users]
GO
USE [master]
GO
ALTER DATABASE [ApiDocumentationDb] SET  READ_WRITE 
GO
