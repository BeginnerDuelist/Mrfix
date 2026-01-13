-- =====================================================
-- SEED DATA - SUBSCRIPTION PLANS pentru MrFix
-- =====================================================
-- Rulează acest SQL după aplicarea migrării AddMonetizationTables
-- =====================================================

-- Client Basic (Gratuit) - Plan Default pentru Clienți
INSERT INTO "SubscriptionPlans" (
    "PlanType", "NameRo", "NameRu", "DescriptionRo", "DescriptionRu",
    "Price", "YearlyPrice", "JobRequestsLimit", "QuotesLimit", "CommissionPercentage",
    "HasVerifiedBadge", "HasSearchPriority", "HasAdvancedStats", "HasPriorityNotifications",
    "HasDirectChat", "CanCreateUrgent", "HasInsurance", "HasPrioritySupport", 
    "CanExportData", "IsActive", "IsDefault", "SortOrder", "CreatedAtUtc"
) VALUES (
    'ClientBasic', 
    'Client Basic', 
    'Клиент Базовый', 
    'Plan gratuit pentru clienți - 2 cereri de servicii pe lună',
    'Бесплатный план для клиентов - 2 запроса услуг в месяц',
    0.00,           -- Price (gratuit)
    0.00,           -- YearlyPrice (gratuit)
    2,              -- JobRequestsLimit (2 cereri/lună)
    NULL,           -- QuotesLimit (nu se aplică pentru clienți)
    2.0,            -- CommissionPercentage (2% comision)
    false,          -- HasVerifiedBadge
    false,          -- HasSearchPriority
    false,          -- HasAdvancedStats
    false,          -- HasPriorityNotifications
    false,          -- HasDirectChat
    false,          -- CanCreateUrgent
    false,          -- HasInsurance
    false,          -- HasPrioritySupport
    false,          -- CanExportData
    true,           -- IsActive
    true,           -- IsDefault (plan default pentru clienți)
    1,              -- SortOrder
    NOW()
);

-- Client Premium (49 MDL/lună)
INSERT INTO "SubscriptionPlans" (
    "PlanType", "NameRo", "NameRu", "DescriptionRo", "DescriptionRu",
    "Price", "YearlyPrice", "JobRequestsLimit", "QuotesLimit", "CommissionPercentage",
    "HasVerifiedBadge", "HasSearchPriority", "HasAdvancedStats", "HasPriorityNotifications",
    "HasDirectChat", "CanCreateUrgent", "HasInsurance", "HasPrioritySupport", 
    "CanExportData", "IsActive", "IsDefault", "SortOrder", "CreatedAtUtc"
) VALUES (
    'ClientPremium',
    'Client Premium',
    'Клиент Премиум',
    'Plan premium pentru clienți - cereri nelimitate, fără comision, notificări prioritare',
    'Премиум план для клиентов - неограниченные запросы, без комиссии, приоритетные уведомления',
    49.00,          -- Price (49 MDL/lună)
    490.00,         -- YearlyPrice (~2 luni gratuite)
    NULL,           -- JobRequestsLimit (nelimitate)
    NULL,           -- QuotesLimit (nu se aplică pentru clienți)
    0.0,            -- CommissionPercentage (0% comision - benefit premium)
    true,           -- HasVerifiedBadge
    true,           -- HasSearchPriority
    false,          -- HasAdvancedStats
    true,           -- HasPriorityNotifications
    true,           -- HasDirectChat
    true,           -- CanCreateUrgent
    true,           -- HasInsurance
    false,          -- HasPrioritySupport
    false,          -- CanExportData
    true,           -- IsActive
    false,          -- IsDefault
    2,              -- SortOrder
    NOW()
);

-- Professional Basic (Gratuit) - Plan Default pentru Profesioniști
INSERT INTO "SubscriptionPlans" (
    "PlanType", "NameRo", "NameRu", "DescriptionRo", "DescriptionRu",
    "Price", "YearlyPrice", "JobRequestsLimit", "QuotesLimit", "CommissionPercentage",
    "HasVerifiedBadge", "HasSearchPriority", "HasAdvancedStats", "HasPriorityNotifications",
    "HasDirectChat", "CanCreateUrgent", "HasInsurance", "HasPrioritySupport", 
    "CanExportData", "IsActive", "IsDefault", "SortOrder", "CreatedAtUtc"
) VALUES (
    'ProfessionalBasic',
    'Profesionist Basic',
    'Профессионал Базовый',
    'Plan gratuit pentru profesioniști - 3 oferte pe lună',
    'Бесплатный план для профессионалов - 3 предложения в месяц',
    0.00,           -- Price (gratuit)
    0.00,           -- YearlyPrice (gratuit)
    NULL,           -- JobRequestsLimit (nu se aplică pentru profesioniști)
    3,              -- QuotesLimit (3 oferte/lună)
    8.0,            -- CommissionPercentage (8% comision)
    false,          -- HasVerifiedBadge
    false,          -- HasSearchPriority
    false,          -- HasAdvancedStats
    false,          -- HasPriorityNotifications
    false,          -- HasDirectChat
    false,          -- CanCreateUrgent
    false,          -- HasInsurance
    false,          -- HasPrioritySupport
    false,          -- CanExportData
    true,           -- IsActive
    true,           -- IsDefault (plan default pentru profesioniști)
    3,              -- SortOrder
    NOW()
);

-- Professional Professional (99 MDL/lună)
INSERT INTO "SubscriptionPlans" (
    "PlanType", "NameRo", "NameRu", "DescriptionRo", "DescriptionRu",
    "Price", "YearlyPrice", "JobRequestsLimit", "QuotesLimit", "CommissionPercentage",
    "HasVerifiedBadge", "HasSearchPriority", "HasAdvancedStats", "HasPriorityNotifications",
    "HasDirectChat", "CanCreateUrgent", "HasInsurance", "HasPrioritySupport", 
    "CanExportData", "IsActive", "IsDefault", "SortOrder", "CreatedAtUtc"
) VALUES (
    'ProfessionalProfessional',
    'Profesionist Professional',
    'Профессионал Профессиональный',
    'Plan professional - oferte nelimitate, profil verificat, promovare în căutări, statistici avansate',
    'Профессиональный план - неограниченные предложения, верифицированный профиль, продвижение в поиске, расширенная статистика',
    99.00,          -- Price (99 MDL/lună)
    990.00,         -- YearlyPrice (~2 luni gratuite)
    NULL,           -- JobRequestsLimit (nu se aplică pentru profesioniști)
    NULL,           -- QuotesLimit (nelimitate)
    5.0,            -- CommissionPercentage (5% comision)
    true,           -- HasVerifiedBadge
    true,           -- HasSearchPriority
    true,           -- HasAdvancedStats
    true,           -- HasPriorityNotifications
    true,           -- HasDirectChat
    false,          -- CanCreateUrgent
    false,          -- HasInsurance
    false,          -- HasPrioritySupport
    true,           -- CanExportData
    true,           -- IsActive
    false,          -- IsDefault
    4,              -- SortOrder
    NOW()
);

-- Professional Business (199 MDL/lună)
INSERT INTO "SubscriptionPlans" (
    "PlanType", "NameRo", "NameRu", "DescriptionRo", "DescriptionRu",
    "Price", "YearlyPrice", "JobRequestsLimit", "QuotesLimit", "CommissionPercentage",
    "HasVerifiedBadge", "HasSearchPriority", "HasAdvancedStats", "HasPriorityNotifications",
    "HasDirectChat", "CanCreateUrgent", "HasInsurance", "HasPrioritySupport", 
    "CanExportData", "IsActive", "IsDefault", "SortOrder", "CreatedAtUtc"
) VALUES (
    'ProfessionalBusiness',
    'Profesionist Business',
    'Профессионал Бизнес',
    'Plan business - toate funcționalitățile Professional + anunțuri promovate, profil premium extins, suport prioritar',
    'Бизнес план - все функции Professional + промо объявления, расширенный премиум профиль, приоритетная поддержка',
    199.00,         -- Price (199 MDL/lună)
    1990.00,        -- YearlyPrice (~2 luni gratuite)
    NULL,           -- JobRequestsLimit (nu se aplică pentru profesioniști)
    NULL,           -- QuotesLimit (nelimitate)
    3.0,            -- CommissionPercentage (3% comision - cel mai mic)
    true,           -- HasVerifiedBadge
    true,           -- HasSearchPriority
    true,           -- HasAdvancedStats
    true,           -- HasPriorityNotifications
    true,           -- HasDirectChat
    true,           -- CanCreateUrgent
    true,           -- HasInsurance
    true,           -- HasPrioritySupport
    true,           -- CanExportData
    true,           -- IsActive
    false,          -- IsDefault
    5,              -- SortOrder
    NOW()
);

-- Verificare că planurile au fost create
SELECT 
    "SubscriptionPlanId",
    "PlanType",
    "NameRo",
    "Price",
    "JobRequestsLimit",
    "QuotesLimit",
    "IsDefault",
    "IsActive"
FROM "SubscriptionPlans"
ORDER BY "SortOrder";

-- Output așteptat: 5 planuri
-- 1. Client Basic (gratuit, default)
-- 2. Client Premium (49 MDL)
-- 3. Professional Basic (gratuit, default)
-- 4. Professional Professional (99 MDL)
-- 5. Professional Business (199 MDL)
