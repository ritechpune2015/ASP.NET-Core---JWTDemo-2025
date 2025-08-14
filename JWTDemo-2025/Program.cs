using JWTDemo_2025.Migrations;
using JWTDemo_2025.Models;
using JWTDemo_2025.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();

builder.Services.AddSwaggerGen(c =>
{
	c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });

	// Add JWT Authentication to Swagger
	c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
	{
		Name = "Authorization",
		Type = SecuritySchemeType.Http,
		Scheme = "Bearer",
		BearerFormat = "JWT",
		In = ParameterLocation.Header,
		Description = "Enter 'Bearer' [space] and then your valid JWT token.\n\nExample: `Bearer abc123def456`"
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
			new string[] {}
		}
	});
});


var scon = builder.Configuration.GetConnectionString("scon");
builder.Services.AddDbContext<CompanyContext>(opt=>opt.UseSqlServer(scon));
builder.Services.AddIdentity<User, IdentityRole>().AddEntityFrameworkStores<CompanyContext>();

var jwtconfig = builder.Configuration.GetSection("JWT");
var issuer = jwtconfig["issuer"];
var audience = jwtconfig["audience"];
var key =Encoding.UTF8.GetBytes(jwtconfig["key"]);
var secret = new SymmetricSecurityKey(key);

builder.Services.AddAuthentication(
	 opt=> {
		 opt.DefaultScheme =
		 opt.DefaultForbidScheme =
		 opt.DefaultSignOutScheme =
		 opt.DefaultAuthenticateScheme =
		 opt.DefaultSignInScheme =
		 opt.DefaultChallengeScheme =
		 JwtBearerDefaults.AuthenticationScheme;
	 }
	).AddJwtBearer(opt => {
		opt.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters() { 
		  ValidateIssuer=true,
		  ValidateAudience=true,
		  ValidateLifetime=true,
		  ValidateIssuerSigningKey=true,
		  ValidIssuer=issuer,
		  ValidAudience=audience,
           IssuerSigningKey= secret
		};
	});

builder.Services.AddScoped<ITokenService, TokenService>();
var app = builder.Build();
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
