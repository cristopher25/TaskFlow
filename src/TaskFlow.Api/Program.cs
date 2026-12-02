using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TaskFlow.Application.Abstractions;
using TaskFlow.Application.Auth;
using TaskFlow.Application.Tasks;
using TaskFlow.Domain.Entities;
using TaskFlow.Infrastructure.Persistence;
using TaskFlow.Infrastructure.Security;
using TaskStatus = TaskFlow.Domain.Entities.TaskStatus;

var builder = WebApplication.CreateBuilder(args);
var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key must be configured.");
var issuer = builder.Configuration["Jwt:Issuer"] ?? "TaskFlow";
var audience = builder.Configuration["Jwt:Audience"] ?? "TaskFlowClient";
builder.Services.AddSingleton<IConfigurationValues>(new JwtValues(jwtKey, issuer, audience));
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=taskflow.db"));
builder.Services.AddScoped<ITaskRepository, TaskRepository>(); builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICredentialService, CredentialService>(); builder.Services.AddScoped<TaskService>(); builder.Services.AddScoped<AuthService>();
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? ["http://localhost:5173"]).AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o => { o.TokenValidationParameters = new() { ValidateIssuer = true, ValidIssuer = issuer, ValidateAudience = true, ValidAudience = audience, ValidateIssuerSigningKey = true, IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)), ValidateLifetime = true, ClockSkew = TimeSpan.FromSeconds(30) }; });
builder.Services.AddAuthorization(); builder.Services.AddEndpointsApiExplorer();
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
var app = builder.Build();
await using (var scope = app.Services.CreateAsyncScope()) { var db = scope.ServiceProvider.GetRequiredService<AppDbContext>(); await db.Database.EnsureCreatedAsync(); await SeedAsync(scope.ServiceProvider, app.Configuration); }
app.UseCors(); app.UseAuthentication(); app.UseAuthorization();
app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));
var auth = app.MapGroup("/api/auth");
auth.MapPost("/register", async (RegisterRequest req, AuthService service, CancellationToken ct) => { try { return Results.Created("/api/auth/me", await service.RegisterAsync(new(req.Email, req.DisplayName, req.Password), ct)); } catch (ArgumentException e) { return Results.ValidationProblem(new Dictionary<string,string[]> { ["request"] = [e.Message] }); } catch (InvalidOperationException e) { return Results.Conflict(new { message = e.Message }); } });
auth.MapPost("/login", async (LoginRequest req, AuthService service, CancellationToken ct) => { var result = await service.LoginAsync(req.Email, req.Password, ct); return result is null ? Results.Unauthorized() : Results.Ok(result); });
auth.MapGet("/me", (ClaimsPrincipal user) => Results.Ok(new { id = user.FindFirstValue(ClaimTypes.NameIdentifier), email = user.FindFirstValue(ClaimTypes.Email), displayName = user.Identity?.Name })).RequireAuthorization();
auth.MapGet("/public", () => Results.Ok(new { message = "This route is public." }));
var tasks = app.MapGroup("/api/tasks").RequireAuthorization();
tasks.MapGet("/", async (ClaimsPrincipal user, TaskService service, CancellationToken ct) => Results.Ok(await service.ListAsync(UserId(user), ct)));
tasks.MapGet("/{id:guid}", async (Guid id, ClaimsPrincipal user, TaskService service, CancellationToken ct) => { var item = await service.GetAsync(id, UserId(user), ct); return item is null ? Results.NotFound() : Results.Ok(item); });
tasks.MapPost("/", async (TaskRequest req, ClaimsPrincipal user, TaskService service, CancellationToken ct) => { try { var item = await service.CreateAsync(ToInput(req), UserId(user), ct); return Results.Created($"/api/tasks/{item.Id}", item); } catch (ArgumentException e) { return Results.ValidationProblem(new Dictionary<string,string[]> { ["request"] = [e.Message] }); } });
tasks.MapPut("/{id:guid}", async (Guid id, TaskRequest req, ClaimsPrincipal user, TaskService service, CancellationToken ct) => { try { var item = await service.UpdateAsync(id, ToInput(req), UserId(user), ct); return item is null ? Results.NotFound() : Results.Ok(item); } catch (ArgumentException e) { return Results.ValidationProblem(new Dictionary<string,string[]> { ["request"] = [e.Message] }); } });
tasks.MapDelete("/{id:guid}", async (Guid id, ClaimsPrincipal user, TaskService service, CancellationToken ct) => await service.DeleteAsync(id, UserId(user), ct) ? Results.NoContent() : Results.NotFound());
app.Run();
static string UserId(ClaimsPrincipal user) => user.FindFirstValue(ClaimTypes.NameIdentifier)!;
static TaskInput ToInput(TaskRequest r) { if (!Enum.TryParse<TaskStatus>(r.Status, true, out var status)) throw new ArgumentException("Status must be Todo, InProgress, or Done."); return new(r.Title, r.Description, status, r.DueDate); }
static async Task SeedAsync(IServiceProvider services, IConfiguration config)
{
    var users = services.GetRequiredService<AppDbContext>();
    var email = config["Demo:Email"] ?? "demo@taskflow.local";
    if (await users.Users.AnyAsync(u => u.Email == email)) return;
    var hash = services.GetRequiredService<ICredentialService>().Hash(config["Demo:Password"] ?? "TaskFlow2026!");
    var user = new AppUser(email, "Demo User", hash); users.Users.Add(user);
    users.Tasks.AddRange(new TaskItem("Plan the week", "Choose three priorities for this week.", TaskStatus.InProgress, DateTimeOffset.UtcNow.AddDays(1), user.Id), new TaskItem("Review project brief", "Capture decisions and open questions.", TaskStatus.Todo, DateTimeOffset.UtcNow.AddDays(3), user.Id), new TaskItem("Celebrate a small win", "Record one thing that went well.", TaskStatus.Done, null, user.Id));
    await users.SaveChangesAsync();
}
public sealed record RegisterRequest(string Email, string DisplayName, string Password);
public sealed record LoginRequest(string Email, string Password);
public sealed record TaskRequest(string Title, string? Description, string Status, DateTimeOffset? DueDate);
public sealed record JwtValues(string JwtKey, string Issuer, string Audience) : IConfigurationValues;
public partial class Program { }
