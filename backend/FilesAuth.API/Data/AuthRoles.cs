// =============================================================================
// PURPOSE:
//   Single source of truth for role *names* stored in AspNetRoles and user claims.
//
// CUSTOMIZE FOR A NEW PROJECT:
//   - Rename/add constants; update seed code and any UI string checks (e.g. "Admin").
// =============================================================================
namespace RootkitAuth.API.Data
{
    public class AuthRoles
    {
        public const string Customer = "Customer";
        public const string Admin = "Admin";
    }
}