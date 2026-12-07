IF OBJECT_ID(N'[dbo].[Create_Permission]', N'P') IS NOT NULL
    DROP PROCEDURE [dbo].[Create_Permission];
GO

IF OBJECT_ID(N'[Identity].[Create_Permission]', N'P') IS NOT NULL
    DROP PROCEDURE [Identity].[Create_Permission];
GO
CREATE OR ALTER PROCEDURE [Identity].[Create_Permission]
	@roleId VARCHAR(50) = NULL,
	@function VARCHAR(50) = NULL,
	@command VARCHAR(50) = NULL,
	@newID BIGINT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	SET XACT_ABORT ON;

	BEGIN TRAN;
	BEGIN TRY
		IF NOT EXISTS (
			SELECT 1
			FROM [Identity].[Permissions]
			WHERE [RoleId] = @roleId
				AND [Function] = @function
				AND [Command] = @command
		)
		BEGIN
			INSERT INTO [Identity].[Permissions] ([RoleId], [Function], [Command])
			VALUES (@roleId, @function, @command);

			SET @newID = SCOPE_IDENTITY();
		END

		COMMIT TRAN;
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0
			ROLLBACK TRAN;

		DECLARE @ErrorMessage NVARCHAR(2000) = N'ERROR: ' + ERROR_MESSAGE();
		RAISERROR(@ErrorMessage, 16, 1);
	END CATCH
END
GO
