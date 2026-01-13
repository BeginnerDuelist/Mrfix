# 🔧 Configurare MrFix - Ghid Setup

## 📋 Configurare `appsettings.json`

Fișierele `appsettings.json` conțin secrete și **NU** sunt incluse în repository pentru securitate.

### Pași pentru setup:

#### 1. API Configuration

```bash
cd MrFix.API
cp appsettings.Example.json appsettings.json
```

Apoi editează `appsettings.json` și înlocuiește:

**Azure Translator:**
```json
"Translator": {
  "Key": "YOUR_AZURE_TRANSLATOR_KEY_HERE",  // Obține din Azure Portal
  "Region": "westeurope",
  "Endpoint": "https://api.cognitive.microsofttranslator.com/"
}
```

**Google OAuth:**
```json
"GoogleCalendarCredentials": {
  "ClientId": "YOUR_GOOGLE_CLIENT_ID_HERE",  // Obține din Google Console
  "ClientSecret": "YOUR_GOOGLE_CLIENT_SECRET_HERE",
  "ProjectId": "YOUR_PROJECT_ID"
}
```

**Facebook OAuth:**
```json
"FacebookCredentials": {
  "AppId": "YOUR_FACEBOOK_APP_ID",  // Obține din Facebook Developers
  "AppSecret": "YOUR_FACEBOOK_APP_SECRET"
}
```

**Azure Blob Storage:**
```json
"BlobStorage": {
  "ServiceUri": "https://YOUR_STORAGE_ACCOUNT.blob.core.windows.net/",
  "ConnectionString": "YOUR_AZURE_STORAGE_CONNECTION_STRING_HERE"
}
```

**JWT Secret (IMPORTANT):**
```json
"Jwt": {
  "Key": "REPLACE_WITH_A_LONG_RANDOM_SECRET_KEY_AT_LEAST_32_CHARACTERS"
}
```

Generează un JWT secret:
```bash
# PowerShell
[Convert]::ToBase64String((1..64 | ForEach-Object { Get-Random -Maximum 256 }))

# Sau folosește un generator online: https://randomkeygen.com/
```

#### 2. Admin Configuration

```bash
cd MrFix.Admin
cp appsettings.Example.json appsettings.json
```

Apoi editează `appsettings.json` și înlocuiește:

**Azure Blob Storage:**
```json
"BlobStorage": {
  "ServiceUri": "https://YOUR_STORAGE_ACCOUNT.blob.core.windows.net/",
  "ConnectionString": "YOUR_AZURE_STORAGE_CONNECTION_STRING_HERE"
}
```

---

## 🔒 Securitate

⚠️ **NU** commit-a niciodată fișierele `appsettings.json` cu secrete reale!

✅ Fișierele `appsettings.json` sunt deja adăugate în `.gitignore`

✅ Folosește `appsettings.Example.json` ca template

---

## 🚀 Quick Start pentru Development

### Minim necesar pentru a rula local:

1. **Database Connection String** - deja configurat pentru PostgreSQL local
2. **JWT Secret** - generează unul random
3. **Celelalte secrete** - optional pentru testare (poți lăsa placeholder-uri)

### Fără Azure/OAuth:

Dacă nu ai conturi Azure sau OAuth, poți comenta temporar funcționalitățile:
- Translator - va folosi text original
- Blob Storage - poți folosi file system local
- OAuth - va folosi doar email/password login

---

## 📝 Environment Variables (Opțional)

Pentru production, folosește environment variables în loc de `appsettings.json`:

```bash
# Linux/Mac
export AppSettings__Jwt__Key="YOUR_SECRET_KEY"
export AppSettings__ConnectionStrings__DefaultConnection="YOUR_DB_CONNECTION"

# Windows PowerShell
$env:AppSettings__Jwt__Key="YOUR_SECRET_KEY"
$env:AppSettings__ConnectionStrings__DefaultConnection="YOUR_DB_CONNECTION"
```

---

## 🆘 Ajutor

Dacă întâmpini probleme cu configurarea:
1. Verifică că ai copiat `appsettings.Example.json` → `appsettings.json`
2. Verifică că toate placeholder-urile au fost înlocuite
3. Verifică că PostgreSQL rulează (Port 6543)
4. Verifică că baza de date `mrfixdb` există

**Eroare comună:** `The ConnectionString property has not been initialized`
→ Verifică connection string-ul în `appsettings.json`
