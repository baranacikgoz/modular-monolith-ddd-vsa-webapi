using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Notifications.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDeviceRegistrationPushTokenIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_DeviceRegistrations_PushToken",
                schema: "Notifications",
                table: "DeviceRegistrations",
                column: "PushToken",
                filter: "\"PushToken\" IS NOT NULL")
                .Annotation("Npgsql:IndexMethod", "hash");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DeviceRegistrations_PushToken",
                schema: "Notifications",
                table: "DeviceRegistrations");
        }
    }
}
