# Guide 2: Step-by-step implementation order

This walkthrough follows the **class video sequence** and your notes in `7:.md`, aligned with the files in this repository. After each step, build/run and fix namespace or path issues before moving on.

---

## Initial assumptions

- You already have (or will create) an ASP.NET Core Web API and a React SPA.
- You will rename **`RootkitAuth.API`** to match **your** API namespace everywhere you paste code.
- **`Program.cs` in this repo** interleaves **new** Identity/auth blocks with **commented-out** original lines. When porting, **merge** the active blocks into your real `Program.cs` rather than deleting your working host builder.

---

## Step 1 — ASP.NET Core Identity + EF Core SQLite

**1.1 Packages and tools**

From the API project directory:

```bash
dotnet tool install --global dotnet-ef
dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design
```

**1.2–1.3 Data model**

- Add `ApplicationUser.cs` — extends `IdentityUser`.
- Add `AuthIdentityDbContext.cs` — extends `IdentityDbContext<ApplicationUser>`.

**1.4 Connection string**

- In `appsettings.json`, add a connection string for SQLite (see this repo’s key name `RootkitIdentityConnection` as a pattern). Use a **unique filename** for your project.

**1.5 `Program.cs`**

Wire up, in order (see comments in `Program.cs`):

- `AddDbContext<AuthIdentityDbContext>` with `UseSqlite(...)`.
- `AddIdentityApiEndpoints<ApplicationUser>()` plus `.AddRoles<IdentityRole>()` and `.AddEntityFrameworkStores<AuthIdentityDbContext>()`.
- `app.UseAuthentication()` before authorization.
- `app.MapGroup("/api/auth").MapIdentityApi<ApplicationUser>();` so the built-in register/login/MFA endpoints exist.

**1.6 Migrations**

```bash
dotnet ef migrations add InitialIdentity --context AuthIdentityDbContext
dotnet ef database update --context AuthIdentityDbContext
```

---

## Step 2 — Auth state from the API (“who am I?”)

**2.1** Add `AuthController.cs`:

- `GET /api/auth/me` returns anonymous JSON when not signed in, or user + roles when signed in.
- `POST /api/auth/logout` signs out via `SignInManager`.

**2.2** Frontend type `AuthSession.ts` — mirrors the `me` response.

**2.3** Frontend `AuthAPI.ts` — `getAuthSession`, `registerUser`, `loginUser`, `logoutUser` using `credentials: 'include'` so cookies flow on cross-origin setups.

---

## Step 3 — Login, register, logout pages

- Extend `AuthAPI.ts` as needed.
- Add routes in `App.tsx` for `/login`, `/register`, `/logout`.
- Add `LoginPage.tsx`, `RegisterPage.tsx`, `LogoutPage.tsx`.
- Update `Header.tsx` with links.

---

## Step 4 — React auth context and conditional UI

- Add `AuthContext.tsx` — load session on mount; expose `refreshAuthState`.
- Wrap the router with `AuthProvider` in `App.tsx`.
- Use `useAuth()` in `Header` and pages after login/logout to refresh UI.

---

## Step 5 — Authorization (roles + policies)

**Backend**

- Add `AuthRoles.cs` and `AuthPolicies.cs`.
- In `Program.cs`, register policies with `RequireRole(...)`.
- Optional seed: `AuthIdentityGenerator.cs` + `GenerateDefaultIdentityAdmin` section in configuration (creates roles and admin user **once** at startup — remove or tighten for production).
- Example protected controller: `RootbeersController.cs` with `[Authorize(Policy = AuthPolicies.ManageCatalog)]` on mutating or admin-only actions.

**Frontend**

- `GET /api/auth/me` already returns `roles`; gate links (e.g. Admin) in `Header.tsx`.
- Add an admin page and API helper with `credentials: 'include'` (`rootbeersApi.ts`, `AdminRootbeerPage.tsx`).

---

## Step 6 — Hardening

- Add `SecurityHeaders.cs` and call `app.UseSecurityHeaders()` early in the pipeline (see `Program.cs` comments).
- Tighten `ConfigureApplicationCookie` (HttpOnly, SameSite, Secure, expiration) — already exemplified in this repo’s `Program.cs`.

---

## Step 7 — MFA (TOTP) with Identity’s built-in endpoints

**Frontend packages**

```bash
npm add qrcode
npm add -D @types/qrcode
```

- Add `TwofactorStatus.ts` and `ManageMFAPage.tsx`.
- Extend `AuthAPI.ts` with `POST /api/auth/manage/2fa` helpers.
- Add route `/mfa` and a nav link for signed-in users.

**Login**

- `LoginPage.tsx` collects optional `twoFactorCode` / `twoFactorRecoveryCode` and passes them to `loginUser`.

---

## Step 8 — Third-party authentication (Google)

Follow Microsoft’s doc:  
https://learn.microsoft.com/en-us/aspnet/core/security/authentication/social/?view=aspnetcore-10.0&tabs=visual-studio

**Backend**

```bash
dotnet user-secrets init
dotnet add package Microsoft.AspNetCore.Authentication.Google
dotnet user-secrets set "Authentication:Google:ClientId" "<id>"
dotnet user-secrets set "Authentication:Google:ClientSecret" "<secret>"
```

- In `Program.cs`, when client id/secret exist, `AddAuthentication().AddGoogle(...)` with `SignInScheme = IdentityConstants.ExternalScheme`.
- `AuthController.cs` exposes `providers`, `external-login`, and `external-callback`.

**Frontend**

- `AuthAPI.ts`: `getExternalProviders`, `buildExternalLoginUrl`.
- `LoginPage.tsx`: loads providers and navigates the browser to the external login URL.

**Configuration**

- Set backend `FrontendUrl` so callbacks redirect to your SPA.

---

## Step 9 — Cookie consent (UX + policy page)

- Add `CookieConsentContext.tsx` and `CookieConsentBanner.tsx`.
- Add `CookiePolicyPage.tsx` and route `/cookies`.
- Wrap the app with `CookieConsentProvider` and render the banner inside the router in `App.tsx`.
- Add a header link to the policy page.

This is a **teaching** banner (local acknowledgement + disclosure). Production needs legal review for your jurisdiction.

---

## Verification checklist

- Register → login → `me` shows authenticated and roles.
- Logout clears session.
- MFA: enable, log out, log in with TOTP (and test recovery code path if taught).
- Google: only appears when secrets configured; callback returns to SPA.
- Admin policy: non-admin receives 403 on protected endpoints; UI hides or warns.
- Cookie banner: acknowledge once, reload, banner stays dismissed.
