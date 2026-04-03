// =============================================================================
// PURPOSE:
//   Application-specific user row for ASP.NET Core Identity. All standard fields
//   (Id, Email, PasswordHash, etc.) live on the base IdentityUser class.
//
// CUSTOMIZE FOR A NEW PROJECT:
//   - Add EF-mapped properties (ProfileImageUrl, DisplayName) and migrate.
//   - Keep the type name in sync with AddIdentityApiEndpoints<ApplicationUser>().
// =============================================================================
using Microsoft.AspNetCore.Identity;

namespace RootkitAuth.API.Data;

public class ApplicationUser : IdentityUser
{
    // You can add additional properties here if needed
}