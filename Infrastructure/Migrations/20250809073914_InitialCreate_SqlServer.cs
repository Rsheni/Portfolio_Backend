using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate_SqlServer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ContactMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateSent = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Experiences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Company = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Period = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Experiences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GithubUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LiveUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Featured = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Skills",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Level = table.Column<int>(type: "int", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skills", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Technologies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Technologies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProjectTechnology",
                columns: table => new
                {
                    ProjectsId = table.Column<int>(type: "int", nullable: false),
                    TechnologiesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectTechnology", x => new { x.ProjectsId, x.TechnologiesId });
                    table.ForeignKey(
                        name: "FK_ProjectTechnology_Projects_ProjectsId",
                        column: x => x.ProjectsId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProjectTechnology_Technologies_TechnologiesId",
                        column: x => x.TechnologiesId,
                        principalTable: "Technologies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Experiences",
                columns: new[] { "Id", "Company", "Description", "Period", "Title" },
                values: new object[,]
                {
                    { 1, "Tech Innovations Inc.", "Leading frontend development for enterprise applications, mentoring junior developers.", "2022 - Present", "Senior Frontend Developer" },
                    { 2, "Digital Solutions Co.", "Developed and maintained web applications using modern technologies and best practices.", "2020 - 2022", "Full Stack Developer" },
                    { 3, "Creative Studio", "Designed user interfaces and experiences for various digital products and platforms.", "2019 - 2020", "UI/UX Designer" }
                });

            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "Id", "Description", "Featured", "GithubUrl", "Image", "LiveUrl", "Title" },
                values: new object[,]
                {
                    { 1, "A full-stack e-commerce solution with modern UI/UX, payment integration, and admin dashboard.", true, "https://github.com/yourusername/ecommerce", "/placeholder.svg?height=300&width=500", "https://your-ecommerce.com", "E-Commerce Platform" },
                    { 2, "Data visualization platform with machine learning insights and real-time analytics.", true, "https://github.com/yourusername/ai-analytics", "/placeholder.svg?height=300&width=500", "https://your-analytics.com", "AI-Powered Analytics" },
                    { 3, "Cross-platform fitness tracking app with social features and personalized workouts.", false, "https://github.com/yourusername/fitness-app", "/placeholder.svg?height=300&width=500", "https://your-fitness-app.com", "Mobile Fitness App" },
                    { 4, "The very website you are looking at now! Built with React, .NET, and PostgreSQL.", true, "https://github.com/yourusername/portfolio", "/placeholder.svg?height=300&width=500", "#", "My Portfolio Website" }
                });

            migrationBuilder.InsertData(
                table: "Skills",
                columns: new[] { "Id", "Category", "Level", "Name" },
                values: new object[,]
                {
                    { 1, "Frontend", 95, "React" },
                    { 2, "Language", 90, "TypeScript" },
                    { 3, "Framework", 88, "Next.js" },
                    { 4, "Design", 85, "UI/UX Design" },
                    { 5, "Mobile", 80, "Mobile Dev" },
                    { 6, "Backend", 82, "Node.js" }
                });

            migrationBuilder.InsertData(
                table: "Technologies",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "React" },
                    { 2, "TypeScript" },
                    { 3, "Node.js" },
                    { 4, "PostgreSQL" },
                    { 5, "Python" },
                    { 6, "D3.js" },
                    { 7, "TensorFlow" },
                    { 8, "React Native" },
                    { 9, "Firebase" },
                    { 10, "Redux" },
                    { 11, ".NET" }
                });

            migrationBuilder.InsertData(
                table: "ProjectTechnology",
                columns: new[] { "ProjectsId", "TechnologiesId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 2 },
                    { 1, 3 },
                    { 1, 4 },
                    { 2, 1 },
                    { 2, 5 },
                    { 2, 6 },
                    { 2, 7 },
                    { 3, 3 },
                    { 3, 8 },
                    { 3, 9 },
                    { 3, 10 },
                    { 4, 1 },
                    { 4, 2 },
                    { 4, 11 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProjectTechnology_TechnologiesId",
                table: "ProjectTechnology",
                column: "TechnologiesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContactMessages");

            migrationBuilder.DropTable(
                name: "Experiences");

            migrationBuilder.DropTable(
                name: "ProjectTechnology");

            migrationBuilder.DropTable(
                name: "Skills");

            migrationBuilder.DropTable(
                name: "Projects");

            migrationBuilder.DropTable(
                name: "Technologies");
        }
    }
}
