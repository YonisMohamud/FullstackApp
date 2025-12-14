-- SQL script to create tables matching the EF Core model

CREATE TABLE [Users] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(200) NOT NULL
);

CREATE TABLE [Tags] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(200) NOT NULL
);

CREATE TABLE [Projects] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Title] NVARCHAR(300) NOT NULL,
    [Description] NVARCHAR(MAX) NULL,
    [UserId] INT NOT NULL,
    CONSTRAINT FK_Projects_Users FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);

CREATE TABLE [ProjectTags] (
    [ProjectId] INT NOT NULL,
    [TagId] INT NOT NULL,
    CONSTRAINT PK_ProjectTags PRIMARY KEY (ProjectId, TagId),
    CONSTRAINT FK_ProjectTags_Projects FOREIGN KEY (ProjectId) REFERENCES Projects(Id),
    CONSTRAINT FK_ProjectTags_Tags FOREIGN KEY (TagId) REFERENCES Tags(Id)
);
