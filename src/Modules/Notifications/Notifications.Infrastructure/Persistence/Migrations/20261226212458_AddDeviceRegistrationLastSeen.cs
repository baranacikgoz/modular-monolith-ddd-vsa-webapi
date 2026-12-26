using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Notifications.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDeviceRegistrationLastSeen : Migration
    {
        /// <summary>
        ///     The latest moment each older row is known to have been in use. An app registers its push token when it starts, so
        ///     the time of a token that is still there is such a moment. The time of a token that was taken away is not: the
        ///     server takes away the ones the push provider no longer knows. What is left is the first sign-in.
        /// </summary>
        public const string BackfillSql = """
            UPDATE "Notifications"."DeviceRegistrations"
            SET "LastSeenOn" = CASE
                WHEN "PushToken" IS NOT NULL THEN GREATEST("CreatedOn", "PushTokenUpdatedOn")
                ELSE "CreatedOn"
            END;
            """;

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "LastSeenOn",
                schema: "Notifications",
                table: "DeviceRegistrations",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.Sql(BackfillSql);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastSeenOn",
                schema: "Notifications",
                table: "DeviceRegistrations");
        }
    }
}
