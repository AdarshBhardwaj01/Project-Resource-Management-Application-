using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using PRM.DataAccess.Context;

#nullable disable

namespace PRM.DataAccess.Migrations;

[DbContext(typeof(PrmDbContext))]
[Migration("20260616120000_AddResourceTimesheetAccessRestored")]
public partial class AddResourceTimesheetAccessRestored : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[Resources]') AND name = 'IsTimesheetAccessRestored')
            BEGIN
                ALTER TABLE [Resources] ADD [IsTimesheetAccessRestored] bit NOT NULL CONSTRAINT [DF_Resources_IsTimesheetAccessRestored] DEFAULT 0;
            END
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[Resources]') AND name = 'IsTimesheetAccessRestored')
            BEGIN
                IF EXISTS (SELECT 1 FROM sys.default_constraints WHERE name = 'DF_Resources_IsTimesheetAccessRestored')
                    ALTER TABLE [Resources] DROP CONSTRAINT [DF_Resources_IsTimesheetAccessRestored];
                ALTER TABLE [Resources] DROP COLUMN [IsTimesheetAccessRestored];
            END
            """);
    }
}
