using Auth0.AspNetCore.Authentication;
using CAMPUS.BLL;
using CAMPUS.BLL.Interfaces;
using CAMPUS.BLL.Services;
using CAMPUS.DAL;
using CAMPUS.DAL.Repositories;
using CAMPUS.DOMAIN.Interface;
using CAMPUS.DOMAIN.Interfaces;
using CAMPUS.DOMAIN.Repositories;
using CAMPUS.PL;
using CAMPUS.PL.Registration;
using CAMPUS.PL.service;
using MailKit;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuth0WebAppAuthentication(options =>
{
    options.Domain = builder.Configuration["Auth0:Domain"];
    options.ClientId = builder.Configuration["Auth0:ClientId"];
    options.ClientSecret = builder.Configuration["Auth0:ClientSecret"];
    options.Scope = "openid profile email";                              // NEW
    options.OpenIdConnectEvents = new OpenIdConnectEvents
    {
        OnTokenValidated = async context =>
        {
            var principal = context.Principal!;
            var authId = principal.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var email = principal.FindFirstValue(ClaimTypes.Email)        // CHANGED
                     ?? principal.FindFirstValue("email")
                     ?? "";
            var name = principal.FindFirstValue("name") ?? email;

            var service = context.HttpContext.RequestServices.GetRequiredService<UserService>();
            // Get or create the user in the database based on the Auth0 ID
            var user = await service.GetOrCreateAsync(authId, email, name);

            var identity = (ClaimsIdentity)principal.Identity!;
            identity.AddClaim(new Claim(ClaimTypes.Role, user.Role.ToString()));
        },
        OnRemoteFailure = context =>
        {
            context.HandleResponse();
            context.Response.Redirect("/Error");
            return Task.CompletedTask;
        }
    };
});
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();   // used by the e-mails (Person 6)
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<ICommentRepository, CommentRepository>();   // Person 5
builder.Services.AddScoped<ICommentService, CommentService>();         // Person 5
builder.Services.AddScoped<IStatusService, StatusService>();           // Person 5
builder.Services.AddScoped<IServiceRequestImageRepository, ServiceRequestImageRepository>();
builder.Services.AddScoped<IImageService, ImageService>();
builder.Services.AddScoped<ITeamRepository, TeamRepository>();
builder.Services.AddScoped<ITeamService, TeamService>();           // Nathan Chin
builder.Services.AddRazorPages();

var connectionString = builder.Configuration.GetConnectionString("CampusDb");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Connection string 'CampusDb' is missing.");
}

builder.Services.AddDbContext<CampusDbContext>(options =>
    options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure()));

// Repositories
builder.Services.AddScoped<IServiceRequestRepository, ServiceRequestRepository>();
builder.Services.AddScoped<ILookupRepository, LookupRepository>();          // Person 1

// Services
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<ILookupService, LookupService>();             // Person 1
builder.Services.AddScoped<IRequestService, RequestService>();           // Person 3
builder.Services.AddScoped<IOverviewService, OverviewService>();         // Person 4
builder.Services.AddScoped<IAssignmentService, AssignmentService>();     // Person 4
builder.Services.AddScoped<IDashboardService, DashboardService>();       // Person 6
builder.Services.AddCampusNotifications(builder.Configuration);          // Person 6: e-mails

// Categories (FR-10)
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

// Editing with the facilities manager's permission (Yahya)
builder.Services.AddScoped<IRequestEditRepository, RequestEditRepository>();
builder.Services.AddScoped<IEditApprovalService, EditApprovalService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();