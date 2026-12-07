-- 1. Xóa procedure cũ ở cả [dbo] và [Identity] TRƯỚC khi xóa TYPE (bắt buộc)
IF OBJECT_ID(N'[dbo].[Update_Permissions_ByRole]', N'P') IS NOT NULL
    DROP PROCEDURE [dbo].[Update_Permissions_ByRole];
GO

IF OBJECT_ID(N'[Identity].[Update_Permissions_ByRole]', N'P') IS NOT NULL
    DROP PROCEDURE [Identity].[Update_Permissions_ByRole];
GO

-- 2. Dọn dẹp TYPE cũ ở [dbo] và tạo lại TYPE chuẩn ở [Identity]
DROP TYPE IF EXISTS [dbo].[Permission];
DROP TYPE IF EXISTS [Identity].[Permission];
GO

CREATE TYPE [Identity].[Permission] AS TABLE(
    [RoleId] VARCHAR(50) NOT NULL,
    [Function] VARCHAR(50) NOT NULL,
    [Command] VARCHAR(50) NOT NULL
);
GO

-- 3. Tạo mới Procedure sử dụng TYPE [Identity].[Permission]
CREATE PROCEDURE [Identity].[Update_Permissions_ByRole]
    @roleId VARCHAR(50) = NULL,
    @permissions [Identity].[Permission] READONLY
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRAN;
    BEGIN TRY
        DELETE FROM [Identity].[Permissions]
        WHERE [RoleId] = @roleId;

        INSERT INTO [Identity].[Permissions] ([RoleId], [Function], [Command])
        SELECT [RoleId], [Function], [Command]
        FROM @permissions;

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
