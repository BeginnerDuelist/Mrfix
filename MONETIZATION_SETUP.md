# Setup Sistem de Monetizare - MrFix

## Pasul 1: Aplicare Migrări Bază de Date

```bash
cd MrFix.Repositories
dotnet ef migrations add AddMonetizationTables --startup-project ../MrFix.API
dotnet ef database update --startup-project ../MrFix.API
```

## Pasul 2: Înregistrare Servicii în Dependency Injection

### A. În MrFix.API - Program.cs sau Startup.cs

Adaugă următoarele înregistrări de servicii:

```csharp
// Repositories
builder.Services.AddScoped<ISubscriptionPlanRepository, SubscriptionPlanRepository>();
builder.Services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
builder.Services.AddScoped<IUsageLimitRepository, UsageLimitRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

// Services
builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();
builder.Services.AddScoped<IUsageLimitService, UsageLimitService>();
```

### B. În MrFix.Admin - Program.cs

```csharp
// Repositories
builder.Services.AddScoped<ISubscriptionPlanRepository, SubscriptionPlanRepository>();
builder.Services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
builder.Services.AddScoped<IUsageLimitRepository, UsageLimitRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

// Services
builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();
builder.Services.AddScoped<IUsageLimitService, UsageLimitService>();
```

## Pasul 3: Seed Data pentru Planuri

După aplicarea migrării, trebuie să inserezi planurile de bază. Rulează următorul SQL sau creează un controller Admin pentru seed:

```sql
-- Acest SQL va fi generat automat de migrare dacă folosești SeedData
-- sau poți folosi endpoint-ul POST /api/admin/subscriptions/plans pentru fiecare plan
```

Alternativ, poți crea planurile prin interfața Admin la `https://your-admin-url/SubscriptionPlans/Create`

## Pasul 4: Inițializare Limite pentru Utilizatori Existenți

Creează un script sau endpoint pentru a inițializa limitele pentru utilizatorii existenți:

```csharp
// Exemple de apel
await _usageLimitService.InitializeDefaultLimitsForNewUserAsync(userId, isProfessional: false, null, cancellationToken);
```

## Pasul 5: Update Navigation în Admin Panel

Adaugă link către gestionare planuri în layout-ul Admin:

```html
<li class="nav-item">
    <a class="nav-link" asp-controller="SubscriptionPlans" asp-action="Index">
        <i class="fas fa-crown"></i> Subscription Plans
    </a>
</li>
```

## Pasul 6: Testare

### A. Testare Creare Planuri (Admin)
1. Navighează la `/SubscriptionPlans/Index`
2. Creează sau editează planuri
3. Verifică că planurile apar corect

### B. Testare API Endpoints

```bash
# Get all plans
curl -X GET https://your-api-url/api/subscription/plans

# Get my subscription status (requires auth)
curl -X GET https://your-api-url/api/subscription/my-status \
  -H "Authorization: Bearer YOUR_TOKEN"

# Create subscription (requires auth)
curl -X POST https://your-api-url/api/subscription \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"subscriptionPlanId": 2, "isYearly": false}'
```

### C. Testare Limite

1. Încearcă să creezi mai multe job requests decât permite planul Basic
2. Verifică că primești eroarea: "Ați atins limita de X cereri pe lună"
3. Upgrade la plan Premium
4. Verifică că acum poți crea cereri nelimitate

## Pasul 7: Background Jobs (Opțional)

Pentru procesarea automată a abonamentelor expirate, configurează un background job:

```csharp
// Folosind Hangfire sau similar
RecurringJob.AddOrUpdate(
    "process-expired-subscriptions",
    () => subscriptionService.ProcessExpiredSubscriptionsAsync(CancellationToken.None),
    Cron.Daily);

RecurringJob.AddOrUpdate(
    "reset-expired-limits",
    () => usageLimitService.ResetExpiredLimitsAsync(CancellationToken.None),
    Cron.Hourly);
```

## Flux de Lucru pentru Utilizatori

### Pentru Clienți:
1. Utilizator nou primește automat planul **ClientBasic** (gratuit)
2. Limită: 2 job requests/lună
3. Poate upgrade la **ClientPremium** (49 MDL/lună) pentru cereri nelimitate

### Pentru Profesioniști:
1. Utilizator profesionist primește automat planul **ProfessionalBasic** (gratuit)
2. Limită: 3 quotes/lună
3. Poate upgrade la:
   - **ProfessionalProfessional** (99 MDL/lună) - oferte nelimitate
   - **ProfessionalBusiness** (199 MDL/lună) - toate funcționalitățile premium

## Verificări Important

- [ ] Migrările aplicate cu succes
- [ ] Serviciile înregistrate în DI
- [ ] Planurile seed create
- [ ] Limitele inițializate pentru utilizatori noi
- [ ] API endpoints funcționează
- [ ] Admin panel funcționează
- [ ] Limitele se aplică corect la creare job requests/quotes
- [ ] Mesajele de eroare sunt clare pentru utilizatori

## Troubleshooting

### Eroare: "Tabela SubscriptionPlans nu există"
- Verifică că migrările au fost aplicate: `dotnet ef database update`

### Eroare: "Service not registered"
- Verifică că ai adăugat toate serviciile în DI (vezi Pasul 2)

### Limitele nu se aplică
- Verifică că `IUsageLimitService` este injectat în `JobRequestService` și `QuoteResponseService`
- Verifică că limitele sunt inițializate pentru utilizatorul respectiv

### Planurile nu apar în Admin
- Verifică că controllerul `SubscriptionPlansController` este înregistrat
- Verifică rutele în `Program.cs`: `app.MapControllerRoute(...)`
