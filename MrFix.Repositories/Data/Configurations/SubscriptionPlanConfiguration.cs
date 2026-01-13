namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables;

public class SubscriptionPlanConfiguration : IEntityTypeConfiguration<SubscriptionPlan>
{
    public void Configure(EntityTypeBuilder<SubscriptionPlan> entity)
    {
        entity.HasKey(sp => sp.SubscriptionPlanId);

        entity.Property(sp => sp.SubscriptionPlanId)
            .ValueGeneratedOnAdd();

        entity.Property(sp => sp.PlanType)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        entity.HasIndex(sp => sp.PlanType)
            .IsUnique();

        entity.Property(sp => sp.NameRo)
            .HasMaxLength(100)
            .IsRequired();

        entity.Property(sp => sp.NameRu)
            .HasMaxLength(100)
            .IsRequired();

        entity.Property(sp => sp.DescriptionRo)
            .HasMaxLength(1000)
            .IsRequired(false);

        entity.Property(sp => sp.DescriptionRu)
            .HasMaxLength(1000)
            .IsRequired(false);

        entity.Property(sp => sp.Price)
            .HasColumnType("decimal(10,2)")
            .IsRequired();

        entity.Property(sp => sp.YearlyPrice)
            .HasColumnType("decimal(10,2)")
            .IsRequired(false);

        entity.Property(sp => sp.CommissionPercentage)
            .HasColumnType("decimal(5,2)")
            .HasDefaultValue(0);

        entity.Property(sp => sp.IsActive)
            .HasDefaultValue(true);

        entity.Property(sp => sp.IsDefault)
            .HasDefaultValue(false);

        entity.Property(sp => sp.SortOrder)
            .HasDefaultValue(0);

        entity.Property(sp => sp.FeaturesJson)
            .HasColumnType("text")
            .IsRequired(false);

        entity.Property(sp => sp.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        entity.HasIndex(sp => sp.CreatedAtUtc);

        // Relationships
        entity.HasOne(sp => sp.CreatedByUser)
            .WithMany()
            .HasForeignKey(sp => sp.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(sp => sp.UpdatedByUser)
            .WithMany()
            .HasForeignKey(sp => sp.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        // Seed Data - Planuri de bază
        entity.HasData(
            // 1. Client Basic (Gratuit)
            new SubscriptionPlan
            {
                SubscriptionPlanId = 1,
                PlanType = SubscriptionPlanType.ClientBasic,
                NameRo = "Client Basic",
                NameRu = "Клиент Базовый",
                DescriptionRo = "Plan gratuit pentru clienți - 2 cereri de servicii pe lună",
                DescriptionRu = "Бесплатный план для клиентов - 2 запроса услуг в месяц",
                Price = 0,
                YearlyPrice = 0,
                JobRequestsLimit = 2,
                QuotesLimit = null,
                CommissionPercentage = 2.0m,
                HasVerifiedBadge = false,
                HasSearchPriority = false,
                HasAdvancedStats = false,
                HasPriorityNotifications = false,
                HasDirectChat = false,
                CanCreateUrgent = false,
                HasInsurance = false,
                HasPrioritySupport = false,
                CanExportData = false,
                IsActive = true,
                IsDefault = true,
                SortOrder = 1,
                CreatedAtUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            // 2. Client Premium (49 MDL/lună)
            new SubscriptionPlan
            {
                SubscriptionPlanId = 2,
                PlanType = SubscriptionPlanType.ClientPremium,
                NameRo = "Client Premium",
                NameRu = "Клиент Премиум",
                DescriptionRo = "Plan premium pentru clienți - cereri nelimitate, fără comision, notificări prioritare",
                DescriptionRu = "Премиум план для клиентов - неограниченные запросы, без комиссии, приоритетные уведомления",
                Price = 49,
                YearlyPrice = 490,
                JobRequestsLimit = null,
                QuotesLimit = null,
                CommissionPercentage = 0,
                HasVerifiedBadge = true,
                HasSearchPriority = true,
                HasAdvancedStats = false,
                HasPriorityNotifications = true,
                HasDirectChat = true,
                CanCreateUrgent = true,
                HasInsurance = true,
                HasPrioritySupport = false,
                CanExportData = false,
                IsActive = true,
                IsDefault = false,
                SortOrder = 2,
                CreatedAtUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            // 3. Professional Basic (Gratuit)
            new SubscriptionPlan
            {
                SubscriptionPlanId = 3,
                PlanType = SubscriptionPlanType.ProfessionalBasic,
                NameRo = "Profesionist Basic",
                NameRu = "Профессионал Базовый",
                DescriptionRo = "Plan gratuit pentru profesioniști - 3 oferte pe lună",
                DescriptionRu = "Бесплатный план для профессионалов - 3 предложения в месяц",
                Price = 0,
                YearlyPrice = 0,
                JobRequestsLimit = null,
                QuotesLimit = 3,
                CommissionPercentage = 8.0m,
                HasVerifiedBadge = false,
                HasSearchPriority = false,
                HasAdvancedStats = false,
                HasPriorityNotifications = false,
                HasDirectChat = false,
                CanCreateUrgent = false,
                HasInsurance = false,
                HasPrioritySupport = false,
                CanExportData = false,
                IsActive = true,
                IsDefault = true,
                SortOrder = 3,
                CreatedAtUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            // 4. Professional Professional (99 MDL/lună)
            new SubscriptionPlan
            {
                SubscriptionPlanId = 4,
                PlanType = SubscriptionPlanType.ProfessionalProfessional,
                NameRo = "Profesionist Professional",
                NameRu = "Профессионал Профессиональный",
                DescriptionRo = "Plan professional - oferte nelimitate, profil verificat, promovare în căutări, statistici avansate",
                DescriptionRu = "Профессиональный план - неограниченные предложения, верифицированный профиль, продвижение в поиске, расширенная статистика",
                Price = 99,
                YearlyPrice = 990,
                JobRequestsLimit = null,
                QuotesLimit = null,
                CommissionPercentage = 5.0m,
                HasVerifiedBadge = true,
                HasSearchPriority = true,
                HasAdvancedStats = true,
                HasPriorityNotifications = true,
                HasDirectChat = true,
                CanCreateUrgent = false,
                HasInsurance = false,
                HasPrioritySupport = false,
                CanExportData = true,
                IsActive = true,
                IsDefault = false,
                SortOrder = 4,
                CreatedAtUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            // 5. Professional Business (199 MDL/lună)
            new SubscriptionPlan
            {
                SubscriptionPlanId = 5,
                PlanType = SubscriptionPlanType.ProfessionalBusiness,
                NameRo = "Profesionist Business",
                NameRu = "Профессионал Бизнес",
                DescriptionRo = "Plan business - toate funcționalitățile Professional + anunțuri promovate, profil premium extins, suport prioritar",
                DescriptionRu = "Бизнес план - все функции Professional + промо объявления, расширенный премиум профиль, приоритетная поддержка",
                Price = 199,
                YearlyPrice = 1990,
                JobRequestsLimit = null,
                QuotesLimit = null,
                CommissionPercentage = 3.0m,
                HasVerifiedBadge = true,
                HasSearchPriority = true,
                HasAdvancedStats = true,
                HasPriorityNotifications = true,
                HasDirectChat = true,
                CanCreateUrgent = true,
                HasInsurance = true,
                HasPrioritySupport = true,
                CanExportData = true,
                IsActive = true,
                IsDefault = false,
                SortOrder = 5,
                CreatedAtUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
