using Microsoft.EntityFrameworkCore;
using PRM.DataAccess.Context;

namespace PRM.DataAccess.Helpers;

public static class IdentityReseedHelper
{
    private static readonly string[] IdentityTables =
    [
        "Users",
        "Roles",
        "USER_ROLE",
        "Skills",
        "ResourceSkills",
        "Projects",
        "Milestones",
        "Allocations",
        "Timesheets",
        "TimesheetEntries",
        "SystemConfigs"
    ];

    public static async Task ReseedStaleIdentitiesAsync(
        PrmDbContext context,
        CancellationToken cancellationToken = default)
    {
        foreach (var tableName in IdentityTables)
        {
            await ReseedUsersTableIfNeededAsync(context, tableName, cancellationToken);
        }
    }

    private static async Task ReseedUsersTableIfNeededAsync(
        PrmDbContext context,
        string tableName,
        CancellationToken cancellationToken)
    {
        if (tableName != "Users")
        {
            await ReseedGenericTableIfAheadAsync(context, tableName, cancellationToken);
            return;
        }

        await context.Database.ExecuteSqlRawAsync(
            """
            DECLARE @MaxId INT = (SELECT ISNULL(MAX([Id]), 0) FROM [Users]);
            DECLARE @CurrentIdent INT = CAST(IDENT_CURRENT(N'Users') AS INT);
            DECLARE @LowMaxId INT = (SELECT ISNULL(MAX([Id]), 0) FROM [Users] WHERE [Id] < 1000);
            DECLARE @HighMinId INT = (SELECT MIN([Id]) FROM [Users] WHERE [Id] >= 1000);

            IF @CurrentIdent > @MaxId
            BEGIN
                DBCC CHECKIDENT (N'Users', RESEED, @MaxId);
            END
            ELSE IF @HighMinId IS NOT NULL AND (@HighMinId - @LowMaxId) > 100
            BEGIN
                DBCC CHECKIDENT (N'Users', RESEED, @LowMaxId);
            END
            """,
            cancellationToken);
    }

    private static async Task ReseedGenericTableIfAheadAsync(
        PrmDbContext context,
        string tableName,
        CancellationToken cancellationToken)
    {
        var sql = $"""
            IF OBJECT_ID(N'{tableName}', N'U') IS NOT NULL
            BEGIN
                DECLARE @MaxId INT = (SELECT ISNULL(MAX([Id]), 0) FROM [{tableName}]);
                DECLARE @CurrentIdent INT = CAST(IDENT_CURRENT(N'{tableName}') AS INT);
                IF @CurrentIdent > @MaxId
                BEGIN
                    DBCC CHECKIDENT (N'{tableName}', RESEED, @MaxId);
                END
            END
            """;

        await context.Database.ExecuteSqlRawAsync(sql, cancellationToken);
    }
}
