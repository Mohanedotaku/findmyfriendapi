using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using findmyfriendapi.Data;
using findmyfriendapi.Models;
using findmyfriendapi.Models.DTOs;
using findmyfriendapi.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Configure JWT
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"];

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Find My Friend API v1");
        c.RoutePrefix = string.Empty;
    });
}

int GetUserId(ClaimsPrincipal user)
{
    var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier);
    return userIdClaim != null ? int.Parse(userIdClaim.Value) : 0;
}

// Auth endpoints
app.MapPost("/api/auth/register", async (RegisterDto dto, IAuthService authService) =>
{
    var result = await authService.RegisterAsync(dto);
    return result == null ? Results.BadRequest(new { message = "Username or email already exists" }) : Results.Ok(result);
}).WithTags("Authentication");

app.MapPost("/api/auth/login", async (LoginDto dto, IAuthService authService) =>
{
    var result = await authService.LoginAsync(dto);
    return result == null ? Results.Unauthorized() : Results.Ok(result);
}).WithTags("Authentication");

app.MapGet("/api/auth/me", async (ClaimsPrincipal user, AppDbContext db) =>
{
    var userId = GetUserId(user);
    if (userId == 0) return Results.Unauthorized();
    var currentUser = await db.Users.FindAsync(userId);
    if (currentUser == null) return Results.NotFound();
    return Results.Ok(new { userId = currentUser.Id, username = currentUser.Username, email = currentUser.Email, createdAt = currentUser.CreatedAt });
}).RequireAuthorization().WithTags("Authentication");

// Location Request endpoints
app.MapPost("/api/requests", async (CreateLocationRequestDto dto, ClaimsPrincipal user, AppDbContext db) =>
{
    var userId = GetUserId(user);
    if (userId == 0) return Results.Unauthorized();
    var locationRequest = new LocationRequest { PhoneNumber = dto.PhoneNumber, Message = dto.Message, Timestamp = DateTime.UtcNow, IsResponded = false, UserId = userId };
    db.LocationRequests.Add(locationRequest);
    await db.SaveChangesAsync();
    return Results.Created($"/api/requests/{locationRequest.Id}", new LocationRequestResponseDto { Id = locationRequest.Id, PhoneNumber = locationRequest.PhoneNumber, Message = locationRequest.Message, Timestamp = locationRequest.Timestamp, IsResponded = locationRequest.IsResponded, UserId = locationRequest.UserId });
}).RequireAuthorization().WithTags("Location Requests");

app.MapGet("/api/requests", async (ClaimsPrincipal user, AppDbContext db, int page = 1, int pageSize = 50) =>
{
    var userId = GetUserId(user);
    if (userId == 0) return Results.Unauthorized();
    var requests = await db.LocationRequests.Where(r => r.UserId == userId).OrderByDescending(r => r.Timestamp).Skip((page - 1) * pageSize).Take(pageSize).Select(r => new LocationRequestResponseDto { Id = r.Id, PhoneNumber = r.PhoneNumber, Message = r.Message, Timestamp = r.Timestamp, IsResponded = r.IsResponded, UserId = r.UserId }).ToListAsync();
    return Results.Ok(requests);
}).RequireAuthorization().WithTags("Location Requests");

app.MapGet("/api/requests/pending", async (ClaimsPrincipal user, AppDbContext db) =>
{
    var userId = GetUserId(user);
    if (userId == 0) return Results.Unauthorized();
    var requests = await db.LocationRequests.Where(r => r.UserId == userId && !r.IsResponded).OrderByDescending(r => r.Timestamp).Select(r => new LocationRequestResponseDto { Id = r.Id, PhoneNumber = r.PhoneNumber, Message = r.Message, Timestamp = r.Timestamp, IsResponded = r.IsResponded, UserId = r.UserId }).ToListAsync();
    return Results.Ok(requests);
}).RequireAuthorization().WithTags("Location Requests");

app.MapPut("/api/requests/{id}/respond", async (int id, ClaimsPrincipal user, AppDbContext db) =>
{
    var userId = GetUserId(user);
    if (userId == 0) return Results.Unauthorized();
    var request = await db.LocationRequests.Where(r => r.Id == id && r.UserId == userId).FirstOrDefaultAsync();
    if (request == null) return Results.NotFound();
    request.IsResponded = true;
    await db.SaveChangesAsync();
    return Results.Ok(new { message = "Request marked as responded" });
}).RequireAuthorization().WithTags("Location Requests");

app.MapDelete("/api/requests/{id}", async (int id, ClaimsPrincipal user, AppDbContext db) =>
{
    var userId = GetUserId(user);
    if (userId == 0) return Results.Unauthorized();
    var request = await db.LocationRequests.Where(r => r.Id == id && r.UserId == userId).FirstOrDefaultAsync();
    if (request == null) return Results.NotFound();
    db.LocationRequests.Remove(request);
    await db.SaveChangesAsync();
    return Results.Ok(new { message = "Request deleted successfully" });
}).RequireAuthorization().WithTags("Location Requests");

// Location Response endpoints
app.MapPost("/api/responses", async (CreateLocationResponseDto dto, ClaimsPrincipal user, AppDbContext db) =>
{
    var userId = GetUserId(user);
    if (userId == 0) return Results.Unauthorized();
    var locationResponse = new LocationResponse { PhoneNumber = dto.PhoneNumber, Latitude = dto.Latitude, Longitude = dto.Longitude, Timestamp = DateTime.UtcNow, UserId = userId };
    db.LocationResponses.Add(locationResponse);
    var relatedRequest = await db.LocationRequests.Where(r => r.PhoneNumber == dto.PhoneNumber && r.UserId == userId && !r.IsResponded).OrderByDescending(r => r.Timestamp).FirstOrDefaultAsync();
    if (relatedRequest != null) relatedRequest.IsResponded = true;
    await db.SaveChangesAsync();
    return Results.Created($"/api/responses/{locationResponse.Id}", new LocationResponseResponseDto { Id = locationResponse.Id, PhoneNumber = locationResponse.PhoneNumber, Latitude = locationResponse.Latitude, Longitude = locationResponse.Longitude, Timestamp = locationResponse.Timestamp, UserId = locationResponse.UserId });
}).RequireAuthorization().WithTags("Location Responses");

app.MapGet("/api/responses", async (ClaimsPrincipal user, AppDbContext db, int page = 1, int pageSize = 50) =>
{
    var userId = GetUserId(user);
    if (userId == 0) return Results.Unauthorized();
    var responses = await db.LocationResponses.Where(r => r.UserId == userId).OrderByDescending(r => r.Timestamp).Skip((page - 1) * pageSize).Take(pageSize).Select(r => new LocationResponseResponseDto { Id = r.Id, PhoneNumber = r.PhoneNumber, Latitude = r.Latitude, Longitude = r.Longitude, Timestamp = r.Timestamp, UserId = r.UserId }).ToListAsync();
    return Results.Ok(responses);
}).RequireAuthorization().WithTags("Location Responses");

app.MapDelete("/api/responses/{id}", async (int id, ClaimsPrincipal user, AppDbContext db) =>
{
    var userId = GetUserId(user);
    if (userId == 0) return Results.Unauthorized();
    var response = await db.LocationResponses.Where(r => r.Id == id && r.UserId == userId).FirstOrDefaultAsync();
    if (response == null) return Results.NotFound();
    db.LocationResponses.Remove(response);
    await db.SaveChangesAsync();
    return Results.Ok(new { message = "Response deleted successfully" });
}).RequireAuthorization().WithTags("Location Responses");

// Health check endpoint
app.MapGet("/api/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow })).WithTags("Health");

// Start ngrok in background and get URL
Task.Run(async () =>
{
    try
    {
        Console.WriteLine("🔄 Starting ngrok...");
        
        // Start ngrok using PowerShell script
        var ngrokProcess = new System.Diagnostics.Process
        {
            StartInfo = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = "-ExecutionPolicy Bypass -File start-ngrok.ps1",
                UseShellExecute = false,
                CreateNoWindow = true,
                WorkingDirectory = Directory.GetCurrentDirectory()
            }
        };
        ngrokProcess.Start();
        
        Console.WriteLine("⏳ Waiting for ngrok to initialize...");
        
        // Wait for ngrok to initialize and retry multiple times
        using var httpClient = new HttpClient();
        for (int i = 0; i < 20; i++)
        {
            try
            {
                await Task.Delay(1000);
                var response = await httpClient.GetStringAsync("http://localhost:4040/api/tunnels");
                var json = System.Text.Json.JsonDocument.Parse(response);
                
                if (json.RootElement.GetProperty("tunnels").GetArrayLength() > 0)
                {
                    var publicUrl = json.RootElement.GetProperty("tunnels")[0].GetProperty("public_url").GetString();
                    
                    // Display URL in console
                    Console.WriteLine("\n" + new string('=', 80));
                    Console.WriteLine("🌍 NGROK PUBLIC URL");
                    Console.WriteLine(new string('=', 80));
                    Console.WriteLine($"📱 Public URL: {publicUrl}");
                    Console.WriteLine($"📱 API Base: {publicUrl}/api");
                    Console.WriteLine($"📊 Dashboard: http://localhost:4040");
                    Console.WriteLine(new string('=', 80) + "\n");
                    break;
                }
            }
            catch
            {
                if (i == 19)
                {
                    Console.WriteLine("⚠️ Could not connect to ngrok after 20 seconds");
                    Console.WriteLine("💡 Check if ngrok is installed correctly");
                }
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"⚠️ Error starting ngrok: {ex.Message}");
    }
});

app.Run();