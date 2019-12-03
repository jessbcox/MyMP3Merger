CREATE TABLE [dbo].[Spells]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY, 
    [Name] VARCHAR(MAX) NOT NULL, 
    [Level] VARCHAR(10) NOT NULL, 
    [School] VARCHAR(15) NOT NULL, 
    [Ritual] BIT NOT NULL, 
    [CastingTime] VARCHAR(MAX) NOT NULL, 
    [Range] VARCHAR(MAX) NOT NULL, 
    [Materials] VARCHAR(MAX) NOT NULL, 
    [Duration] VARCHAR(MAX) NOT NULL, 
    [Concentration] BIT NOT NULL, 
    [Description] VARCHAR(MAX) NOT NULL, 
    CONSTRAINT [FK_Spells_Levels] FOREIGN KEY (Level) REFERENCES Levels(Name) 
)
