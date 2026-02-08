using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Globalization;
using System.Text;
using WebApiF.Data;
using WebApiF.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Forcer JSON à utiliser la culture Invariant (point)
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;
builder.Services.AddControllers();
// EF sans identity
builder.Services.AddDbContext<MydbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
//Ajouter le service Produit
builder.Services.AddScoped<IProduitService, ProduitService>();
//Ajouter le service user
builder.Services.AddScoped<UserService>();

//Swagger
builder.Services.AddEndpointsApiExplorer(); 
builder.Services.AddSwaggerGen();

// Récupération config JWT
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]);

// Ajouter l’authentification JWT
builder.Services.AddAuthentication(options
    => { options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme; 
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options => { options.TokenValidationParameters = new TokenValidationParameters 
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
//Ajouter le service JwtService
builder.Services.AddScoped<JwtService>();
//Ajouter le service UserService
builder.Services.AddScoped<UserService>();
var app = builder.Build();

// Configure the HTTP request pipeline.

// Activer Swagger en développement
if (app.Environment.IsDevelopment()) 
{
    app.UseSwagger(); 
    app.UseSwaggerUI();
}


//app.UseHttpsRedirection();

app.UseAuthentication();
// UseAuthentication(); obligatoire avant UseAuthorization
app.UseAuthorization();

app.MapControllers();

app.Run();
