CREATE TABLE [dbo].[SpellComponents]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY, 
    [Spell] INT NOT NULL, 
    [Component] INT NOT NULL
)
