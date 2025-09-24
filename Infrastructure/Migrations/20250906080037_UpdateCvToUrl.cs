using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCvToUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CvFile",
                table: "UserProfiles");

            migrationBuilder.RenameColumn(
                name: "CvFileName",
                table: "UserProfiles",
                newName: "CvUrl");

            migrationBuilder.UpdateData(
                table: "UserProfiles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AboutMe", "Email", "ImageUrl", "Name" },
                values: new object[] { "I'm a passionate full-stack developer...", "sehani@example.com", "/profile.jpg", "Sehani Dilmika" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CvUrl",
                table: "UserProfiles",
                newName: "CvFileName");

            migrationBuilder.AddColumn<byte[]>(
                name: "CvFile",
                table: "UserProfiles",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "UserProfiles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AboutMe", "CvFile", "Email", "ImageUrl", "Name" },
                values: new object[] { "I'm a passionate full-stack developer with over 4 years of experience...", null, "hello@yourname.com", "/profileImage.jpg", "Your Name" });
        }
    }
}
