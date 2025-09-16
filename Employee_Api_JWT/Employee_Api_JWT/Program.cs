using Employee_Api_JWT;
using Employee_Api_JWT.Identity;
using Employee_Api_JWT.ServiceContract;
using Employee_Api_JWT.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
string cs = builder.Configuration.GetConnectionString("JWT");
builder.Services.AddEntityFrameworkSqlServer().AddDbContext<ApplicationDbContext>
 (option => option.UseSqlServer(cs, b =>
 b.MigrationsAssembly("Employee_Api_JWT")));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//****
builder.Services.AddTransient<IRoleStore<ApplicationRole>, ApplicationRoleStore>();
builder.Services.AddTransient<UserManager<ApplicationUser>, ApplicationUserManager>();
builder.Services.AddTransient<SignInManager<ApplicationUser>, ApplicationSignInManager>();
builder.Services.AddTransient<RoleManager<ApplicationRole>, ApplicationRoleManager>();
builder.Services.AddTransient<IUserStore<ApplicationUser>, ApplicationUserStore>();
builder.Services.AddTransient<IUserService, UserService>();
builder.Services.AddIdentity<ApplicationUser, ApplicationRole>()
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddUserStore<ApplicationUserStore>()
.AddUserManager<ApplicationUserManager>()
.AddRoleManager<ApplicationRoleManager>()
.AddSignInManager<ApplicationSignInManager>()
.AddRoleStore<ApplicationRoleStore>()
.AddDefaultTokenProviders();

builder.Services.AddScoped<ApplicationRoleStore>();
builder.Services.AddScoped<ApplicationUserStore>();
//****

//Cors
builder.Services.AddCors(options =>
{
  options.AddPolicy(name: "MyPolicy", builder =>
  {
    builder.WithOrigins("http://localhost:4200/")
    .AllowAnyOrigin()
    .AllowAnyHeader()
    .AllowAnyMethod();
  });
});

//JWT Authentication
var appsettingSection = builder.Configuration.GetSection("AppSettings");
builder.Services.Configure<AppSettings>(appsettingSection);
var appsetting = appsettingSection.Get<AppSettings>();
var key = Encoding.ASCII.GetBytes(appsetting.Secret);
builder.Services.AddAuthentication(x =>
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
    ValidateAudience = false,
  };
});
//****

builder.Services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
  app.UseSwagger();
  app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseCors("MyPolicy");
app.UseAuthorization();

//ADD Users and Roles
//IServiceScopeFactory serviceScopeFactory = app.Services.GetRequiredService<IServiceScopeFactory>();
//using(IServiceScope  scope = serviceScopeFactory.CreateScope())
//{
//  var roleManager =scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
//  var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

//  //Create Roles
//  if(!await roleManager.RoleExistsAsync("Admin"))
//  {
//    var role = new ApplicationRole();
//    role.Name = "Admin";
//    await roleManager.CreateAsync(role);
//  }
//  if (!await roleManager.RoleExistsAsync("Employee"))
//  {
//    var role =new ApplicationRole();
//    role.Name = "Employee";
//    await roleManager.CreateAsync(role);
//  }

//  //Create User
//  if(await userManager.FindByNameAsync("Admin") == null)
//  {
//    var user = new ApplicationUser();
//    user.UserName = "Admin";
//    user.Email = "admin@gmail.com";
//    var chkUser = await userManager.CreateAsync(user, "Admin123#");
//    if (chkUser.Succeeded)
//    {
//      await userManager.AddToRoleAsync(user, "Admin");
//    }
//  }
//  if (await userManager.FindByNameAsync("Employee") == null)
//  {
//    var user = new ApplicationUser();
//    user.UserName = "Employee";
//    user.Email = "Employee@gmail.com";
//    var chkUser = await userManager.CreateAsync(user, "Admin123#");
//    if (chkUser.Succeeded)
//    {
//      await userManager.AddToRoleAsync(user, "Employee");
//    }
//  }
//}
app.MapControllers();

app.Run();
