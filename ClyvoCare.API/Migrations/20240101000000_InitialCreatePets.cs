using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClyvoCare.API.Migrations;

/// <inheritdoc />
public partial class InitialCreatePets : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "TB_CLYVO_PETS",
            columns: table => new
            {
                PET_ID = table.Column<long>(type: "NUMBER(19)", nullable: false)
                    .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                PET_NAME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                PET_SPECIES = table.Column<int>(type: "NUMBER(10)", nullable: false),
                PET_BREED = table.Column<string>(type: "NVARCHAR2(80)", maxLength: 80, nullable: true),
                PET_BIRTH_DATE = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                PET_GENDER = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: false),
                PET_WEIGHT_KG = table.Column<decimal>(type: "NUMBER(6,2)", nullable: true),
                OWNER_NAME = table.Column<string>(type: "NVARCHAR2(120)", maxLength: 120, nullable: false),
                OWNER_PHONE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: true),
                OWNER_EMAIL = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: true),
                PET_NOTES = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true),
                PET_IS_ACTIVE = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 1),
                PET_CREATED_AT = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false, defaultValueSql: "SYSDATE"),
                PET_UPDATED_AT = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TB_CLYVO_PETS", x => x.PET_ID);
            });

        migrationBuilder.CreateIndex(
            name: "IDX_PETS_OWNER_NAME",
            table: "TB_CLYVO_PETS",
            column: "OWNER_NAME");

        migrationBuilder.CreateIndex(
            name: "IDX_PETS_SPECIES",
            table: "TB_CLYVO_PETS",
            column: "PET_SPECIES");

        migrationBuilder.CreateIndex(
            name: "IDX_PETS_IS_ACTIVE",
            table: "TB_CLYVO_PETS",
            column: "PET_IS_ACTIVE");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "TB_CLYVO_PETS");
    }
}
