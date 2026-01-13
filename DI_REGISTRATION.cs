// ========================================
// CONFIGURARE DEPENDENCY INJECTION
// Adaugă aceste linii în Program.cs sau Startup.cs
// ========================================

// ==== REPOSITORIES ====
// Adaugă în secțiunea de înregistrare a repository-urilor
builder.Services.AddScoped<MrFix.Repositories_.Repositories.SubscriptionPlanRepository.ISubscriptionPlanRepository, 
    MrFix.Repositories_.Repositories.SubscriptionPlanRepository.SubscriptionPlanRepository>();

builder.Services.AddScoped<MrFix.Repositories_.Repositories.SubscriptionRepository.ISubscriptionRepository, 
    MrFix.Repositories_.Repositories.SubscriptionRepository.SubscriptionRepository>();

builder.Services.AddScoped<MrFix.Repositories_.Repositories.UsageLimitRepository.IUsageLimitRepository, 
    MrFix.Repositories_.Repositories.UsageLimitRepository.UsageLimitRepository>();

builder.Services.AddScoped<MrFix.Repositories_.Repositories.PaymentRepository.IPaymentRepository, 
    MrFix.Repositories_.Repositories.PaymentRepository.PaymentRepository>();

// ==== SERVICES ====
// Adaugă în secțiunea de înregistrare a serviciilor
builder.Services.AddScoped<MrFix.Services.Services.SubscriptionService.ISubscriptionService, 
    MrFix.Services.Services.SubscriptionService.SubscriptionService>();

builder.Services.AddScoped<MrFix.Services.Services.UsageLimitService.IUsageLimitService, 
    MrFix.Services.Services.UsageLimitService.UsageLimitService>();

// ==== NOTĂ IMPORTANTĂ ====
// Asigură-te că aceste linii sunt adăugate DUPĂ înregistrarea ApplicationDbContext
// și ÎNAINTE de app.Build()
