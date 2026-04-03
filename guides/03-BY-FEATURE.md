# Guide 3: By feature area

Use this when you want to implement or copy **one concern** without walking the full video order.

---

## Core Identity + cookie authentication

**What it does:** Email/password users stored in SQLite via EF Core; ASP.NET Core Identity issues an **auth cookie**. The SPA uses `fetch(..., { credentials: 'include' })` so the browser sends that cookie to the API.

**Backend files**

- `Data/ApplicationUser.cs`, `Data/AuthIdentityDbContext.cs`
- `Program.cs` — `AddDbContext`, `AddIdentityApiEndpoints`, `UseAuthentication`, `MapIdentityApi`
- Migrations + `appsettings.json` connection string

**Frontend files**

- `src/types/AuthSession.ts`, `src/lib/AuthAPI.ts` (register/login/logout/session)
- `src/pages/LoginPage.tsx`, `RegisterPage.tsx`, `LogoutPage.tsx`
- `src/context/AuthContext.tsx`, `App.tsx` provider + routes

**Customize**

- Password rules: `Configure<IdentityOptions>` in `Program.cs`.
- Cookie lifetime / sliding: `ConfigureApplicationCookie` in `Program.cs`.
- API base URL: `VITE_API_BASE_URL` for the SPA.

---

## Session endpoint (“me”) and logout

**What it does:** The built-in Identity map does not always expose everything your UI needs in one shape. `AuthController` adds `GET /api/auth/me` for a stable JSON session DTO and `POST /api/auth/logout` for explicit sign-out.

**Files**

- `Controllers/AuthController.cs`
- `AuthAPI.ts` — `getAuthSession`, `logoutUser`

**Customize**

- Add claims or profile fields on `ApplicationUser`, then include them in `GetCurrentSession`.
- Change `DefaultExternalReturnPath` for Google return routes.

---

## Authorization (roles + policies)

**What it does:** Named **policies** map to **roles**. Controllers use `[Authorize(Policy = ...)]`. The SPA reads `roles` from `me` to show or hide UI (defense in depth: always enforce on the server).

**Backend files**

- `Data/AuthRoles.cs`, `Data/AuthPolicies.cs`
- `Program.cs` — `AddAuthorization` policy definitions
- `Data/AuthIdentityGenerator.cs` — dev-friendly role + admin user seed
- Example: `Controllers/RootbeerController.cs`

**Frontend files**

- `Header.tsx`, `AdminRootbeerPage.tsx`, `rootbeersApi.ts`

**Customize**

- Rename roles/policies; add new policies (claims-based, etc.).
- Remove or secure `AuthIdentityGenerator` before production; use proper admin provisioning.

---

## Security hardening

**What it does:** Stricter cookies; optional **Content-Security-Policy** header via middleware (with a development exception for Swagger paths).

**Files**

- `Program.cs` — `ConfigureApplicationCookie`, pipeline order
- `Infrastructure/SecurityHeaders.cs`

**Customize**

- Expand CSP with nonces/hashes if you add inline scripts.
- Re-enable `UseHsts`, `UseHttpsRedirection`, and tighten CORS for production.

---

## Multi-factor authentication (TOTP)

**What it does:** Uses Identity’s mapped **`/api/auth/manage/2fa`** endpoint to fetch shared key, enable after verifying a code, disable, and reset recovery codes. Login accepts `twoFactorCode` or `twoFactorRecoveryCode` in the JSON body.

**Backend**

- Identity map already provides the endpoint when `MapIdentityApi` is registered.
- Ensure authentication runs before the endpoint is hit.

**Frontend files**

- `types/TwofactorStatus.ts`, `lib/AuthAPI.ts` (MFA helpers)
- `pages/ManageMFAPage.tsx` — builds `otpauth://` URI and QR via `qrcode`
- `pages/LoginPage.tsx` — optional MFA fields
- `App.tsx` + `Header.tsx` — route and link

**Customize**

- Change issuer string in `ManageMFAPage` for authenticator app display.
- Match API route casing to your Identity version (`manage/2fa`).

---

## Third-party authentication (Google)

**What it does:** OAuth challenge through ASP.NET Core Google handler; external cookie links to Identity user; callback redirects back to the SPA with query errors on failure.

**Backend files**

- `Program.cs` — conditional `AddGoogle`
- `Controllers/AuthController.cs` — `providers`, `external-login`, `external-callback`
- User secrets: `Authentication:Google:ClientId` / `ClientSecret`

**Frontend files**

- `AuthAPI.ts` — `getExternalProviders`, `buildExternalLoginUrl`
- `LoginPage.tsx` — provider buttons and `externalError` query display

**Customize**

- Add other providers using the same pattern (different scheme names and packages).
- Register redirect URIs in Google Cloud console to match your API’s callback path (`/signin-google` by default in this pattern).

---

## Cookie consent (banner + policy)

**What it does:** Frontend-only **acknowledgement** stored in `localStorage`; static policy view explains essential cookies. This does **not** replace legal compliance work.

**Files**

- `context/CookieConsentContext.tsx` — storage key and state
- `components/CookieConsentBanner.tsx`
- `pages/CookiePolicyPage.tsx`
- `App.tsx` — provider + banner placement + route
- `Header.tsx` — link to `/cookies`

**Customize**

- Rename `cookieConsentStorageKey` for your product.
- Extend to granular consent (analytics/marketing) if product requires it.

---

## Example domain API (catalog + admin)

**What it does:** Shows public vs authenticated admin behavior; not strictly “auth” but demonstrates **calling protected APIs with cookies**.

**Files**

- `Controllers/RootbeerController.cs`
- `lib/rootbeersApi.ts`, `pages/AdminRootbeerPage.tsx`

**Customize**

- Replace with your own entities; keep the **authorize** attributes on sensitive actions.
