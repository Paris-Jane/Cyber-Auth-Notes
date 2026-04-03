// =============================================================================
// PURPOSE:
//   EF Core database context that contains Identity tables (Users, Roles, etc.).
//   Migrations are generated against this context name.
//
// CUSTOMIZE FOR A NEW PROJECT:
//   - Change class name + generic argument if you use a different user type.
//   - Switch UseSqlite to SqlServer/Npgsql in Program.cs if you change database.
// =============================================================================
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace RootkitAuth.API.Data;

public class AuthIdentityDbContext : IdentityDbContext<ApplicationUser>
{
    public AuthIdentityDbContext(DbContextOptions<AuthIdentityDbContext> options) : base(options)
    {
    }
}