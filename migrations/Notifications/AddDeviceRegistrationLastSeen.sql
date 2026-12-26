START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "Notifications"."__EFMigrationsHistory" WHERE "MigrationId" = '20261226212458_AddDeviceRegistrationLastSeen') THEN
    ALTER TABLE "Notifications"."DeviceRegistrations" ADD "LastSeenOn" timestamp with time zone NOT NULL DEFAULT (now());
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "Notifications"."__EFMigrationsHistory" WHERE "MigrationId" = '20261226212458_AddDeviceRegistrationLastSeen') THEN
    UPDATE "Notifications"."DeviceRegistrations"
    SET "LastSeenOn" = CASE
        WHEN "PushToken" IS NOT NULL THEN GREATEST("CreatedOn", "PushTokenUpdatedOn")
        ELSE "CreatedOn"
    END;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "Notifications"."__EFMigrationsHistory" WHERE "MigrationId" = '20261226212458_AddDeviceRegistrationLastSeen') THEN
    INSERT INTO "Notifications"."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261226212458_AddDeviceRegistrationLastSeen', '10.0.15');
    END IF;
END $EF$;
COMMIT;

