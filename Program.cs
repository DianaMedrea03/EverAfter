using Microsoft.EntityFrameworkCore;
using EverAfter.Web.Data;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration
    .GetConnectionString("EverAfterWebContext")
    ?? throw new InvalidOperationException(
        "Connection string 'EverAfterWebContext' not found.");

// Contextul pentru tabelele aplicatiei
builder.Services.AddDbContext<EverAfterWebContext>(options =>
    options.UseSqlServer(connectionString));

// Contextul pentru autentificare
builder.Services.AddDbContext<EverAfterIdentityContext>(options =>
    options.UseSqlServer(connectionString));

// Configurarea Identity
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount =
        !builder.Environment.IsDevelopment();
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<EverAfterIdentityContext>();
builder.Services.AddAuthentication()
    .AddBearerToken(IdentityConstants.BearerScheme);

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("DoarOrganizator", policy =>
        policy.RequireRole("Organizator"));

    options.AddPolicy("DoarMiriMobile", policy =>
    {
        policy.AddAuthenticationSchemes(
            IdentityConstants.BearerScheme);

        policy.RequireAuthenticatedUser();
        policy.RequireRole("Miri");
    });
});

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder(
        "/LocationPages", "DoarOrganizator");

    options.Conventions.AuthorizeFolder(
        "/SupplierPages", "DoarOrganizator");

    options.Conventions.AuthorizeFolder(
        "/WeddingPages", "DoarOrganizator");

    options.Conventions.AuthorizeFolder(
        "/ContractPages", "DoarOrganizator");
});
builder.Services.AddControllers();
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

// Crearea rolurilor si a conturilor
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<ApplicationUser>>();

    var context = scope.ServiceProvider
        .GetRequiredService<EverAfterIdentityContext>();

    // Crearea rolurilor
    string[] roles = { "Organizator", "Miri" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            var result = await roleManager.CreateAsync(
                new IdentityRole(role));

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Rolul {role} nu a putut fi creat.");
            }
        }
    }

    // Conturi de test pentru organizatori
    if (app.Environment.IsDevelopment())
    {
        var organizatori = new[]
        {
            new
            {
                FirstName = "Diana",
                LastName = "Medrea",
                Email = "diana.medrea@everafter.ror",
                Password = builder.Configuration["Organizatori:DianaPassword"]
    ?? throw new InvalidOperationException("Parola Dianei nu este configurată.")
            },

            new
            {
                FirstName = "Bianca",
                LastName = "Marincas",
                Email = "bianca.marincas@everafter.ro",
                Password = builder.Configuration["Organizatori:BiancaPassword"]
    ?? throw new InvalidOperationException("Parola Biancăi nu este configurată.")
            }
        };

        foreach (var organizator in organizatori)
        {
            var user = await userManager.FindByEmailAsync(
                organizator.Email);

            if (user == null)
            {
                await using var transaction =
                    await context.Database.BeginTransactionAsync();

                user = new ApplicationUser
                {
                    FirstName = organizator.FirstName,
                    LastName = organizator.LastName,
                    UserName = organizator.Email,
                    Email = organizator.Email,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(
                    user, organizator.Password);

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        string.Join(", ",
                            result.Errors.Select(e => e.Description)));
                }

                var roleResult = await userManager.AddToRoleAsync(
                    user, "Organizator");

                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Rolul de Organizator nu a putut fi atribuit.");
                }

                await transaction.CommitAsync();
            }
        }
    }
}

app.Run();