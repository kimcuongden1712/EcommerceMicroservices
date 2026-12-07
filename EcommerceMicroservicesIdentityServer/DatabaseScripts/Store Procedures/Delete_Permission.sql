IF OBJECT_ID(N'[dbo].[Delete_Permission]', N'P') IS NOT NULL
    DROP PROCEDURE [dbo].[Delete_Permission];
GO

IF OBJECT_ID(N'[Identity].[Delete_Permission]', N'P') IS NOT NULL
    DROP PROCEDURE [Identity].[Delete_Permission];
GO

CREATE OR ALTER PROCEDURE [Identity].[Delete_Permission]
    @roleId VARCHAR(50),
    @function VARCHAR(50),
    @command VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM [Identity].[Permissions]
    WHERE [RoleId] = @roleId
        AND [Function] = @function
        AND [Command] = @command;
END
GO
