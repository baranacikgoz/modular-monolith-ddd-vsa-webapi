START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "Notifications"."__EFMigrationsHistory" WHERE "MigrationId" = '20261223082652_AddAlertRecipientPhoneNumber') THEN
    ALTER TABLE "Notifications"."AlertRecipients" ALTER COLUMN "Email" DROP NOT NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "Notifications"."__EFMigrationsHistory" WHERE "MigrationId" = '20261223082652_AddAlertRecipientPhoneNumber') THEN
    ALTER TABLE "Notifications"."AlertRecipients" ADD "PhoneNumber" character varying(15);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "Notifications"."__EFMigrationsHistory" WHERE "MigrationId" = '20261223082652_AddAlertRecipientPhoneNumber') THEN
    INSERT INTO "Notifications"."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261223082652_AddAlertRecipientPhoneNumber', '10.0.15');
    END IF;
END $EF$;
COMMIT;

