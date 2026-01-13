namespace MrFix.Repositories_.Data.SeedData;

using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables;

/// <summary>
/// Date inițiale pentru planurile de abonament
/// </summary>
public static class SubscriptionPlanSeedData
{
    public static List<SubscriptionPlan> GetInitialPlans()
    {
        return new List<SubscriptionPlan>
        {
            // Planuri pentru Clienți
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
                CreatedAtUtc = DateTime.UtcNow
            },
            new SubscriptionPlan
            {
                SubscriptionPlanId = 2,
                PlanType = SubscriptionPlanType.ClientPremium,
                NameRo = "Client Premium",
                NameRu = "Клиент Премиум",
                DescriptionRo = "Plan premium pentru clienți - cereri nelimitate, fără comision, notificări prioritare",
                DescriptionRu = "Премиум план для клиентов - неограниченные запросы, без комиссии, приоритетные уведомления",
                Price = 49,
                YearlyPrice = 490, // ~2 luni gratuite
                JobRequestsLimit = null, // nelimitat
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
                CreatedAtUtc = DateTime.UtcNow
            },

            // Planuri pentru Profesioniști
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
                CreatedAtUtc = DateTime.UtcNow
            },
            new SubscriptionPlan
            {
                SubscriptionPlanId = 4,
                PlanType = SubscriptionPlanType.ProfessionalProfessional,
                NameRo = "Profesionist Professional",
                NameRu = "Профессионал Профессиональный",
                DescriptionRo = "Plan professional - oferte nelimitate, profil verificat, promovare în căutări, statistici avansate",
                DescriptionRu = "Профессиональный план - неограниченные предложения, верифицированный профиль, продвижение в поиске, расширенная статистика",
                Price = 99,
                YearlyPrice = 990, // ~2 luni gratuite
                JobRequestsLimit = null,
                QuotesLimit = null, // nelimitat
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
                CreatedAtUtc = DateTime.UtcNow
            },
            new SubscriptionPlan
            {
                SubscriptionPlanId = 5,
                PlanType = SubscriptionPlanType.ProfessionalBusiness,
                NameRo = "Profesionist Business",
                NameRu = "Профессионал Бизнес",
                DescriptionRo = "Plan business - toate funcționalitățile Professional + anunțuri promovate, profil premium extins, suport prioritar",
                DescriptionRu = "Бизнес план - все функции Professional + промо объявления, расширенный премиум профиль, приоритетная поддержка",
                Price = 199,
                YearlyPrice = 1990, // ~2 luni gratuite
                JobRequestsLimit = null,
                QuotesLimit = null, // nelimitat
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
                CreatedAtUtc = DateTime.UtcNow
            }
        };
    }
}
