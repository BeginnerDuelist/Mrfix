# Migrare Bază de Date - Sistem Monetizare

## Aplicare Migrare

Pentru a aplica modificările pentru sistemul de monetizare, rulați următoarea comandă în directorul `MrFix.Repositories`:

```bash
dotnet ef migrations add AddMonetizationTables --startup-project ../MrFix.API
dotnet ef database update --startup-project ../MrFix.API
```

## Tabele Noi

### 1. SubscriptionPlans
Definește planurile de abonament disponibile (configurabile de admin):
- ClientBasic (gratuit): 2 cereri/lună
- ClientPremium (49 MDL/lună): cereri nelimitate
- ProfessionalBasic (gratuit): 3 oferte/lună
- ProfessionalProfessional (99 MDL/lună): oferte nelimitate
- ProfessionalBusiness (199 MDL/lună): toate funcționalitățile premium

### 2. Subscriptions
Abonamente active ale utilizatorilor la planuri specifice.

### 3. UsageLimits
Limite de utilizare pentru fiecare utilizator (resetate lunar):
- JobRequestsPerMonth (pentru clienți)
- QuotesPerMonth (pentru profesioniști)
- Alte limite pentru funcționalități premium

### 4. Payments
Istoricul plăților efectuate în sistem.

### 5. PremiumFeatures
Funcționalități premium pay-per-use activate pentru utilizatori.

## Date Inițiale

După aplicarea migrării, planurile de bază vor fi create automat prin seed data.

## Verificare

Pentru a verifica că migrarea a fost aplicată corect:

```sql
-- Verifică tabelele noi
SELECT table_name FROM information_schema.tables 
WHERE table_schema = 'public' 
AND table_name IN ('SubscriptionPlans', 'Subscriptions', 'UsageLimits', 'Payments', 'PremiumFeatures');

-- Verifică planurile seed
SELECT * FROM "SubscriptionPlans";
```

## Rollback (dacă e necesar)

```bash
dotnet ef migrations remove --startup-project ../MrFix.API
```

## Notă Importantă

**Fără Free Trial** - Sistemul este configurat fără perioadă de încercare gratuită. Utilizatorii încep direct cu planul Basic (gratuit) și pot upgrade la planuri premium prin plată.
