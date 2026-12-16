using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MachinesManagementSystem.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261216072209_AbstractingMachineDataValueTypesToCheck : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "MachineValueTypesToCheck");

        migrationBuilder.DropColumn(
            name: "ValueType",
            table: "MachineDatas");

        migrationBuilder.DropColumn(
            name: "AggregatedMachineDataValueType",
            table: "AggregatedMachineDatas");

        migrationBuilder.AddColumn<Guid>(
            name: "MachineValueTypeToCheckId",
            table: "MachineDatas",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<Guid>(
            name: "MachineValueTypeToCheckId",
            table: "AggregatedMachineDatas",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.CreateTable(
            name: "MachineDataValueTypesToCheck",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                MachineId = table.Column<Guid>(type: "uuid", nullable: false),
                MaxValue = table.Column<double>(type: "double precision", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                MinValue = table.Column<double>(type: "double precision", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MachineDataValueTypesToCheck", x => x.Id);
                table.ForeignKey(
                    name: "FK_MachineDataValueTypesToCheck_Machines_MachineId",
                    column: x => x.MachineId,
                    principalTable: "Machines",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_MachineDataValueTypesToCheck_MachineId",
            table: "MachineDataValueTypesToCheck",
            column: "MachineId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "MachineDataValueTypesToCheck");

        migrationBuilder.DropColumn(
            name: "MachineValueTypeToCheckId",
            table: "MachineDatas");

        migrationBuilder.DropColumn(
            name: "MachineValueTypeToCheckId",
            table: "AggregatedMachineDatas");

        migrationBuilder.AddColumn<short>(
            name: "ValueType",
            table: "MachineDatas",
            type: "smallint",
            nullable: false,
            defaultValue: (short)0);

        migrationBuilder.AddColumn<short>(
            name: "AggregatedMachineDataValueType",
            table: "AggregatedMachineDatas",
            type: "smallint",
            nullable: false,
            defaultValue: (short)0);

        migrationBuilder.CreateTable(
            name: "MachineValueTypesToCheck",
            columns: table => new
            {
                MachineId = table.Column<Guid>(type: "uuid", nullable: false),
                ValueTypeToCheck = table.Column<short>(type: "smallint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MachineValueTypesToCheck", x => new { x.MachineId, x.ValueTypeToCheck });
                table.ForeignKey(
                    name: "FK_MachineValueTypesToCheck_Machines_MachineId",
                    column: x => x.MachineId,
                    principalTable: "Machines",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });
    }
}
