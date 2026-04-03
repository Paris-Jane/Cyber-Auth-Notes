# Guide 1: Quick start — how to use this repo as a copy-paste playbook

This repository is a **teaching snapshot** of ASP.NET Core Identity + a React (Vite) client: authentication, optional Google sign-in, MFA (TOTP), security headers, role-based authorization, and a minimal cookie-consent UX. Treat it as **annotated reference code**: copy the pieces you need into another project, then adjust namespaces, connection strings, routes, and branding.

## How to use it

1. **Skim this guide** for the file map and commands.
2. **Follow [02-STEP-BY-STEP.md](./02-STEP-BY-STEP.md)** when you want the same order as the class videos (Identity → session API → UI → roles → hardening → MFA → Google → cookies).
3. **Use [03-BY-FEATURE.md](./03-BY-FEATURE.md)** when you only need one concern (for example “just MFA” or “just cookie banner”).

For each file you copy:

- Replace **`RootkitAuth.API`** (and similar) with **your API project’s root namespace**.
- Replace **`ApplicationUser`** / **`AuthIdentityDbContext`** names only if you rename them consistently in **both** EF and `Program.cs`.
- Align **CORS** and **`FrontendUrl`** with your React dev server (often `http://localhost:5173` for Vite or `http://localhost:3000` for CRA).
- Set **`VITE_API_BASE_URL`** in the frontend to your API origin (including scheme and port), or the fetch calls default to same-origin.

## Terminal commands (reference)

**Backend (from your API project folder):**

```bash
# EF Core CLI (if not already installed as a tool)
dotnet tool install --global dotnet-ef

# Identity (packages vary by template; common teaching setup)
dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design

# After DbContext exists — replace names to match your context
dotnet ef migrations add InitialIdentity --context AuthIdentityDbContext
dotnet ef database update --context AuthIdentityDbContext

# Google auth (optional) — secrets, not committed
dotnet user-secrets init
dotnet add package Microsoft.AspNetCore.Authentication.Google
dotnet user-secrets set "Authentication:Google:ClientId" "<your-client-id>"
dotnet user-secrets set "Authentication:Google:ClientSecret" "<your-client-secret>"
```

**Frontend (from your React app folder):**

```bash
npm ci
# MFA page QR generation
npm add qrcode
npm add -D @types/qrcode
```

Use **`npm install`** instead of **`npm ci`** if you do not yet have a lockfile.

## Scratch notes

Your original video-order bullets live in **`7:.md`** at the repo root. The step-by-step guide in this folder expands and aligns them with the files actually present here.

## File inventory (this repo)

| Path | Purpose |
|------|--------|
| `backend/FilesAuth.API/Program.cs` | Service registration: Identity + EF SQLite, roles, Google (optional), cookie options, CORS, authorization policies, security headers middleware, identity endpoint mapping. **Contains commented-out original boilerplate** — merge into a real template, do not assume this file is a complete runnable entrypoint alone. |
| `backend/FilesAuth.API/appsettings.json` | Connection string name for Identity SQLite DB and optional `GenerateDefaultIdentityAdmin` seed settings. **May be a partial/commented fragment** — restore valid JSON when copying to a real app. |
| `backend/FilesAuth.API/Data/ApplicationUser.cs` | Subclass of `IdentityUser` for your app’s user row. |
| `backend/FilesAuth.API/Data/AuthIdentityDbContext.cs` | EF Core context for Identity tables. |
| `backend/FilesAuth.API/Data/AuthRoles.cs` | Role name constants (`Admin`, `Customer`). |
| `backend/FilesAuth.API/Data/AuthPolicies.cs` | Authorization policy name constants. |
| `backend/FilesAuth.API/Data/AuthIdentityGenerator.cs` | Startup seed: creates roles and a default admin user from configuration. |
| `backend/FilesAuth.API/Infrastructure/SecurityHeaders.cs` | Middleware extension adding Content-Security-Policy (with a Swagger dev exception). |
| `backend/FilesAuth.API/Controllers/AuthController.cs` | Custom endpoints: current session (`/me`), logout, Google external login challenge + callback, provider list. |
| `backend/FilesAuth.API/Controllers/RootbeerController.cs` | Example **authorized** admin routes alongside public catalog-style reads; illustrates `[Authorize(Policy = ...)]`. |
| `frontend/App.tsx` | Wires `CookieConsentProvider`, `AuthProvider`, routes for login/register/logout/MFA/cookies/admin. |
| `frontend/src/lib/AuthAPI.ts` | Fetch helpers for Identity endpoints (`/api/auth/...`), MFA (`/api/auth/manage/2fa`), and external login URLs. |
| `frontend/src/lib/rootbeersApi.ts` | Example API client: public GETs without cookies, admin POST/GET with `credentials: 'include'`. |
| `frontend/src/types/AuthSession.ts` | Type matching JSON from `GET /api/auth/me`. |
| `frontend/src/types/TwofactorStatus.ts` | Type matching Identity MFA status payloads. |
| `frontend/src/context/AuthContext.tsx` | Loads session on mount; exposes `refreshAuthState` for login/logout flows. |
| `frontend/src/context/CookieConsentContext.tsx` | Persists a simple “acknowledged” flag in `localStorage`. |
| `frontend/src/components/Header.tsx` | Nav links; shows signed-in state; gates Admin/MFA links. |
| `frontend/src/components/CookieConsentBanner.tsx` | Banner until user acknowledges; links to policy page. |
| `frontend/src/pages/LoginPage.tsx` | Email/password + optional TOTP/recovery + “remember me” + external provider buttons. |
| `frontend/src/pages/RegisterPage.tsx` | Posts to Identity `register` endpoint. |
| `frontend/src/pages/LogoutPage.tsx` | Calls logout API and refreshes auth context. |
| `frontend/src/pages/ManageMFAPage.tsx` | Enables/disables MFA and shows QR via `qrcode` package. |
| `frontend/src/pages/CookiePolicyPage.tsx` | Static teaching copy for cookie categories. |
| `frontend/src/pages/AdminRootbeerPage.tsx` | Example admin-only UI calling protected APIs. |
| `7:.md` | Your original step outline from lectures. |

**Not in this repo but assumed by `App.tsx`:** pages like `CatalogPage`, `ProductPage`, `CartPage`, and `CartProvider` belong to the fuller class app; when porting, either add those modules or remove the routes and imports you do not need.

## Official doc link (Google / social login)

Microsoft’s tutorial for external logins (package, middleware, and provider dashboard):  
[ASP.NET Core social authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/social/?view=aspnetcore-10.0&tabs=visual-studio)
