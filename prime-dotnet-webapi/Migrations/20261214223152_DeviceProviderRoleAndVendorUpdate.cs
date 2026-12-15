using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Prime.Migrations
{
    /// <inheritdoc />
    public partial class DeviceProviderRoleAndVendorUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Discontinued",
                table: "VendorLookup",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "DeviceProviderRoleLookup",
                keyColumn: "Code",
                keyValue: 7,
                column: "Certified",
                value: false);

            migrationBuilder.UpdateData(
                table: "DeviceProviderRoleLookup",
                keyColumn: "Code",
                keyValue: 8,
                column: "Certified",
                value: false);

            migrationBuilder.UpdateData(
                table: "DeviceProviderRoleLookup",
                keyColumn: "Code",
                keyValue: 9,
                column: "Certified",
                value: false);

            migrationBuilder.UpdateData(
                table: "DeviceProviderRoleLookup",
                keyColumn: "Code",
                keyValue: 10,
                column: "Certified",
                value: false);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 1,
                column: "Discontinued",
                value: false);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 2,
                column: "Discontinued",
                value: false);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 3,
                column: "Discontinued",
                value: false);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 4,
                column: "Discontinued",
                value: false);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 5,
                column: "Discontinued",
                value: false);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 6,
                column: "Discontinued",
                value: false);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 7,
                column: "Discontinued",
                value: false);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 8,
                column: "Discontinued",
                value: false);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 9,
                column: "Discontinued",
                value: false);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 10,
                column: "Discontinued",
                value: true);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 14,
                column: "Discontinued",
                value: false);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 15,
                column: "Discontinued",
                value: true);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 21,
                column: "Discontinued",
                value: false);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 22,
                column: "Discontinued",
                value: false);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 23,
                column: "Discontinued",
                value: false);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 24,
                column: "Discontinued",
                value: false);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 25,
                column: "Discontinued",
                value: false);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 26,
                column: "Discontinued",
                value: false);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 27,
                column: "Discontinued",
                value: false);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 28,
                column: "Discontinued",
                value: false);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 29,
                column: "Discontinued",
                value: false);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 30,
                column: "Discontinued",
                value: false);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 31,
                column: "Discontinued",
                value: false);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 32,
                column: "Discontinued",
                value: false);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 33,
                column: "Discontinued",
                value: false);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 34,
                column: "Discontinued",
                value: false);

            migrationBuilder.UpdateData(
                table: "VendorLookup",
                keyColumn: "Code",
                keyValue: 35,
                column: "Discontinued",
                value: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Discontinued",
                table: "VendorLookup");

            migrationBuilder.UpdateData(
                table: "DeviceProviderRoleLookup",
                keyColumn: "Code",
                keyValue: 7,
                column: "Certified",
                value: true);

            migrationBuilder.UpdateData(
                table: "DeviceProviderRoleLookup",
                keyColumn: "Code",
                keyValue: 8,
                column: "Certified",
                value: true);

            migrationBuilder.UpdateData(
                table: "DeviceProviderRoleLookup",
                keyColumn: "Code",
                keyValue: 9,
                column: "Certified",
                value: true);

            migrationBuilder.UpdateData(
                table: "DeviceProviderRoleLookup",
                keyColumn: "Code",
                keyValue: 10,
                column: "Certified",
                value: true);
        }
    }
}
