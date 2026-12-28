using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class EverAfterIdentityContext(DbContextOptions<EverAfterIdentityContext> options) : IdentityDbContext<EverAfter.Web.Data.ApplicationUser>(options)
{
}
