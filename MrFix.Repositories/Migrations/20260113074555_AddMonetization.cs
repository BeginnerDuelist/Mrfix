using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MrFix.Repositories.Migrations
{
    /// <inheritdoc />
    public partial class AddMonetization : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Logs",
                columns: table => new
                {
                    LogId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Level = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Message = table.Column<string>(type: "text", nullable: false),
                    LoggerName = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Timestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ExceptionMessage = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    ExceptionType = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    StackTrace = table.Column<string>(type: "text", nullable: true),
                    InnerException = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    ExceptionSource = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    HttpMethod = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    RequestPath = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    QueryString = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    RouteParameters = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    RequestBody = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    RequestHeaders = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    StatusCode = table.Column<int>(type: "integer", nullable: true),
                    ResponseBody = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    ResponseTimeMs = table.Column<long>(type: "bigint", nullable: true),
                    IpAddress = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    UserAgent = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    UserId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Username = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    CustomData = table.Column<string>(type: "text", nullable: true),
                    Environment = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    MachineName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ApplicationName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    CorrelationId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Logs", x => x.LogId);
                });

            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    PermissionId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.PermissionId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FullName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    PhoneNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    PasswordHash = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    AvatarStorageReference = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    EmailVerified = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    PhoneVerified = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    PreferredLanguage = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false, defaultValue: "Ro"),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NameRo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    NameRu = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    DescriptionRo = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    DescriptionRu = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Icon = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                    table.ForeignKey(
                        name: "FK_Categories_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Categories_Users_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Companies",
                columns: table => new
                {
                    CompanyId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Rating = table.Column<decimal>(type: "numeric(3,2)", precision: 3, scale: 2, nullable: false, defaultValue: 0m),
                    Reviews = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    Region = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Services = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    ImageUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    PhoneNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.CompanyId);
                    table.ForeignKey(
                        name: "FK_Companies_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Companies_Users_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Districts",
                columns: table => new
                {
                    DistrictId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Districts", x => x.DistrictId);
                    table.ForeignKey(
                        name: "FK_Districts_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Districts_Users_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FAQs",
                columns: table => new
                {
                    FaqId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Question = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Answer = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FAQs", x => x.FaqId);
                    table.ForeignKey(
                        name: "FK_FAQs_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_FAQs_Users_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "ProfessionalProfiles",
                columns: table => new
                {
                    ProfessionalProfileId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Bio = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ExperienceYears = table.Column<int>(type: "integer", nullable: true),
                    HourlyRate = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    IsVerified = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    VerifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    VerifiedBy = table.Column<int>(type: "integer", nullable: true),
                    TotalJobsCompleted = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    AverageRating = table.Column<decimal>(type: "numeric(3,2)", precision: 3, scale: 2, nullable: false, defaultValue: 0m),
                    TotalReviews = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    ResponseTime = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfessionalProfiles", x => x.ProfessionalProfileId);
                    table.ForeignKey(
                        name: "FK_ProfessionalProfiles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProfessionalProfiles_Users_VerifiedBy",
                        column: x => x.VerifiedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Quotes",
                columns: table => new
                {
                    QuoteId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Region = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    District = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Phone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    Location = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "Pending"),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quotes", x => x.QuoteId);
                    table.ForeignKey(
                        name: "FK_Quotes_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Quotes_Users_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    RefreshTokenId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Token = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    RevokedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ReplacedByToken = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    DeviceInfo = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IpAddress = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.RefreshTokenId);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    RoleId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.RoleId);
                    table.ForeignKey(
                        name: "FK_Roles_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Roles_Users_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SubscriptionPlans",
                columns: table => new
                {
                    SubscriptionPlanId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PlanType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    NameRo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    NameRu = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    DescriptionRo = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    DescriptionRu = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Price = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    YearlyPrice = table.Column<decimal>(type: "numeric(10,2)", nullable: true),
                    JobRequestsLimit = table.Column<int>(type: "integer", nullable: true),
                    QuotesLimit = table.Column<int>(type: "integer", nullable: true),
                    CommissionPercentage = table.Column<decimal>(type: "numeric(5,2)", nullable: false, defaultValue: 0m),
                    HasVerifiedBadge = table.Column<bool>(type: "boolean", nullable: false),
                    HasSearchPriority = table.Column<bool>(type: "boolean", nullable: false),
                    HasAdvancedStats = table.Column<bool>(type: "boolean", nullable: false),
                    HasPriorityNotifications = table.Column<bool>(type: "boolean", nullable: false),
                    HasDirectChat = table.Column<bool>(type: "boolean", nullable: false),
                    CanCreateUrgent = table.Column<bool>(type: "boolean", nullable: false),
                    HasInsurance = table.Column<bool>(type: "boolean", nullable: false),
                    HasPrioritySupport = table.Column<bool>(type: "boolean", nullable: false),
                    CanExportData = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsDefault = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    FeaturesJson = table.Column<string>(type: "text", nullable: true),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubscriptionPlans", x => x.SubscriptionPlanId);
                    table.ForeignKey(
                        name: "FK_SubscriptionPlans_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubscriptionPlans_Users_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UsageLimits",
                columns: table => new
                {
                    UsageLimitId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    LimitType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CurrentUsage = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    LimitValue = table.Column<int>(type: "integer", nullable: false),
                    ResetDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ResetPeriodDays = table.Column<int>(type: "integer", nullable: false, defaultValue: 30),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsageLimits", x => x.UsageLimitId);
                    table.ForeignKey(
                        name: "FK_UsageLimits_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UsageLimits_Users_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UsageLimits_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserPermissionRestrictions",
                columns: table => new
                {
                    UserPermissionRestrictionId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    PermissionId = table.Column<int>(type: "integer", nullable: false),
                    CompanyId = table.Column<int>(type: "integer", nullable: true),
                    Reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ExpiresAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPermissionRestrictions", x => x.UserPermissionRestrictionId);
                    table.ForeignKey(
                        name: "FK_UserPermissionRestrictions_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "CompanyId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserPermissionRestrictions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "PermissionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserPermissionRestrictions_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserPermissionRestrictions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Localities",
                columns: table => new
                {
                    LocalityId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DistrictId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Localities", x => x.LocalityId);
                    table.ForeignKey(
                        name: "FK_Localities_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "DistrictId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Localities_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Localities_Users_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Favorites",
                columns: table => new
                {
                    FavoriteId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    ProfessionalProfileId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favorites", x => x.FavoriteId);
                    table.ForeignKey(
                        name: "FK_Favorites_ProfessionalProfiles_ProfessionalProfileId",
                        column: x => x.ProfessionalProfileId,
                        principalTable: "ProfessionalProfiles",
                        principalColumn: "ProfessionalProfileId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Favorites_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProfessionalServices",
                columns: table => new
                {
                    ProfessionalServiceId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProfessionalProfileId = table.Column<int>(type: "integer", nullable: false),
                    CategoryId = table.Column<int>(type: "integer", nullable: false),
                    CustomDescription = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfessionalServices", x => x.ProfessionalServiceId);
                    table.ForeignKey(
                        name: "FK_ProfessionalServices_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProfessionalServices_ProfessionalProfiles_ProfessionalProfi~",
                        column: x => x.ProfessionalProfileId,
                        principalTable: "ProfessionalProfiles",
                        principalColumn: "ProfessionalProfileId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VerificationDocuments",
                columns: table => new
                {
                    VerificationDocumentId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProfessionalProfileId = table.Column<int>(type: "integer", nullable: false),
                    DocumentType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    StorageReference = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    FileName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "Pending"),
                    ReviewedBy = table.Column<int>(type: "integer", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RejectionReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VerificationDocuments", x => x.VerificationDocumentId);
                    table.ForeignKey(
                        name: "FK_VerificationDocuments_ProfessionalProfiles_ProfessionalProf~",
                        column: x => x.ProfessionalProfileId,
                        principalTable: "ProfessionalProfiles",
                        principalColumn: "ProfessionalProfileId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VerificationDocuments_Users_ReviewedBy",
                        column: x => x.ReviewedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "RolePermissions",
                columns: table => new
                {
                    RoleId = table.Column<int>(type: "integer", nullable: false),
                    PermissionId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermissions", x => new { x.RoleId, x.PermissionId });
                    table.ForeignKey(
                        name: "FK_RolePermissions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "PermissionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "RoleId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserCompanyRoles",
                columns: table => new
                {
                    UserCompanyRoleId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    CompanyId = table.Column<int>(type: "integer", nullable: true),
                    RoleId = table.Column<int>(type: "integer", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserCompanyRoles", x => x.UserCompanyRoleId);
                    table.ForeignKey(
                        name: "FK_UserCompanyRoles_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "CompanyId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserCompanyRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "RoleId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserCompanyRoles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Subscriptions",
                columns: table => new
                {
                    SubscriptionId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    SubscriptionPlanId = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "Active"),
                    StartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AutoRenew = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    NextBillingDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PricePaid = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    CancelledAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CancellationReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subscriptions", x => x.SubscriptionId);
                    table.ForeignKey(
                        name: "FK_Subscriptions_SubscriptionPlans_SubscriptionPlanId",
                        column: x => x.SubscriptionPlanId,
                        principalTable: "SubscriptionPlans",
                        principalColumn: "SubscriptionPlanId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Subscriptions_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Subscriptions_Users_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Subscriptions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "JobRequests",
                columns: table => new
                {
                    JobRequestId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    CategoryId = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    DistrictId = table.Column<int>(type: "integer", nullable: false),
                    LocalityId = table.Column<int>(type: "integer", nullable: true),
                    Address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Budget = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Urgency = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "Flexible"),
                    PreferredDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "Open"),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobRequests", x => x.JobRequestId);
                    table.ForeignKey(
                        name: "FK_JobRequests_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobRequests_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "DistrictId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobRequests_Localities_LocalityId",
                        column: x => x.LocalityId,
                        principalTable: "Localities",
                        principalColumn: "LocalityId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobRequests_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QuoteAddresses",
                columns: table => new
                {
                    QuoteAddressId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    QuoteId = table.Column<int>(type: "integer", nullable: false),
                    LocalityId = table.Column<int>(type: "integer", nullable: false),
                    Street = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    StreetNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Building = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Entrance = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Apartment = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuoteAddresses", x => x.QuoteAddressId);
                    table.ForeignKey(
                        name: "FK_QuoteAddresses_Localities_LocalityId",
                        column: x => x.LocalityId,
                        principalTable: "Localities",
                        principalColumn: "LocalityId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QuoteAddresses_Quotes_QuoteId",
                        column: x => x.QuoteId,
                        principalTable: "Quotes",
                        principalColumn: "QuoteId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QuoteAddresses_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QuoteAddresses_Users_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ServiceAreas",
                columns: table => new
                {
                    ServiceAreaId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProfessionalProfileId = table.Column<int>(type: "integer", nullable: false),
                    DistrictId = table.Column<int>(type: "integer", nullable: false),
                    LocalityId = table.Column<int>(type: "integer", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceAreas", x => x.ServiceAreaId);
                    table.ForeignKey(
                        name: "FK_ServiceAreas_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "DistrictId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ServiceAreas_Localities_LocalityId",
                        column: x => x.LocalityId,
                        principalTable: "Localities",
                        principalColumn: "LocalityId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ServiceAreas_ProfessionalProfiles_ProfessionalProfileId",
                        column: x => x.ProfessionalProfileId,
                        principalTable: "ProfessionalProfiles",
                        principalColumn: "ProfessionalProfileId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    PaymentId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    SubscriptionId = table.Column<int>(type: "integer", nullable: true),
                    Amount = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false, defaultValue: "MDL"),
                    PaymentType = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "Pending"),
                    TransactionId = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    PaymentGateway = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    MetadataJson = table.Column<string>(type: "text", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ErrorMessage = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.PaymentId);
                    table.ForeignKey(
                        name: "FK_Payments_Subscriptions_SubscriptionId",
                        column: x => x.SubscriptionId,
                        principalTable: "Subscriptions",
                        principalColumn: "SubscriptionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Payments_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Payments_Users_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Payments_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "JobRequestAttachments",
                columns: table => new
                {
                    JobRequestAttachmentId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    JobRequestId = table.Column<int>(type: "integer", nullable: false),
                    StorageReference = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    FileName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    FileType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    FileSize = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobRequestAttachments", x => x.JobRequestAttachmentId);
                    table.ForeignKey(
                        name: "FK_JobRequestAttachments_JobRequests_JobRequestId",
                        column: x => x.JobRequestId,
                        principalTable: "JobRequests",
                        principalColumn: "JobRequestId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QuoteResponses",
                columns: table => new
                {
                    QuoteResponseId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    JobRequestId = table.Column<int>(type: "integer", nullable: false),
                    ProfessionalProfileId = table.Column<int>(type: "integer", nullable: false),
                    Price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false, defaultValue: "MDL"),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    EstimatedDuration = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    IncludedMaterials = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "Pending"),
                    ValidUntil = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuoteResponses", x => x.QuoteResponseId);
                    table.ForeignKey(
                        name: "FK_QuoteResponses_JobRequests_JobRequestId",
                        column: x => x.JobRequestId,
                        principalTable: "JobRequests",
                        principalColumn: "JobRequestId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QuoteResponses_ProfessionalProfiles_ProfessionalProfileId",
                        column: x => x.ProfessionalProfileId,
                        principalTable: "ProfessionalProfiles",
                        principalColumn: "ProfessionalProfileId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    ReviewId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    JobRequestId = table.Column<int>(type: "integer", nullable: true),
                    ProfessionalProfileId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Rating = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Comment = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    ProfessionalResponse = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ProfessionalRespondedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsVerifiedPurchase = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    HelpfulVotes = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "Pending"),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.ReviewId);
                    table.CheckConstraint("CK_Review_Rating", "\"Rating\" >= 1 AND \"Rating\" <= 5");
                    table.ForeignKey(
                        name: "FK_Reviews_JobRequests_JobRequestId",
                        column: x => x.JobRequestId,
                        principalTable: "JobRequests",
                        principalColumn: "JobRequestId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Reviews_ProfessionalProfiles_ProfessionalProfileId",
                        column: x => x.ProfessionalProfileId,
                        principalTable: "ProfessionalProfiles",
                        principalColumn: "ProfessionalProfileId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reviews_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PremiumFeatures",
                columns: table => new
                {
                    PremiumFeatureId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    FeatureType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    PaymentId = table.Column<int>(type: "integer", nullable: true),
                    ActivatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    RelatedEntityId = table.Column<int>(type: "integer", nullable: true),
                    RelatedEntityType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PremiumFeatures", x => x.PremiumFeatureId);
                    table.ForeignKey(
                        name: "FK_PremiumFeatures_Payments_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "Payments",
                        principalColumn: "PaymentId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PremiumFeatures_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PremiumFeatures_Users_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PremiumFeatures_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReviewAttachments",
                columns: table => new
                {
                    ReviewAttachmentId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ReviewId = table.Column<int>(type: "integer", nullable: false),
                    StorageReference = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    FileName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReviewAttachments", x => x.ReviewAttachmentId);
                    table.ForeignKey(
                        name: "FK_ReviewAttachments_Reviews_ReviewId",
                        column: x => x.ReviewId,
                        principalTable: "Reviews",
                        principalColumn: "ReviewId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReviewHelpfulVotes",
                columns: table => new
                {
                    ReviewHelpfulVoteId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ReviewId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReviewHelpfulVotes", x => x.ReviewHelpfulVoteId);
                    table.ForeignKey(
                        name: "FK_ReviewHelpfulVotes_Reviews_ReviewId",
                        column: x => x.ReviewId,
                        principalTable: "Reviews",
                        principalColumn: "ReviewId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReviewHelpfulVotes_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CreatedAtUtc", "CreatedBy", "DescriptionRo", "DescriptionRu", "Icon", "IsActive", "NameRo", "NameRu", "SortOrder", "UpdatedAtUtc", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Reparații țevi, eliminare scurgeri, instalare accesorii.", "Ремонт труб, устранение протечек, установка аксессуаров.", "FaWrench", true, "Instalații sanitare", "Сантехника", 1, null, null },
                    { 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Cablare, iluminat și inspecții de siguranță electrică.", "Проводка, освещение и проверка электробезопасности.", "FaBolt", true, "Electricitate", "Электрика", 2, null, null },
                    { 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Servicii de curățenie pentru casă și birou.", "Услуги уборки дома и офиса.", "FaBroom", true, "Curățenie", "Уборка", 3, null, null },
                    { 4, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Diagnosticare și reparații pentru aparate de bucătărie.", "Диагностика и ремонт кухонной техники.", "FaTools", true, "Reparații electrocasnice", "Ремонт бытовой техники", 4, null, null },
                    { 5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Întreținere și reparații sisteme HVAC.", "Обслуживание и ремонт систем HVAC.", "FaFan", true, "Climatizare și ventilație", "Кондиционирование и вентиляция", 5, null, null },
                    { 6, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Lucrări de construcție, renovare și finisare.", "Строительные, ремонтные и отделочные работы.", "FaHardHat", true, "Construcții și renovări", "Строительство и ремонт", 6, null, null },
                    { 7, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Întreținere grădină, peisagistică, tăiere arbori.", "Уход за садом, ландшафтный дизайн, обрезка деревьев.", "FaLeaf", true, "Grădinărit", "Садоводство", 7, null, null },
                    { 8, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Servicii de transport marfă și mutări.", "Услуги грузоперевозок и переездов.", "FaTruck", true, "Transport și mutări", "Транспорт и переезды", 8, null, null }
                });

            migrationBuilder.InsertData(
                table: "Districts",
                columns: new[] { "DistrictId", "Code", "CreatedAtUtc", "CreatedBy", "Name", "UpdatedAtUtc", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "CHI", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Chișinău", null, null },
                    { 2, "BAL", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Bălți", null, null },
                    { 3, "AN", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Anenii Noi", null, null },
                    { 4, "BS", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Basarabeasca", null, null },
                    { 5, "BR", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Briceni", null, null },
                    { 6, "CA", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Cahul", null, null },
                    { 7, "CT", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Cantemir", null, null },
                    { 8, "CL", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Călărași", null, null },
                    { 9, "CS", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Căușeni", null, null },
                    { 10, "CM", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Cimișlia", null, null },
                    { 11, "CR", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Criuleni", null, null },
                    { 12, "DO", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Dondușeni", null, null },
                    { 13, "DR", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Drochia", null, null },
                    { 14, "DU", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Dubăsari", null, null },
                    { 15, "ED", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Edineț", null, null },
                    { 16, "FA", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Fălești", null, null },
                    { 17, "FL", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Florești", null, null },
                    { 18, "GL", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Glodeni", null, null },
                    { 19, "HI", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Hîncești", null, null },
                    { 20, "IA", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Ialoveni", null, null },
                    { 21, "LE", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Leova", null, null },
                    { 22, "NI", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Nisporeni", null, null },
                    { 23, "OC", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Ocnița", null, null },
                    { 24, "OR", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Orhei", null, null },
                    { 25, "RE", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Rezina", null, null },
                    { 26, "RI", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Rîșcani", null, null },
                    { 27, "SI", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Sîngerei", null, null },
                    { 28, "SO", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Soroca", null, null },
                    { 29, "ST", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Strășeni", null, null },
                    { 30, "SD", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Șoldănești", null, null },
                    { 31, "SV", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Ștefan Vodă", null, null },
                    { 32, "TA", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Taraclia", null, null },
                    { 33, "TE", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Telenești", null, null },
                    { 34, "UN", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Ungheni", null, null },
                    { 35, "GA", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "UTA Găgăuzia", null, null }
                });

            migrationBuilder.InsertData(
                table: "FAQs",
                columns: new[] { "FaqId", "Answer", "CreatedAtUtc", "CreatedBy", "DisplayOrder", "Question", "UpdatedAtUtc", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "You can request a quote by filling out our online form. Simply select your region, provide job details, and enter your contact information. Our team will review your request and contact you within 24 hours.", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, "How do I request a service quote?", null, null },
                    { 2, "We currently service multiple regions across the country. You can select your region when requesting a quote, and we'll match you with qualified service providers in your area.", new DateTime(2024, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), null, 2, "What areas do you service?", null, null },
                    { 3, "We aim to respond to all quote requests within 24 hours. During peak times, it may take up to 48 hours. For urgent requests, please contact us directly via phone.", new DateTime(2024, 1, 3, 0, 0, 0, 0, DateTimeKind.Utc), null, 3, "How long does it take to get a response?", null, null },
                    { 4, "Yes, all service providers in our network are verified, licensed, and fully insured. We conduct thorough background checks and verify credentials before adding providers to our platform.", new DateTime(2024, 1, 4, 0, 0, 0, 0, DateTimeKind.Utc), null, 4, "Are your service providers licensed and insured?", null, null },
                    { 5, "We accept various payment methods including credit cards, debit cards, and bank transfers. Payment terms are discussed with your service provider before work begins.", new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Utc), null, 5, "What payment methods do you accept?", null, null },
                    { 6, "Yes, you can cancel or reschedule your appointment by contacting your service provider directly or through our platform. Please provide at least 24 hours notice when possible.", new DateTime(2024, 1, 6, 0, 0, 0, 0, DateTimeKind.Utc), null, 6, "Can I cancel or reschedule my service appointment?", null, null },
                    { 7, "Yes, we have service providers available for emergency situations. Please indicate the urgency of your request when submitting a quote, and we'll prioritize your request accordingly.", new DateTime(2024, 1, 7, 0, 0, 0, 0, DateTimeKind.Utc), null, 7, "Do you offer emergency services?", null, null },
                    { 8, "Your satisfaction is our priority. If you're not happy with the service provided, please contact us immediately. We'll work with you and the service provider to resolve any issues.", new DateTime(2024, 1, 8, 0, 0, 0, 0, DateTimeKind.Utc), null, 8, "What if I'm not satisfied with the service?", null, null }
                });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "PermissionId", "Code", "CreatedAtUtc", "CreatedBy", "Description", "Name", "UpdatedAtUtc", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "ManageReviews", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Create, edit, and delete reviews", "Manage Reviews", null, null },
                    { 2, "ManageJobRequests", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Create and manage job requests", "Manage Job Requests", null, null },
                    { 3, "ManageQuotes", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Create and manage quotes", "Manage Quotes", null, null },
                    { 4, "ManageUsers", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Create, edit, and manage users", "Manage Users", null, null },
                    { 5, "ManageRoles", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "View and manage roles and permissions", "Manage Roles", null, null },
                    { 7, "ManageSystemSettings", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Configure system settings", "Manage System Settings", null, null },
                    { 8, "ViewLogs", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "View system logs", "View Logs", null, null },
                    { 9, "ManageLogs", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Manage and delete system logs", "Manage Logs", null, null },
                    { 10, "ManageCategories", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Create, edit, and delete categories", "Manage Categories", null, null },
                    { 11, "ManageCompanies", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Create, edit, and manage companies", "Manage Companies", null, null },
                    { 12, "ManageFAQs", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Create, edit, and delete FAQs", "Manage FAQs", null, null },
                    { 13, "ManageLocations", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Manage districts and localities", "Manage Locations", null, null },
                    { 14, "ManageProfessionals", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Manage professional profiles and verifications", "Manage Professionals", null, null }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "RoleId", "CreatedAtUtc", "CreatedBy", "Description", "IsActive", "Name", "UpdatedAtUtc", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Unauthenticated visitor with view-only access", true, "Guest", null, null },
                    { 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Registered client who can request quotes and leave reviews", true, "User", null, null },
                    { 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Individual professional with verified profile", true, "Professional", null, null },
                    { 4, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Company account with team management capabilities", true, "Company", null, null },
                    { 5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Moderator who verifies documents and reviews", true, "Manager", null, null },
                    { 6, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Full system administrator access", true, "Admin", null, null }
                });

            migrationBuilder.InsertData(
                table: "SubscriptionPlans",
                columns: new[] { "SubscriptionPlanId", "CanCreateUrgent", "CanExportData", "CommissionPercentage", "CreatedAtUtc", "CreatedBy", "DescriptionRo", "DescriptionRu", "FeaturesJson", "HasAdvancedStats", "HasDirectChat", "HasInsurance", "HasPriorityNotifications", "HasPrioritySupport", "HasSearchPriority", "HasVerifiedBadge", "IsActive", "IsDefault", "JobRequestsLimit", "NameRo", "NameRu", "PlanType", "Price", "QuotesLimit", "SortOrder", "UpdatedAtUtc", "UpdatedBy", "YearlyPrice" },
                values: new object[] { 1, false, false, 2.0m, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Plan gratuit pentru clienți - 2 cereri de servicii pe lună", "Бесплатный план для клиентов - 2 запроса услуг в месяц", null, false, false, false, false, false, false, false, true, true, 2, "Client Basic", "Клиент Базовый", "ClientBasic", 0m, null, 1, null, null, 0m });

            migrationBuilder.InsertData(
                table: "SubscriptionPlans",
                columns: new[] { "SubscriptionPlanId", "CanCreateUrgent", "CanExportData", "CreatedAtUtc", "CreatedBy", "DescriptionRo", "DescriptionRu", "FeaturesJson", "HasAdvancedStats", "HasDirectChat", "HasInsurance", "HasPriorityNotifications", "HasPrioritySupport", "HasSearchPriority", "HasVerifiedBadge", "IsActive", "JobRequestsLimit", "NameRo", "NameRu", "PlanType", "Price", "QuotesLimit", "SortOrder", "UpdatedAtUtc", "UpdatedBy", "YearlyPrice" },
                values: new object[] { 2, true, false, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Plan premium pentru clienți - cereri nelimitate, fără comision, notificări prioritare", "Премиум план для клиентов - неограниченные запросы, без комиссии, приоритетные уведомления", null, false, true, true, true, false, true, true, true, null, "Client Premium", "Клиент Премиум", "ClientPremium", 49m, null, 2, null, null, 490m });

            migrationBuilder.InsertData(
                table: "SubscriptionPlans",
                columns: new[] { "SubscriptionPlanId", "CanCreateUrgent", "CanExportData", "CommissionPercentage", "CreatedAtUtc", "CreatedBy", "DescriptionRo", "DescriptionRu", "FeaturesJson", "HasAdvancedStats", "HasDirectChat", "HasInsurance", "HasPriorityNotifications", "HasPrioritySupport", "HasSearchPriority", "HasVerifiedBadge", "IsActive", "IsDefault", "JobRequestsLimit", "NameRo", "NameRu", "PlanType", "Price", "QuotesLimit", "SortOrder", "UpdatedAtUtc", "UpdatedBy", "YearlyPrice" },
                values: new object[] { 3, false, false, 8.0m, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Plan gratuit pentru profesioniști - 3 oferte pe lună", "Бесплатный план для профессионалов - 3 предложения в месяц", null, false, false, false, false, false, false, false, true, true, null, "Profesionist Basic", "Профессионал Базовый", "ProfessionalBasic", 0m, 3, 3, null, null, 0m });

            migrationBuilder.InsertData(
                table: "SubscriptionPlans",
                columns: new[] { "SubscriptionPlanId", "CanCreateUrgent", "CanExportData", "CommissionPercentage", "CreatedAtUtc", "CreatedBy", "DescriptionRo", "DescriptionRu", "FeaturesJson", "HasAdvancedStats", "HasDirectChat", "HasInsurance", "HasPriorityNotifications", "HasPrioritySupport", "HasSearchPriority", "HasVerifiedBadge", "IsActive", "JobRequestsLimit", "NameRo", "NameRu", "PlanType", "Price", "QuotesLimit", "SortOrder", "UpdatedAtUtc", "UpdatedBy", "YearlyPrice" },
                values: new object[,]
                {
                    { 4, false, true, 5.0m, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Plan professional - oferte nelimitate, profil verificat, promovare în căutări, statistici avansate", "Профессиональный план - неограниченные предложения, верифицированный профиль, продвижение в поиске, расширенная статистика", null, true, true, false, true, false, true, true, true, null, "Profesionist Professional", "Профессионал Профессиональный", "ProfessionalProfessional", 99m, null, 4, null, null, 990m },
                    { 5, true, true, 3.0m, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Plan business - toate funcționalitățile Professional + anunțuri promovate, profil premium extins, suport prioritar", "Бизнес план - все функции Professional + промо объявления, расширенный премиум профиль, приоритетная поддержка", null, true, true, true, true, true, true, true, true, null, "Profesionist Business", "Профессионал Бизнес", "ProfessionalBusiness", 199m, null, 5, null, null, 1990m }
                });

            migrationBuilder.InsertData(
                table: "Localities",
                columns: new[] { "LocalityId", "CreatedAtUtc", "CreatedBy", "DistrictId", "Name", "Type", "UpdatedAtUtc", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, "Chișinău", 1, null, null },
                    { 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, "Codru", 1, null, null },
                    { 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, "Durlești", 1, null, null },
                    { 4, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, "Cricova", 1, null, null },
                    { 5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, "Vadul lui Vodă", 1, null, null },
                    { 6, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, "Singera", 1, null, null }
                });

            migrationBuilder.InsertData(
                table: "Localities",
                columns: new[] { "LocalityId", "CreatedAtUtc", "CreatedBy", "DistrictId", "Name", "UpdatedAtUtc", "UpdatedBy" },
                values: new object[,]
                {
                    { 7, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, "Stăuceni", null, null },
                    { 8, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, "Băcioi", null, null },
                    { 9, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, "Budești", null, null },
                    { 10, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, "Colonița", null, null }
                });

            migrationBuilder.InsertData(
                table: "Localities",
                columns: new[] { "LocalityId", "CreatedAtUtc", "CreatedBy", "DistrictId", "Name", "Type", "UpdatedAtUtc", "UpdatedBy" },
                values: new object[,]
                {
                    { 11, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 2, "Bălți", 1, null, null },
                    { 12, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 3, "Anenii Noi", 1, null, null }
                });

            migrationBuilder.InsertData(
                table: "Localities",
                columns: new[] { "LocalityId", "CreatedAtUtc", "CreatedBy", "DistrictId", "Name", "UpdatedAtUtc", "UpdatedBy" },
                values: new object[,]
                {
                    { 13, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 3, "Varnița", null, null },
                    { 14, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 3, "Bulboaca", null, null }
                });

            migrationBuilder.InsertData(
                table: "Localities",
                columns: new[] { "LocalityId", "CreatedAtUtc", "CreatedBy", "DistrictId", "Name", "Type", "UpdatedAtUtc", "UpdatedBy" },
                values: new object[] { 15, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 6, "Cahul", 1, null, null });

            migrationBuilder.InsertData(
                table: "Localities",
                columns: new[] { "LocalityId", "CreatedAtUtc", "CreatedBy", "DistrictId", "Name", "UpdatedAtUtc", "UpdatedBy" },
                values: new object[] { 16, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 6, "Giurgiulești", null, null });

            migrationBuilder.InsertData(
                table: "Localities",
                columns: new[] { "LocalityId", "CreatedAtUtc", "CreatedBy", "DistrictId", "Name", "Type", "UpdatedAtUtc", "UpdatedBy" },
                values: new object[] { 17, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 24, "Orhei", 1, null, null });

            migrationBuilder.InsertData(
                table: "Localities",
                columns: new[] { "LocalityId", "CreatedAtUtc", "CreatedBy", "DistrictId", "Name", "UpdatedAtUtc", "UpdatedBy" },
                values: new object[] { 18, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 24, "Peresecina", null, null });

            migrationBuilder.InsertData(
                table: "Localities",
                columns: new[] { "LocalityId", "CreatedAtUtc", "CreatedBy", "DistrictId", "Name", "Type", "UpdatedAtUtc", "UpdatedBy" },
                values: new object[,]
                {
                    { 19, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 34, "Ungheni", 1, null, null },
                    { 20, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 34, "Cornești", 1, null, null },
                    { 21, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 20, "Ialoveni", 1, null, null }
                });

            migrationBuilder.InsertData(
                table: "Localities",
                columns: new[] { "LocalityId", "CreatedAtUtc", "CreatedBy", "DistrictId", "Name", "UpdatedAtUtc", "UpdatedBy" },
                values: new object[] { 22, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 20, "Costești", null, null });

            migrationBuilder.InsertData(
                table: "Localities",
                columns: new[] { "LocalityId", "CreatedAtUtc", "CreatedBy", "DistrictId", "Name", "Type", "UpdatedAtUtc", "UpdatedBy" },
                values: new object[] { 23, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 29, "Strășeni", 1, null, null });

            migrationBuilder.InsertData(
                table: "Localities",
                columns: new[] { "LocalityId", "CreatedAtUtc", "CreatedBy", "DistrictId", "Name", "UpdatedAtUtc", "UpdatedBy" },
                values: new object[] { 24, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 29, "Bucovăț", null, null });

            migrationBuilder.InsertData(
                table: "Localities",
                columns: new[] { "LocalityId", "CreatedAtUtc", "CreatedBy", "DistrictId", "Name", "Type", "UpdatedAtUtc", "UpdatedBy" },
                values: new object[,]
                {
                    { 25, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 19, "Hîncești", 1, null, null },
                    { 26, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 28, "Soroca", 1, null, null },
                    { 27, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 15, "Edineț", 1, null, null },
                    { 28, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 35, "Comrat", 1, null, null },
                    { 29, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 35, "Ceadîr-Lunga", 1, null, null },
                    { 30, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 35, "Vulcănești", 1, null, null }
                });

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: new[] { "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { 1, 2 },
                    { 2, 2 },
                    { 3, 3 },
                    { 3, 4 },
                    { 1, 5 },
                    { 8, 5 },
                    { 10, 5 },
                    { 12, 5 },
                    { 14, 5 },
                    { 1, 6 },
                    { 2, 6 },
                    { 3, 6 },
                    { 4, 6 },
                    { 5, 6 },
                    { 7, 6 },
                    { 8, 6 },
                    { 9, 6 },
                    { 10, 6 },
                    { 11, 6 },
                    { 12, 6 },
                    { 13, 6 },
                    { 14, 6 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_CreatedBy",
                table: "Categories",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_UpdatedBy",
                table: "Categories",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_CreatedBy",
                table: "Companies",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_UpdatedBy",
                table: "Companies",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Districts_Code",
                table: "Districts",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Districts_CreatedBy",
                table: "Districts",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Districts_Name",
                table: "Districts",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Districts_UpdatedBy",
                table: "Districts",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FAQs_CreatedBy",
                table: "FAQs",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FAQs_UpdatedBy",
                table: "FAQs",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_ProfessionalProfileId",
                table: "Favorites",
                column: "ProfessionalProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_UserId_ProfessionalProfileId",
                table: "Favorites",
                columns: new[] { "UserId", "ProfessionalProfileId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobRequestAttachments_JobRequestId",
                table: "JobRequestAttachments",
                column: "JobRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_JobRequests_CategoryId",
                table: "JobRequests",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_JobRequests_DistrictId",
                table: "JobRequests",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_JobRequests_LocalityId",
                table: "JobRequests",
                column: "LocalityId");

            migrationBuilder.CreateIndex(
                name: "IX_JobRequests_UserId",
                table: "JobRequests",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Localities_CreatedBy",
                table: "Localities",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Localities_DistrictId_Name",
                table: "Localities",
                columns: new[] { "DistrictId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Localities_UpdatedBy",
                table: "Localities",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Logs_CorrelationId",
                table: "Logs",
                column: "CorrelationId");

            migrationBuilder.CreateIndex(
                name: "IX_Logs_CreatedAtUtc",
                table: "Logs",
                column: "CreatedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_Logs_Level",
                table: "Logs",
                column: "Level");

            migrationBuilder.CreateIndex(
                name: "IX_Logs_UserId",
                table: "Logs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_CreatedAtUtc",
                table: "Payments",
                column: "CreatedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_CreatedBy",
                table: "Payments",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_Status",
                table: "Payments",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_SubscriptionId",
                table: "Payments",
                column: "SubscriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_TransactionId",
                table: "Payments",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_UpdatedBy",
                table: "Payments",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_UserId",
                table: "Payments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_Code",
                table: "Permissions",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PremiumFeatures_CreatedAtUtc",
                table: "PremiumFeatures",
                column: "CreatedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_PremiumFeatures_CreatedBy",
                table: "PremiumFeatures",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_PremiumFeatures_ExpiresAt",
                table: "PremiumFeatures",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_PremiumFeatures_FeatureType",
                table: "PremiumFeatures",
                column: "FeatureType");

            migrationBuilder.CreateIndex(
                name: "IX_PremiumFeatures_IsActive",
                table: "PremiumFeatures",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_PremiumFeatures_PaymentId",
                table: "PremiumFeatures",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_PremiumFeatures_UpdatedBy",
                table: "PremiumFeatures",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_PremiumFeatures_UserId",
                table: "PremiumFeatures",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfessionalProfiles_UserId",
                table: "ProfessionalProfiles",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProfessionalProfiles_VerifiedBy",
                table: "ProfessionalProfiles",
                column: "VerifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ProfessionalServices_CategoryId",
                table: "ProfessionalServices",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfessionalServices_ProfessionalProfileId_CategoryId",
                table: "ProfessionalServices",
                columns: new[] { "ProfessionalProfileId", "CategoryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuoteAddresses_CreatedBy",
                table: "QuoteAddresses",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_QuoteAddresses_LocalityId",
                table: "QuoteAddresses",
                column: "LocalityId");

            migrationBuilder.CreateIndex(
                name: "IX_QuoteAddresses_QuoteId",
                table: "QuoteAddresses",
                column: "QuoteId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuoteAddresses_UpdatedBy",
                table: "QuoteAddresses",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_QuoteResponses_JobRequestId_ProfessionalProfileId",
                table: "QuoteResponses",
                columns: new[] { "JobRequestId", "ProfessionalProfileId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuoteResponses_ProfessionalProfileId",
                table: "QuoteResponses",
                column: "ProfessionalProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_Quotes_CreatedBy",
                table: "Quotes",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Quotes_UpdatedBy",
                table: "Quotes",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_Token",
                table: "RefreshTokens",
                column: "Token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ReviewAttachments_ReviewId",
                table: "ReviewAttachments",
                column: "ReviewId");

            migrationBuilder.CreateIndex(
                name: "IX_ReviewHelpfulVotes_ReviewId_UserId",
                table: "ReviewHelpfulVotes",
                columns: new[] { "ReviewId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReviewHelpfulVotes_UserId",
                table: "ReviewHelpfulVotes",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_JobRequestId",
                table: "Reviews",
                column: "JobRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ProfessionalProfileId",
                table: "Reviews",
                column: "ProfessionalProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_UserId",
                table: "Reviews",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_PermissionId",
                table: "RolePermissions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_CreatedBy",
                table: "Roles",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Roles_UpdatedBy",
                table: "Roles",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceAreas_DistrictId",
                table: "ServiceAreas",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceAreas_LocalityId",
                table: "ServiceAreas",
                column: "LocalityId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceAreas_ProfessionalProfileId_DistrictId_LocalityId",
                table: "ServiceAreas",
                columns: new[] { "ProfessionalProfileId", "DistrictId", "LocalityId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionPlans_CreatedAtUtc",
                table: "SubscriptionPlans",
                column: "CreatedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionPlans_CreatedBy",
                table: "SubscriptionPlans",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionPlans_PlanType",
                table: "SubscriptionPlans",
                column: "PlanType",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionPlans_UpdatedBy",
                table: "SubscriptionPlans",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Subscriptions_CreatedAtUtc",
                table: "Subscriptions",
                column: "CreatedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_Subscriptions_CreatedBy",
                table: "Subscriptions",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Subscriptions_EndDate",
                table: "Subscriptions",
                column: "EndDate");

            migrationBuilder.CreateIndex(
                name: "IX_Subscriptions_StartDate",
                table: "Subscriptions",
                column: "StartDate");

            migrationBuilder.CreateIndex(
                name: "IX_Subscriptions_Status",
                table: "Subscriptions",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Subscriptions_SubscriptionPlanId",
                table: "Subscriptions",
                column: "SubscriptionPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_Subscriptions_UpdatedBy",
                table: "Subscriptions",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Subscriptions_UserId",
                table: "Subscriptions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UsageLimits_CreatedAtUtc",
                table: "UsageLimits",
                column: "CreatedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_UsageLimits_CreatedBy",
                table: "UsageLimits",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_UsageLimits_ResetDate",
                table: "UsageLimits",
                column: "ResetDate");

            migrationBuilder.CreateIndex(
                name: "IX_UsageLimits_UpdatedBy",
                table: "UsageLimits",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_UsageLimits_UserId_LimitType",
                table: "UsageLimits",
                columns: new[] { "UserId", "LimitType" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserCompanyRoles_CompanyId",
                table: "UserCompanyRoles",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_UserCompanyRoles_RoleId",
                table: "UserCompanyRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_UserCompanyRoles_UserId",
                table: "UserCompanyRoles",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserCompanyRoles_UserId_CompanyId_RoleId",
                table: "UserCompanyRoles",
                columns: new[] { "UserId", "CompanyId", "RoleId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserPermissionRestrictions_CompanyId",
                table: "UserPermissionRestrictions",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_UserPermissionRestrictions_CreatedBy",
                table: "UserPermissionRestrictions",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_UserPermissionRestrictions_ExpiresAtUtc",
                table: "UserPermissionRestrictions",
                column: "ExpiresAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_UserPermissionRestrictions_PermissionId",
                table: "UserPermissionRestrictions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_UserPermissionRestrictions_UserId",
                table: "UserPermissionRestrictions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserPermissionRestrictions_UserId_ExpiresAtUtc",
                table: "UserPermissionRestrictions",
                columns: new[] { "UserId", "ExpiresAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_UserPermissionRestrictions_UserId_PermissionId_CompanyId",
                table: "UserPermissionRestrictions",
                columns: new[] { "UserId", "PermissionId", "CompanyId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_CreatedAtUtc",
                table: "Users",
                column: "CreatedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VerificationDocuments_ProfessionalProfileId",
                table: "VerificationDocuments",
                column: "ProfessionalProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationDocuments_ReviewedBy",
                table: "VerificationDocuments",
                column: "ReviewedBy");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FAQs");

            migrationBuilder.DropTable(
                name: "Favorites");

            migrationBuilder.DropTable(
                name: "JobRequestAttachments");

            migrationBuilder.DropTable(
                name: "Logs");

            migrationBuilder.DropTable(
                name: "PremiumFeatures");

            migrationBuilder.DropTable(
                name: "ProfessionalServices");

            migrationBuilder.DropTable(
                name: "QuoteAddresses");

            migrationBuilder.DropTable(
                name: "QuoteResponses");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "ReviewAttachments");

            migrationBuilder.DropTable(
                name: "ReviewHelpfulVotes");

            migrationBuilder.DropTable(
                name: "RolePermissions");

            migrationBuilder.DropTable(
                name: "ServiceAreas");

            migrationBuilder.DropTable(
                name: "UsageLimits");

            migrationBuilder.DropTable(
                name: "UserCompanyRoles");

            migrationBuilder.DropTable(
                name: "UserPermissionRestrictions");

            migrationBuilder.DropTable(
                name: "VerificationDocuments");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "Quotes");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Companies");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DropTable(
                name: "Subscriptions");

            migrationBuilder.DropTable(
                name: "JobRequests");

            migrationBuilder.DropTable(
                name: "ProfessionalProfiles");

            migrationBuilder.DropTable(
                name: "SubscriptionPlans");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Localities");

            migrationBuilder.DropTable(
                name: "Districts");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
