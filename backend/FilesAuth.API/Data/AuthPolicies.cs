// =============================================================================
// PURPOSE:
//   Authorization policy names used in [Authorize(Policy = "...")] attributes.
//   Policies are wired to roles (or claims) in Program.cs.
//
// CUSTOMIZE FOR A NEW PROJECT:
//   - Add policies for other areas (Billing, Reports) and map them to roles/claims.
// =============================================================================
namespace RootkitAuth.API.Data
{
    public class AuthPolicies
    {
        public const string ManageCatalog = "ManagingCatalog";
    }
}