using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MachinesManagementSystem.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261214090552_AggregatedMachineDatas : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AggregatedMachineDatas",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AggregatedMachineDataValueType = table.Column<short>(type: "smallint", nullable: false),
                AggregationDateTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                AggregationDuration = table.Column<int>(type: "integer", nullable: false),
                Avg = table.Column<double>(type: "double precision", nullable: false),
                MachineId = table.Column<Guid>(type: "uuid", nullable: false),
                Max = table.Column<double>(type: "double precision", nullable: false),
                Min = table.Column<double>(type: "double precision", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AggregatedMachineDatas", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AggregatedMachineDatas");
    }
}
