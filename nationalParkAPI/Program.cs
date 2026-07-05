////using Microsoft.EntityFrameworkCore;
////using nationalParkAPI.Data;
////using nationalParkAPI.DTOMapping;
////using nationalParkAPI.Repository;
////using nationalParkAPI.Repository.IRepository;
////using TrailAPI.Repository.IRepository;

////var builder = WebApplication.CreateBuilder(args);

////// Add services to the container.


////string cs=builder.Configuration.GetConnectionString("conStr"); 
////builder.Services.AddDbContext<ApplicationDbContext>(options=>options.UseSqlServer(cs));
////builder.Services.AddControllers();
////// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//////builder.Services.AddOpenApi();

////// Add Swagger services
////builder.Services.AddEndpointsApiExplorer();
////builder.Services.AddSwaggerGen();

////builder.Services.AddScoped<INationalParkRepository, NationalParkRepository>();  
////builder.Services.AddScoped<ITrailRepository, TrailRepository>();
////builder.Services.AddAutoMapper(typeof(MappingProfile)) ;



////var app = builder.Build();

////// Configure the HTTP request pipeline.
////if (app.Environment.IsDevelopment())
////{
////    //app.MapOpenApi();
////    app.UseSwagger();
////    app.UseSwaggerUI();
////}

////app.UseHttpsRedirection();

////app.UseAuthorization();

////app.MapControllers();

////app.Run();
//using Microsoft.EntityFrameworkCore;
//using nationalParkAPI.Data;
//using nationalParkAPI.DTOMapping;
//using nationalParkAPI.Repository;
//using nationalParkAPI.Repository.IRepository;
//using TrailAPI.Repository.IRepository;

//var builder = WebApplication.CreateBuilder(args);

//string cs = builder.Configuration.GetConnectionString("conStr");

//builder.Services.AddDbContext<ApplicationDbContext>(
//    options => options.UseSqlServer(cs));

//builder.Services.AddControllers();

//// Swagger
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//// Dependency Injection
//builder.Services.AddScoped<INationalParkRepository, NationalParkRepository>();
//builder.Services.AddScoped<ITrailRepository, TrailRepository>();

////// AutoMapper
////builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);
//builder.Services.AddAutoMapper(typeof(MappingProfile));

//var app = builder.Build();

//// Swagger Middleware
//app.UseSwagger();
//app.UseSwaggerUI();

//app.UseHttpsRedirection();
//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllers();

//app.Run();


using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using nationalParkAPI;
using nationalParkAPI.Data;
using nationalParkAPI.DTOMapping;
using nationalParkAPI.Repository;
using nationalParkAPI.Repository.IRepository;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text;
using TrailAPI.Repository.IRepository;

var builder = WebApplication.CreateBuilder(args);

string cs = builder.Configuration.GetConnectionString("conStr");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(cs));

builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<INationalParkRepository, NationalParkRepository>();
builder.Services.AddScoped<ITrailRepository, TrailRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>();
//JWT AUNTHENTICATION
var appSettingSection = builder.Configuration.GetSection("AppSettings");
builder.Services.Configure<AppSettings>(appSettingSection);
var appSetting = appSettingSection.Get<AppSettings>();
var key = Encoding.ASCII.GetBytes(appSetting.Secret);
builder.Services.AddAuthentication(
    x =>
    {
        x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    }).AddJwtBearer(x =>
    {
        x.RequireHttpsMetadata = false;
        x.SaveToken = true;
        x.TokenValidationParameters = new TokenValidationParameters()
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = false,
            ValidateAudience = false
        };
    });




var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Remove this line if you are not using ASP.NET Core Identity or JWT authentication.
app.UseAuthorization();

app.MapControllers();

app.Run();