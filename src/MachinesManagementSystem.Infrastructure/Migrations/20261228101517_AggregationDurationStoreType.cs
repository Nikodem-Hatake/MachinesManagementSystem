using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MachinesManagementSystem.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261228101517_AggregationDurationStoreType : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<short>(
            name: "AggregationDuration",
            table: "AggregatedMachineDatas",
            type: "smallint",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "integer");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<int>(
            name: "AggregationDuration",
            table: "AggregatedMachineDatas",
            type: "integer",
            nullable: false,
            oldClrType: typeof(short),
            oldType: "smallint");
    }
}
