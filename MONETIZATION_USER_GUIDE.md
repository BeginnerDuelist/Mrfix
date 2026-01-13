# Ghid Utilizare Sistem de Monetizare - MrFix

## Pentru Administratori

### Gestionarea Planurilor de Abonament

#### Creare Plan Nou
1. Navighează la **Subscription Plans** în meniul Admin
2. Click pe **Adaugă Plan Nou**
3. Completează formul:
   - **Tip Plan**: Selectează tipul (ClientBasic, ClientPremium, etc.)
   - **Nume (RO/RU)**: Numele planului în ambele limbi
   - **Descriere**: Detalii despre plan
   - **Preț Lunar/Anual**: Prețurile în MDL
   - **Limite**: Setează limitele pentru job requests sau quotes
   - **Comision**: Procentul de comision pe tranzacții
   - **Funcționalități**: Bifează funcționalitățile premium incluse
4. Salvează planul

#### Editare Plan Existent
1. Click pe butonul **Edit** (creion) lângă plan
2. Modifică câmpurile dorite
3. Salvează modificările

**NOTĂ**: Modificările se aplică doar pentru abonamente noi. Abonamentele existente păstrează condițiile la care au fost create.

#### Dezactivare/Activare Plan
- Click pe butonul **Toggle Active** pentru a activa/dezactiva un plan
- Planurile dezactivate nu mai sunt disponibile pentru achiziție, dar abonamentele existente rămân active

#### Vizualizare Abonamente Active
- Navighează la **Subscriptions** pentru a vedea toți utilizatorii cu abonamente active
- Poți vedea detalii despre plan, status, data expirării, etc.

### Procesare Abonamente Expirate
- Opțional: Configurează un job automat pentru procesarea abonamentelor expirate
- Sau apelează manual endpoint-ul: `POST /api/admin/subscriptions/process-expired`

---

## Pentru Dezvoltatori Frontend

### API Endpoints Disponibile

#### 1. Obținere Planuri (Public)

```http
GET /api/subscription/plans
```

**Răspuns:**
```json
[
  {
    "subscriptionPlanId": 1,
    "planType": "ClientBasic",
    "nameRo": "Client Basic",
    "nameRu": "Клиент Базовый",
    "descriptionRo": "Plan gratuit pentru clienți - 2 cereri de servicii pe lună",
    "descriptionRu": "Бесплатный план для клиентов - 2 запроса услуг в месяц",
    "price": 0,
    "yearlyPrice": 0,
    "jobRequestsLimit": 2,
    "quotesLimit": null,
    "commissionPercentage": 2.0,
    "hasVerifiedBadge": false,
    "hasSearchPriority": false,
    "isActive": true
  }
]
```

#### 2. Status Abonament Utilizator (Autentificat)

```http
GET /api/subscription/my-status
Authorization: Bearer {token}
```

**Răspuns:**
```json
{
  "hasActiveSubscription": true,
  "currentSubscription": {
    "subscriptionId": 5,
    "userId": 123,
    "status": "Active",
    "startDate": "2026-01-01T00:00:00Z",
    "endDate": "2026-02-01T00:00:00Z",
    "autoRenew": true,
    "pricePaid": 49.00,
    "plan": { ... }
  },
  "usageLimits": [
    {
      "usageLimitId": 10,
      "limitType": "JobRequestsPerMonth",
      "currentUsage": 1,
      "limitValue": 2,
      "resetDate": "2026-02-01T00:00:00Z",
      "isLimitReached": false
    }
  ],
  "canCreateJobRequest": true,
  "canCreateQuote": false,
  "remainingJobRequests": 1,
  "remainingQuotes": null
}
```

#### 3. Creare Abonament (Autentificat)

```http
POST /api/subscription
Authorization: Bearer {token}
Content-Type: application/json

{
  "subscriptionPlanId": 2,
  "isYearly": false
}
```

**Răspuns succes:**
```json
{
  "subscriptionId": 5,
  "userId": 123,
  "status": "Active",
  "startDate": "2026-01-13T10:00:00Z",
  "endDate": "2026-02-13T10:00:00Z",
  "pricePaid": 49.00,
  "plan": { ... }
}
```

**Răspuns eroare:**
```json
{
  "errors": [
    {
      "propertyName": "general",
      "errorCode": "Utilizatorul are deja un abonament activ"
    }
  ]
}
```

#### 4. Anulare Abonament (Autentificat)

```http
POST /api/subscription/{subscriptionId}/cancel
Authorization: Bearer {token}
Content-Type: application/json

{
  "reason": "Nu mai am nevoie de serviciu"
}
```

#### 5. Istoricul Abonamentelor (Autentificat)

```http
GET /api/subscription/my-history
Authorization: Bearer {token}
```

### Integrare în UI

#### Afișare Planuri

```typescript
// Exemplu React/TypeScript
const PricingPlans: React.FC = () => {
  const [plans, setPlans] = useState<SubscriptionPlan[]>([]);
  
  useEffect(() => {
    fetch('/api/subscription/plans')
      .then(res => res.json())
      .then(data => setPlans(data));
  }, []);
  
  return (
    <div className="pricing-grid">
      {plans.map(plan => (
        <PricingCard key={plan.subscriptionPlanId} plan={plan} />
      ))}
    </div>
  );
};
```

#### Verificare Limite înainte de Acțiune

```typescript
// Verifică dacă utilizatorul poate crea job request
const checkCanCreateJobRequest = async () => {
  const response = await fetch('/api/subscription/my-status', {
    headers: { 'Authorization': `Bearer ${token}` }
  });
  const status = await response.json();
  
  if (!status.canCreateJobRequest) {
    // Afișează mesaj de upgrade
    showUpgradeModal(status.currentSubscription?.plan);
    return false;
  }
  
  return true;
};
```

#### Afișare Badge Plan Curent

```typescript
const UserSubscriptionBadge: React.FC = () => {
  const { subscription } = useSubscription();
  
  if (!subscription) return null;
  
  return (
    <div className="subscription-badge">
      <span className="badge badge-premium">
        {subscription.plan.nameRo}
      </span>
      {subscription.plan.hasVerifiedBadge && (
        <VerifiedIcon />
      )}
    </div>
  );
};
```

### Gestionare Erori

Când utilizatorul atinge limita, API-ul va returna eroare:

```json
{
  "errors": [
    {
      "propertyName": "limit",
      "errorCode": "Ați atins limita de 2 cereri pe lună. Upgrade la plan Premium pentru cereri nelimitate."
    }
  ]
}
```

Afișează acest mesaj și oferă buton de upgrade către planul premium.

---

## Flux Utilizator Tipic

### Pentru Clienți:

1. **Înregistrare** → Primește automat plan **ClientBasic** (gratuit)
2. **Creare Job Request** → Poate crea 2 cereri/lună
3. **Limită atinsă** → Primește notificare să facă upgrade
4. **Upgrade** → Selectează **ClientPremium** (49 MDL/lună)
5. **Cereri nelimitate** → Poate crea câte cereri dorește

### Pentru Profesioniști:

1. **Înregistrare** → Primește automat plan **ProfessionalBasic** (gratuit)
2. **Trimitere Quote** → Poate trimite 3 oferte/lună
3. **Limită atinsă** → Primește notificare să facă upgrade
4. **Upgrade** → Selectează **Professional** (99 MDL) sau **Business** (199 MDL)
5. **Funcționalități Premium** → Badge verificat, statistici, oferte nelimitate

---

## Exemple de Componente UI

### Modal de Upgrade

```jsx
<UpgradeModal 
  currentPlan={currentPlan}
  availablePlans={availablePlans}
  onUpgrade={handleUpgrade}
/>
```

### Afișare Limite Rămase

```jsx
<UsageLimitIndicator
  current={1}
  limit={2}
  limitType="Job Requests"
  resetDate={resetDate}
/>
```

### Card Plan de Abonament

```jsx
<PlanCard
  plan={plan}
  isCurrentPlan={isCurrentPlan}
  onSelect={handleSelectPlan}
  features={[
    { name: "Job Requests", value: plan.jobRequestsLimit || "Nelimitat" },
    { name: "Comision", value: `${plan.commissionPercentage}%` },
    { name: "Badge Verificat", included: plan.hasVerifiedBadge }
  ]}
/>
```

---

## Testare

### Scenarii de Test

1. **Test creare abonament**
   - Creează un utilizator nou
   - Verifică că are plan Basic
   - Upgrade la Premium
   - Verifică că limitele s-au actualizat

2. **Test limite**
   - Creează 2 job requests (limita pentru Basic)
   - Încearcă să creezi al 3-lea → ar trebui să eșueze
   - Upgrade la Premium
   - Creează al 3-lea job request → ar trebui să reușească

3. **Test anulare abonament**
   - Anulează un abonament activ
   - Verifică că statusul este "Cancelled"
   - Verifică că utilizatorul redevine Basic

## Suport

Pentru întrebări sau probleme, contactați echipa de dezvoltare sau consultați documentația completă în repository.
