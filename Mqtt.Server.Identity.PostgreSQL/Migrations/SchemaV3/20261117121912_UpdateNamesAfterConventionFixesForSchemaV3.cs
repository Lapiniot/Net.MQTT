using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mqtt.Server.Identity.PostgreSQL.Migrations.SchemaV3;

/// <inheritdoc />
public partial class UpdateNamesAfterConventionFixesForSchemaV3 : Migration
{
    /// <inheritdoc />
    protected override void Up([NotNull] MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_identity_user_passkey_string_asp_net_users_application_user_id",
            table: "asp_net_user_passkeys");

        migrationBuilder.DropPrimaryKey(
            name: "pk_identity_user_passkey_string",
            table: "asp_net_user_passkeys");

        migrationBuilder.RenameIndex(
            name: "ix_identity_user_passkey_string_user_id",
            table: "asp_net_user_passkeys",
            newName: "ix_asp_net_user_passkeys_user_id");

        migrationBuilder.AddPrimaryKey(
            name: "pk_asp_net_user_passkeys",
            table: "asp_net_user_passkeys",
            column: "credential_id");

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
            name: "fk_asp_net_user_passkeys_asp_net_users_user_id",
            table: "asp_net_user_passkeys");

        migrationBuilder.DropPrimaryKey(
            name: "pk_asp_net_user_passkeys",
            table: "asp_net_user_passkeys");

        migrationBuilder.RenameIndex(
            name: "ix_asp_net_user_passkeys_user_id",
            table: "asp_net_user_passkeys",
            newName: "ix_identity_user_passkey_string_user_id");

        migrationBuilder.AddPrimaryKey(
            name: "pk_identity_user_passkey_string",
            table: "asp_net_user_passkeys",
            column: "credential_id");

        migrationBuilder.AddForeignKey(
            name: "fk_identity_user_passkey_string_asp_net_users_application_user_id",
            table: "asp_net_user_passkeys",
            column: "user_id",
            principalTable: "asp_net_users",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);
    }
}