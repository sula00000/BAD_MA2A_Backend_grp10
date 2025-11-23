using System.Text;
using BAD_MA2A_Solution_grp10.Data;
using BAD_MA2A_Solution_grp10.Models;
using BAD_MA2A_Solution_grp10.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Claims;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// ---------------------- SERILOG (OPGAVE B) ----------------------
builder.Host.UseSerilog((context, services, loggerConfig) =>
{
    loggerConfig
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext();
});

// ---------------------- DB CONTEXT ----------------------
var conString = builder.Configuration.GetConnectionString("FoodAppDB")
               ?? throw new InvalidOperationException("Connection string 'FoodAppDB' not found.");

builder.Services.AddDbContext<FoodAppContext>(options =>
    options.UseSqlServer(conString));

// ---------------------- IDENTITY (OPGAVE A) ----------------------
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<FoodAppContext>()
    .AddDefaultTokenProviders();

// ---------------------- JWT (OPGAVE A) ----------------------
var jwtSettings = builder.Configuration.GetSection("JWT");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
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
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });

// ---------------------- SERVICES ----------------------
builder.Services.AddScoped<MenuService>();
builder.Services.AddScoped<LogService>();   // <-- DETTE ER DET NYE

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ---------------------- SWAGGER ----------------------
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "BAD API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Indtast: Bearer {token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// ---------------------- PIPELINE ----------------------

// Serilog request-logging (valgfri men nice)
app.UseSerilogRequestLogging();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

// LOGGING AF POST / PUT / DELETE (OPGAVE B)
app.Use(async (context, next) =>
{
    if (HttpMethods.IsPost(context.Request.Method) ||
        HttpMethods.IsPut(context.Request.Method) ||
        HttpMethods.IsDelete(context.Request.Method))
    {
        var email = context.User.FindFirst(ClaimTypes.Email)?.Value;
        var userName = email ?? context.User.Identity?.Name ?? "anonymous";

        Log.Information(
            "HTTP {Method} {Path} executed by {User}",
            context.Request.Method,
            context.Request.Path,
            userName);
    }

    await next();
});
app.UseAuthorization();

app.MapControllers();

// Hvis du vil bruge seeding, kan du slå det til igen:
SeedDatabase(app);
await SeedIdentityAsync(app);

app.Run();

// ---------------------- SEED-FUNKTIONER ----------------------
// (ingen ændringer her – jeg lader dem være som du havde dem)
static void SeedDatabase(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<FoodAppContext>();

    if (context.Cooks.Any()) return;

    var cook = new Cook
    {
        Navn = "Noah",
        Adresse = "Finlandsgade 17, 8200 Aarhus N",
        Telefon = "+45 71555080",
        FoodSafetyCoursePassed = true
    };
    context.Cooks.Add(cook);
    context.SaveChanges();

    var customer = new Customer
    {
        Adresse = "Finsensgade 1493",
        Telefon = "+45 20895056",
        Betaling = "mobilepay"
    };
    context.Customers.Add(customer);
    context.SaveChanges();

    var cyclist = new Cyclist
    {
        Telefon = "+45 31310544",
        Cykel = "Elektrisk cykel"
    };
    context.Cyclists.Add(cyclist);
    context.SaveChanges();

    var dish1 = new Dish
    {
        Navn = "Pasta",
        Pris = "30DKK",
        Antal = 3,
        Start = DateTime.Parse("2025-09-17 11:30"),
        Slut = DateTime.Parse("2025-09-17 12:30")
    };

    var dish2 = new Dish
    {
        Navn = "Romkugle",
        Pris = "3DKK",
        Antal = 10,
        Start = DateTime.Parse("2025-09-17 08:00"),
        Slut = DateTime.Parse("2025-09-17 12:30")
    };

    context.dishes.AddRange(dish1, dish2);
    context.SaveChanges();

    var order = new Order
    {
        Tidspunkt = DateTime.Parse("2025-09-17 12:00"),
        Total = "72DKK",
        CustomerId = customer.CustomerId
    };
    context.Orders.Add(order);
    context.SaveChanges();

    var od1 = new OrderDish { Antal = 2, OrderId = order.OrderId, DishId = dish1.DishId };
    var od2 = new OrderDish { Antal = 4, OrderId = order.OrderId, DishId = dish2.DishId };
    context.OrderDishes.AddRange(od1, od2);
    context.SaveChanges();

    var trip = new Trip
    {
        Start = DateTime.Parse("2025-09-17 11:50"),
        Slut = DateTime.Parse("2025-09-17 12:16"),
        Løn = 150,
        CyclistId = cyclist.CyclistId
    };
    context.Trips.Add(trip);
    context.SaveChanges();

    var r1 = new Rute { Adresse = "Finlandsgade 17", Tidspunkt = DateTime.Parse("2025-09-17 12:00"), Type = "Pickup", TripId = trip.TripId };
    var r2 = new Rute { Adresse = "Ny munkegade 118", Tidspunkt = DateTime.Parse("2025-09-17 12:09"), Type = "Pickup", TripId = trip.TripId };
    var r3 = new Rute { Adresse = "Finsensgade 1493", Tidspunkt = DateTime.Parse("2025-09-17 12:16"), Type = "Delivery", TripId = trip.TripId };
    context.Ruter.AddRange(r1, r2, r3);
    context.SaveChanges();

    var rating = new Rating
    {
        Stjerner = 4.8m,
        Kommentar = null,
        CookId = cook.CookId,
        CustomerId = customer.CustomerId
    };
    context.Ratings.Add(rating);
    context.SaveChanges();
}

static async Task SeedIdentityAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    string[] roles = { "Admin", "Manager", "Cook", "Cyclist" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    async Task CreateUser(string email, string password, string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser { UserName = email, Email = email };
            await userManager.CreateAsync(user, password);
            await userManager.AddToRoleAsync(user, role);
        }
    }

    await CreateUser("admin@test.dk", "Admin123!", "Admin");
    await CreateUser("manager@test.dk", "Manager123!", "Manager");
    await CreateUser("cook@test.dk", "Cook123!", "Cook");
    await CreateUser("cyclist@test.dk", "Cyclist123!", "Cyclist");
}
