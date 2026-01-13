namespace MrFix.API.Controllers.Admin;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MrFix.API.Controllers;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables;
using MrFix.Repositories_.Repositories.RoleRepository;
using MrFix.Repositories_.Repositories.UnitOfWork;
using MrFix.Repositories_.Data;

[ApiController]
[Route("api/admin/[controller]")]
[AllowAnonymous]
public class SeedDataController(
    ApplicationDbContext dbContext,
    IRoleRepository roleRepository,
    IUnitOfWork unitOfWork) : BaseController
{
    private readonly ApplicationDbContext _dbContext = dbContext;
    private readonly IRoleRepository _roleRepository = roleRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    [HttpPost("test-data")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> SeedTestData(CancellationToken cancellationToken)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            string testPasswordHash = BCrypt.Net.BCrypt.HashPassword("Test123!");

            Role? userRole = await _roleRepository.GetByNameAsync(RoleNames.User, cancellationToken);
            Role? professionalRole = await _roleRepository.GetByNameAsync(RoleNames.Professional, cancellationToken);

            if (userRole == null || professionalRole == null)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return BadRequest(new { error = "Roles not found. Please ensure migrations have run." });
            }
            User user1 = new User
            {
                Email = "user1@test.com",
                FullName = "Ion Popescu",
                PhoneNumber = "+37360123456",
                PasswordHash = testPasswordHash,
                EmailVerified = true,
                PhoneVerified = true,
                PreferredLanguage = Language.Ro,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-365)
            };

            User professional1 = new User
            {
                Email = "professional1@test.com",
                FullName = "Maria Ionescu",
                PhoneNumber = "+37360234567",
                PasswordHash = testPasswordHash,
                EmailVerified = true,
                PhoneVerified = true,
                PreferredLanguage = Language.Ro,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-730)
            };

            User professional2 = new User
            {
                Email = "professional2@test.com",
                FullName = "Petru Andrei",
                PhoneNumber = "+37360345678",
                PasswordHash = testPasswordHash,
                EmailVerified = true,
                PhoneVerified = true,
                PreferredLanguage = Language.Ru,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-730)
            };

            User user2 = new User
            {
                Email = "user2@test.com",
                FullName = "Ana Dumitru",
                PhoneNumber = "+37360456789",
                PasswordHash = testPasswordHash,
                EmailVerified = true,
                PhoneVerified = false,
                PreferredLanguage = Language.Ro,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-180)
            };

            List<User> existingUsers = _dbContext.Users
                .Where(u => u.Email == user1.Email || u.Email == professional1.Email || 
                           u.Email == professional2.Email || u.Email == user2.Email)
                .ToList();

            if (existingUsers.Any())
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Ok(new { message = "Test data already exists. Users: " + string.Join(", ", existingUsers.Select(u => u.Email)) });
            }

            _dbContext.Users.AddRange(user1, professional1, professional2, user2);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _dbContext.UserCompanyRoles.AddRange(
                new UserCompanyRole { UserId = user1.UserId, RoleId = userRole.RoleId, CompanyId = null, CreatedAtUtc = DateTime.UtcNow },
                new UserCompanyRole { UserId = professional1.UserId, RoleId = professionalRole.RoleId, CompanyId = null, CreatedAtUtc = DateTime.UtcNow },
                new UserCompanyRole { UserId = professional2.UserId, RoleId = professionalRole.RoleId, CompanyId = null, CreatedAtUtc = DateTime.UtcNow },
                new UserCompanyRole { UserId = user2.UserId, RoleId = userRole.RoleId, CompanyId = null, CreatedAtUtc = DateTime.UtcNow }
            );
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            Category? firstCategory = await _dbContext.Categories.FirstOrDefaultAsync(cancellationToken);
            District? firstDistrict = await _dbContext.Districts.FirstOrDefaultAsync(cancellationToken);

            if (firstCategory == null || firstDistrict == null)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return BadRequest(new { error = "Categories or Districts not found. Please ensure migrations have run." });
            }
            ProfessionalProfile profile1 = new ProfessionalProfile
            {
                UserId = professional1.UserId,
                Bio = "Profesionist cu experiență de peste 10 ani în domeniul instalațiilor sanitare. Ofer servicii complete de calitate.",
                ExperienceYears = 10,
                HourlyRate = 150.00m,
                ResponseTime = "În 24 de ore",
                IsVerified = true,
                VerifiedAt = DateTime.UtcNow.AddDays(-30),
                TotalJobsCompleted = 50,
                AverageRating = 4.8m,
                TotalReviews = 25,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-365)
            };

            ProfessionalProfile profile2 = new ProfessionalProfile
            {
                UserId = professional2.UserId,
                Bio = "Electrician certificat cu peste 15 ani experiență. Specializat în instalații electrice rezidențiale și comerciale.",
                ExperienceYears = 15,
                HourlyRate = 200.00m,
                ResponseTime = "În 12 ore",
                IsVerified = true,
                VerifiedAt = DateTime.UtcNow.AddDays(-60),
                TotalJobsCompleted = 100,
                AverageRating = 4.9m,
                TotalReviews = 45,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-730)
            };

            _dbContext.ProfessionalProfiles.AddRange(profile1, profile2);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _dbContext.ProfessionalServices.AddRange(
                new ProfessionalService { ProfessionalProfileId = profile1.ProfessionalProfileId, CategoryId = firstCategory.CategoryId, CreatedAtUtc = DateTime.UtcNow },
                new ProfessionalService { ProfessionalProfileId = profile2.ProfessionalProfileId, CategoryId = firstCategory.CategoryId, CreatedAtUtc = DateTime.UtcNow }
            );

            _dbContext.ServiceAreas.AddRange(
                new ServiceArea { ProfessionalProfileId = profile1.ProfessionalProfileId, DistrictId = firstDistrict.DistrictId, CreatedAtUtc = DateTime.UtcNow },
                new ServiceArea { ProfessionalProfileId = profile2.ProfessionalProfileId, DistrictId = firstDistrict.DistrictId, CreatedAtUtc = DateTime.UtcNow }
            );
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            JobRequest jobRequest1 = new JobRequest
            {
                UserId = user1.UserId,
                CategoryId = firstCategory.CategoryId,
                Title = "Reparație țeavă spartă în baie",
                Description = "Am o țeavă care curge în baie și am nevoie de reparare urgentă. Teava este spartă la bază și curge apă constant.",
                DistrictId = firstDistrict.DistrictId,
                Address = "Strada Mihai Eminescu 25, Chișinău",
                Budget = BudgetRange.From1000To5000,
                Urgency = JobUrgency.Urgent,
                PreferredDate = DateTime.UtcNow.AddDays(3),
                Status = JobRequestStatus.Open,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-2)
            };

            JobRequest jobRequest2 = new JobRequest
            {
                UserId = user2.UserId,
                CategoryId = firstCategory.CategoryId,
                Title = "Instalare prize electrice noi",
                Description = "Doresc să instalez prize electrice noi în living și dormitor. Am nevoie de un electrician calificat.",
                DistrictId = firstDistrict.DistrictId,
                Address = "Bulevardul Ștefan cel Mare 120, Chișinău",
                Budget = BudgetRange.Under1000,
                Urgency = JobUrgency.ThisWeek,
                PreferredDate = DateTime.UtcNow.AddDays(7),
                Status = JobRequestStatus.Open,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-5)
            };

            _dbContext.JobRequests.AddRange(jobRequest1, jobRequest2);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            QuoteResponse quote1 = new QuoteResponse
            {
                JobRequestId = jobRequest1.JobRequestId,
                ProfessionalProfileId = profile1.ProfessionalProfileId,
                Price = 1200.00m,
                Currency = "MDL",
                Description = "Voi repara țeava spartă și voi verifica întreaga instalație pentru a preveni probleme similare în viitor.",
                EstimatedDuration = "2-3 ore",
                IncludedMaterials = false,
                Status = QuoteStatus.Pending,
                ValidUntil = DateTime.UtcNow.AddDays(7),
                CreatedAtUtc = DateTime.UtcNow.AddDays(-1)
            };

            _dbContext.QuoteResponses.Add(quote1);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            Review review1 = new Review
            {
                ProfessionalProfileId = profile1.ProfessionalProfileId,
                UserId = user1.UserId,
                Rating = 5,
                Title = "Serviciu excelent!",
                Comment = "Foarte mulțumit de lucrarea efectuată. Profesionist, punctual și calitate excelentă. Recomand cu încredere!",
                Status = ReviewStatus.Approved,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-30)
            };

            Review review2 = new Review
            {
                ProfessionalProfileId = profile2.ProfessionalProfileId,
                UserId = user2.UserId,
                Rating = 4,
                Title = "Bun profesional",
                Comment = "Lucrare de calitate, dar s-a întârziat puțin cu începutul. În rest, totul a fost bine.",
                Status = ReviewStatus.Approved,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-15)
            };

            _dbContext.Reviews.AddRange(review1, review2);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            Favorite favorite1 = new Favorite
            {
                UserId = user1.UserId,
                ProfessionalProfileId = profile1.ProfessionalProfileId,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-10)
            };

            _dbContext.Favorites.Add(favorite1);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return Ok(new 
            { 
                message = "Test data seeded successfully",
                users = new[] { user1.Email, professional1.Email, professional2.Email, user2.Email },
                password = "Test123!"
            });
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return StatusCode(500, new { error = ex.Message, stackTrace = ex.StackTrace });
        }
    }

    [HttpPost("migrate-user-roles")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> MigrateUserRolesToUserCompanyRoles(CancellationToken cancellationToken)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            string migrateSql = @"
                INSERT INTO ""UserCompanyRoles"" (""UserId"", ""RoleId"", ""CompanyId"", ""CreatedAtUtc"", ""UpdatedAtUtc"")
                SELECT ur.""UserId"", ur.""RoleId"", NULL, ur.""CreatedAtUtc"", ur.""CreatedAtUtc""
                FROM ""UserRoles"" ur
                WHERE NOT EXISTS (
                    SELECT 1 FROM ""UserCompanyRoles"" ucr
                    WHERE ucr.""UserId"" = ur.""UserId""
                    AND ucr.""RoleId"" = ur.""RoleId""
                    AND ucr.""CompanyId"" IS NULL
                )";

            int migratedCount = await _dbContext.Database.ExecuteSqlRawAsync(migrateSql, cancellationToken);

            if (migratedCount > 0)
            {
                await _unitOfWork.CommitTransactionAsync(cancellationToken);
                return Ok(new 
                { 
                    message = $"Successfully migrated {migratedCount} user roles from UserRoles to UserCompanyRoles.",
                    migratedCount
                });
            }
            else
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Ok(new { message = "All user roles already exist in UserCompanyRoles. No migration needed." });
            }
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            
            if (ex.Message.Contains("does not exist") || ex.Message.Contains("relation") && ex.Message.Contains("UserRoles"))
            {
                return Ok(new { message = "UserRoles table does not exist. Migration not needed." });
            }
            
            return StatusCode(500, new { error = ex.Message, stackTrace = ex.StackTrace });
        }
    }
}

