using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mqtt.Server.Identity.PostgreSQL.Migrations.SchemaV2;

/// <inheritdoc />
public partial class UpdateNamesAfterConventionFixes : Migration
{
    /// <inheritdoc />
    protected override void Up([NotNull] MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_identity_role_claim_string_asp_net_roles_identity_role_id",
            table: "asp_net_role_claims");

        migrationBuilder.DropForeignKey(
            name: "fk_identity_user_claim_string_asp_net_users_application_user_id",
            table: "asp_net_user_claims");

        migrationBuilder.DropForeignKey(
            name: "fk_identity_user_login_string_asp_net_users_application_user_id",
            table: "asp_net_user_logins");

        migrationBuilder.DropForeignKey(
            name: "fk_identity_user_role_string_asp_net_roles_identity_role_id",
            table: "asp_net_user_roles");

        migrationBuilder.DropForeignKey(
            name: "fk_identity_user_role_string_asp_net_users_application_user_id",
            table: "asp_net_user_roles");

        migrationBuilder.DropForeignKey(
            name: "fk_identity_user_token_string_asp_net_users_application_user_id",
            table: "asp_net_user_tokens");

        migrationBuilder.DropForeignKey(
            name: "fk_identity_user_passkey_string_asp_net_users_application_user_id",
            table: "asp_net_user_passkeys");

        migrationBuilder.DropPrimaryKey(
            name: "pk_application_user",
            table: "asp_net_users");

        migrationBuilder.DropPrimaryKey(
            name: "pk_identity_user_token_string",
            table: "asp_net_user_tokens");

        migrationBuilder.DropPrimaryKey(
            name: "pk_identity_user_role_string",
            table: "asp_net_user_roles");

        migrationBuilder.DropPrimaryKey(
            name: "pk_identity_user_login_string",
            table: "asp_net_user_logins");

        migrationBuilder.DropPrimaryKey(
            name: "pk_identity_user_claim_string",
            table: "asp_net_user_claims");

        migrationBuilder.DropPrimaryKey(
            name: "pk_identity_role",
            table: "asp_net_roles");

        migrationBuilder.DropPrimaryKey(
            name: "pk_identity_role_claim_string",
            table: "asp_net_role_claims");

        migrationBuilder.DropPrimaryKey(
            name: "pk_identity_user_passkey_string",
            table: "asp_net_user_passkeys");

        migrationBuilder.RenameIndex(
            name: "ix_identity_user_role_string_role_id",
            table: "asp_net_user_roles",
            newName: "ix_asp_net_user_roles_role_id");

        migrationBuilder.RenameIndex(
            name: "ix_identity_user_login_string_user_id",
            table: "asp_net_user_logins",
            newName: "ix_asp_net_user_logins_user_id");

        migrationBuilder.RenameIndex(
            name: "ix_identity_user_claim_string_user_id",
            table: "asp_net_user_claims",
            newName: "ix_asp_net_user_claims_user_id");

        migrationBuilder.RenameIndex(
            name: "ix_identity_role_claim_string_role_id",
            table: "asp_net_role_claims",
            newName: "ix_asp_net_role_claims_role_id");

        migrationBuilder.RenameIndex(
            name: "ix_identity_user_passkey_string_user_id",
            table: "asp_net_user_passkeys",
            newName: "ix_asp_net_user_passkeys_user_id");

        migrationBuilder.AlterColumn<string>(
            name: "phone_number",
            table: "asp_net_users",
            type: "character varying(256)",
            maxLength: 256,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "text",
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "name",
            table: "asp_net_user_tokens",
            type: "character varying(128)",
            maxLength: 128,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "text");

        migrationBuilder.AlterColumn<string>(
            name: "login_provider",
            table: "asp_net_user_tokens",
            type: "character varying(128)",
            maxLength: 128,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "text");

        migrationBuilder.AlterColumn<string>(
            name: "provider_key",
            table: "asp_net_user_logins",
            type: "character varying(128)",
            maxLength: 128,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "text");

        migrationBuilder.AlterColumn<string>(
            name: "login_provider",
            table: "asp_net_user_logins",
            type: "character varying(128)",
            maxLength: 128,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "text");

        migrationBuilder.AddPrimaryKey(
            name: "pk_asp_net_users",
            table: "asp_net_users",
            column: "id");

        migrationBuilder.AddPrimaryKey(
            name: "pk_asp_net_user_tokens",
            table: "asp_net_user_tokens",
            columns: ["user_id", "login_provider", "name"]);

        migrationBuilder.AddPrimaryKey(
            name: "pk_asp_net_user_roles",
            table: "asp_net_user_roles",
            columns: ["user_id", "role_id"]);

        migrationBuilder.AddPrimaryKey(
            name: "pk_asp_net_user_logins",
            table: "asp_net_user_logins",
            columns: ["login_provider", "provider_key"]);

        migrationBuilder.AddPrimaryKey(
            name: "pk_asp_net_user_claims",
            table: "asp_net_user_claims",
            column: "id");

        migrationBuilder.AddPrimaryKey(
            name: "pk_asp_net_roles",
            table: "asp_net_roles",
            column: "id");

        migrationBuilder.AddPrimaryKey(
            name: "pk_asp_net_role_claims",
            table: "asp_net_role_claims",
            column: "id");

        migrationBuilder.AddPrimaryKey(
            name: "pk_asp_net_user_passkeys",
            table: "asp_net_user_passkeys",
            column: "credential_id");

        migrationBuilder.AddForeignKey(
            name: "fk_asp_net_role_claims_asp_net_roles_role_id",
            table: "asp_net_role_claims",
            column: "role_id",
            principalTable: "asp_net_roles",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "fk_asp_net_user_claims_asp_net_users_user_id",
            table: "asp_net_user_claims",
            column: "user_id",
            principalTable: "asp_net_users",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "fk_asp_net_user_logins_asp_net_users_user_id",
            table: "asp_net_user_logins",
            column: "user_id",
            principalTable: "asp_net_users",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "fk_asp_net_user_roles_asp_net_roles_role_id",
            table: "asp_net_user_roles",
            column: "role_id",
            principalTable: "asp_net_roles",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "fk_asp_net_user_roles_asp_net_users_user_id",
            table: "asp_net_user_roles",
            column: "user_id",
            principalTable: "asp_net_users",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "fk_asp_net_user_tokens_asp_net_users_user_id",
            table: "asp_net_user_tokens",
            column: "user_id",
            principalTable: "asp_net_users",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "fk_asp_net_user_passkeys_asp_net_users_user_id",
            table: "asp_net_user_passkeys",
            column: "user_id",
            principalTable: "asp_net_users",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down([NotNull] MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_asp_net_role_claims_asp_net_roles_role_id",
            table: "asp_net_role_claims");

        migrationBuilder.DropForeignKey(
            name: "fk_asp_net_user_claims_asp_net_users_user_id",
            table: "asp_net_user_claims");

        migrationBuilder.DropForeignKey(
            name: "fk_asp_net_user_logins_asp_net_users_user_id",
            table: "asp_net_user_logins");

        migrationBuilder.DropForeignKey(
            name: "fk_asp_net_user_roles_asp_net_roles_role_id",
            table: "asp_net_user_roles");

        migrationBuilder.DropForeignKey(
            name: "fk_asp_net_user_roles_asp_net_users_user_id",
            table: "asp_net_user_roles");

        migrationBuilder.DropForeignKey(
            name: "fk_asp_net_user_tokens_asp_net_users_user_id",
            table: "asp_net_user_tokens");

        migrationBuilder.DropForeignKey(
            name: "fk_asp_net_user_passkeys_asp_net_users_user_id",
            table: "asp_net_user_passkeys");

        migrationBuilder.DropPrimaryKey(
            name: "pk_asp_net_users",
            table: "asp_net_users");

        migrationBuilder.DropPrimaryKey(
            name: "pk_asp_net_user_tokens",
            table: "asp_net_user_tokens");

        migrationBuilder.DropPrimaryKey(
            name: "pk_asp_net_user_roles",
            table: "asp_net_user_roles");

        migrationBuilder.DropPrimaryKey(
            name: "pk_asp_net_user_logins",
            table: "asp_net_user_logins");

        migrationBuilder.DropPrimaryKey(
            name: "pk_asp_net_user_claims",
            table: "asp_net_user_claims");

        migrationBuilder.DropPrimaryKey(
            name: "pk_asp_net_roles",
            table: "asp_net_roles");

        migrationBuilder.DropPrimaryKey(
            name: "pk_asp_net_role_claims",
            table: "asp_net_role_claims");

        migrationBuilder.DropPrimaryKey(
            name: "pk_asp_net_user_passkeys",
            table: "asp_net_user_passkeys");

        migrationBuilder.RenameIndex(
            name: "ix_asp_net_user_roles_role_id",
            table: "asp_net_user_roles",
            newName: "ix_identity_user_role_string_role_id");

        migrationBuilder.RenameIndex(
            name: "ix_asp_net_user_logins_user_id",
            table: "asp_net_user_logins",
            newName: "ix_identity_user_login_string_user_id");

        migrationBuilder.RenameIndex(
            name: "ix_asp_net_user_claims_user_id",
            table: "asp_net_user_claims",
            newName: "ix_identity_user_claim_string_user_id");

        migrationBuilder.RenameIndex(
            name: "ix_asp_net_role_claims_role_id",
            table: "asp_net_role_claims",
            newName: "ix_identity_role_claim_string_role_id");

        migrationBuilder.RenameIndex(
            name: "ix_asp_net_user_passkeys_user_id",
            table: "asp_net_user_passkeys",
            newName: "ix_identity_user_passkey_string_user_id");

        migrationBuilder.AlterColumn<string>(
            name: "phone_number",
            table: "asp_net_users",
            type: "text",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "character varying(256)",
            oldMaxLength: 256,
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "name",
            table: "asp_net_user_tokens",
            type: "text",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(128)",
            oldMaxLength: 128);

        migrationBuilder.AlterColumn<string>(
            name: "login_provider",
            table: "asp_net_user_tokens",
            type: "text",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(128)",
            oldMaxLength: 128);

        migrationBuilder.AlterColumn<string>(
            name: "provider_key",
            table: "asp_net_user_logins",
            type: "text",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(128)",
            oldMaxLength: 128);

        migrationBuilder.AlterColumn<string>(
            name: "login_provider",
            table: "asp_net_user_logins",
            type: "text",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(128)",
            oldMaxLength: 128);

        migrationBuilder.AddPrimaryKey(
            name: "pk_application_user",
            table: "asp_net_users",
            column: "id");

        migrationBuilder.AddPrimaryKey(
            name: "pk_identity_user_token_string",
            table: "asp_net_user_tokens",
            columns: ["user_id", "login_provider", "name"]);

        migrationBuilder.AddPrimaryKey(
            name: "pk_identity_user_role_string",
            table: "asp_net_user_roles",
            columns: ["user_id", "role_id"]);

        migrationBuilder.AddPrimaryKey(
            name: "pk_identity_user_login_string",
            table: "asp_net_user_logins",
            columns: ["login_provider", "provider_key"]);

        migrationBuilder.AddPrimaryKey(
            name: "pk_identity_user_claim_string",
            table: "asp_net_user_claims",
            column: "id");

        migrationBuilder.AddPrimaryKey(
            name: "pk_identity_role",
            table: "asp_net_roles",
            column: "id");

        migrationBuilder.AddPrimaryKey(
            name: "pk_identity_role_claim_string",
            table: "asp_net_role_claims",
            column: "id");

        migrationBuilder.AddPrimaryKey(
            name: "pk_identity_user_passkey_string",
            table: "asp_net_user_passkeys",
            column: "credential_id");

        migrationBuilder.AddForeignKey(
            name: "fk_identity_role_claim_string_asp_net_roles_identity_role_id",
            table: "asp_net_role_claims",
            column: "role_id",
            principalTable: "asp_net_roles",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "fk_identity_user_claim_string_asp_net_users_application_user_id",
            table: "asp_net_user_claims",
            column: "user_id",
            principalTable: "asp_net_users",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "fk_identity_user_login_string_asp_net_users_application_user_id",
            table: "asp_net_user_logins",
            column: "user_id",
            principalTable: "asp_net_users",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "fk_identity_user_role_string_asp_net_roles_identity_role_id",
            table: "asp_net_user_roles",
            column: "role_id",
            principalTable: "asp_net_roles",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "fk_identity_user_role_string_asp_net_users_application_user_id",
            table: "asp_net_user_roles",
            column: "user_id",
            principalTable: "asp_net_users",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "fk_identity_user_token_string_asp_net_users_application_user_id",
            table: "asp_net_user_tokens",
            column: "user_id",
            principalTable: "asp_net_users",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "fk_identity_user_passkey_string_asp_net_users_application_user_id",
            table: "asp_net_user_passkeys",
            column: "user_id",
            principalTable: "asp_net_users",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);
    }
}