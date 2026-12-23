START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "Notifications"."__EFMigrationsHistory" WHERE "MigrationId" = '20261223233746_AddDeviceRegistrationPushTokenIndex') THEN
    CREATE INDEX "IX_DeviceRegistrations_PushToken" ON "Notifications"."DeviceRegistrations" USING hash ("PushToken") WHERE "PushToken" IS NOT NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "Notifications"."__EFMigrationsHistory" WHERE "MigrationId" = '20261223233746_AddDeviceRegistrationPushTokenIndex') THEN
    INSERT INTO "Notifications"."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261223233746_AddDeviceRegistrationPushTokenIndex', '10.0.15');
    END IF;
END $EF$;
COMMIT;

