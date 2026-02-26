
-- --------------------------------------------------
-- Entity Designer DDL Script for SQL Server 2005, 2008, 2012 and Azure
-- --------------------------------------------------
-- Date Created: 02/19/2026 20:52:41
-- Generated from EDMX file: D:\UnidadT\UFidelitas\PA601\Lec06\ModelFirstApproach\SchoolDB2Model.edmx
-- --------------------------------------------------

SET QUOTED_IDENTIFIER OFF;
GO
USE [SchoolDB2];
GO
IF SCHEMA_ID(N'dbo') IS NULL EXECUTE(N'CREATE SCHEMA [dbo]');
GO

-- --------------------------------------------------
-- Dropping existing FOREIGN KEY constraints
-- --------------------------------------------------

IF OBJECT_ID(N'[dbo].[FK_EnrollmentsStudents]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[EnrollmentsSet] DROP CONSTRAINT [FK_EnrollmentsStudents];
GO
IF OBJECT_ID(N'[dbo].[FK_CoursesEnrollments]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[EnrollmentsSet] DROP CONSTRAINT [FK_CoursesEnrollments];
GO

-- --------------------------------------------------
-- Dropping existing tables
-- --------------------------------------------------

IF OBJECT_ID(N'[dbo].[CoursesSet]', 'U') IS NOT NULL
    DROP TABLE [dbo].[CoursesSet];
GO
IF OBJECT_ID(N'[dbo].[EnrollmentsSet]', 'U') IS NOT NULL
    DROP TABLE [dbo].[EnrollmentsSet];
GO
IF OBJECT_ID(N'[dbo].[StudentsSet]', 'U') IS NOT NULL
    DROP TABLE [dbo].[StudentsSet];
GO

-- --------------------------------------------------
-- Creating all tables
-- --------------------------------------------------

-- Creating table 'CoursesSet'
CREATE TABLE [dbo].[CoursesSet] (
    [CourseId] int IDENTITY(1,1) NOT NULL,
    [Title] nvarchar(max)  NOT NULL,
    [Credits] int  NOT NULL
);
GO

-- Creating table 'EnrollmentsSet'
CREATE TABLE [dbo].[EnrollmentsSet] (
    [EnrollmentId] int IDENTITY(1,1) NOT NULL,
    [StudentId] int  NOT NULL,
    [CourseId] int  NOT NULL
);
GO

-- Creating table 'StudentsSet'
CREATE TABLE [dbo].[StudentsSet] (
    [StudentId] int IDENTITY(1,1) NOT NULL,
    [Name] nvarchar(max)  NOT NULL,
    [Age] int  NOT NULL,
    [LastName] nvarchar(max)  NOT NULL
);
GO

-- --------------------------------------------------
-- Creating all PRIMARY KEY constraints
-- --------------------------------------------------

-- Creating primary key on [CourseId] in table 'CoursesSet'
ALTER TABLE [dbo].[CoursesSet]
ADD CONSTRAINT [PK_CoursesSet]
    PRIMARY KEY CLUSTERED ([CourseId] ASC);
GO

-- Creating primary key on [EnrollmentId] in table 'EnrollmentsSet'
ALTER TABLE [dbo].[EnrollmentsSet]
ADD CONSTRAINT [PK_EnrollmentsSet]
    PRIMARY KEY CLUSTERED ([EnrollmentId] ASC);
GO

-- Creating primary key on [StudentId] in table 'StudentsSet'
ALTER TABLE [dbo].[StudentsSet]
ADD CONSTRAINT [PK_StudentsSet]
    PRIMARY KEY CLUSTERED ([StudentId] ASC);
GO

-- --------------------------------------------------
-- Creating all FOREIGN KEY constraints
-- --------------------------------------------------

-- Creating foreign key on [StudentId] in table 'EnrollmentsSet'
ALTER TABLE [dbo].[EnrollmentsSet]
ADD CONSTRAINT [FK_EnrollmentsStudents]
    FOREIGN KEY ([StudentId])
    REFERENCES [dbo].[StudentsSet]
        ([StudentId])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

-- Creating non-clustered index for FOREIGN KEY 'FK_EnrollmentsStudents'
CREATE INDEX [IX_FK_EnrollmentsStudents]
ON [dbo].[EnrollmentsSet]
    ([StudentId]);
GO

-- Creating foreign key on [CourseId] in table 'EnrollmentsSet'
ALTER TABLE [dbo].[EnrollmentsSet]
ADD CONSTRAINT [FK_CoursesEnrollments]
    FOREIGN KEY ([CourseId])
    REFERENCES [dbo].[CoursesSet]
        ([CourseId])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

-- Creating non-clustered index for FOREIGN KEY 'FK_CoursesEnrollments'
CREATE INDEX [IX_FK_CoursesEnrollments]
ON [dbo].[EnrollmentsSet]
    ([CourseId]);
GO

-- --------------------------------------------------
-- Script has ended
-- --------------------------------------------------