using ecomm.DataAccess.Repository;
using ecomm.DataAccess.Repository.IRepository;
using ecomm.Utility;
using ecomm_practice_3rd.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Stripe;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("new") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

//builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
//    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddDefaultTokenProviders().AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();
//builder.Services.AddScoped<ICategoryRepository,CategoryRepository>();
//builder.Services.AddScoped<ICoverTypeRepository,CoverTypeRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddRazorPages();
builder.Services.AddScoped<IEmailSender, EmailSender>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = $"/Identity/Account/Login";
    options.AccessDeniedPath = $"/Identity/Account/AccessDenied";
    options.LogoutPath = $"/Identity/Account/Logout";
});
builder.Services.AddAuthentication().AddFacebook(options =>      //facebook
{
    //options.AppId = "983895527694324";
    //options.AppSecret = "1b072a409d23f97f6aae0541308ea5cd";
    options.AppId = builder.Configuration["Authentication:Facebook:AppId"];
    options.AppSecret = builder.Configuration["Authentication:Facebook:AppSecret"];
});
builder.Services.AddAuthentication().AddGoogle(options =>        //google
{
    //options.ClientId = "1021884108418-59q02a1gmgr72922ggc4bil020tc40nn.apps.googleusercontent.com";
    //options.ClientSecret = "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";
    options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
    options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
});

//builder.Services.AddAuthentication().AddLinkedIn(options =>    // For LinkedIn

//{
//    options.ClientId = "77d4v1rcrd7mf7";
//    options.ClientSecret = "WPL_AP1.0Ppmn0kCZqq7whCy.nNQwPg==";
//});


//builder.Services.AddAuthentication().AddTwitter(options =>       //twitter
//{
//    options.ConsumerKey = "cK7x2zwhbdGe4QVQa9dQZqjnJ";
//    options.ConsumerSecret = "jiIC8jzISM4BUnZzeEiGcg71pU0AfQizAKu7dGnZqCGYUJGBl5";
//    options.RetrieveUserDetails = true;
//});

//Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(5);  //session timeout = if user inactive till 5 minutes so session will expire
    options.Cookie.HttpOnly = true;  //SecurityPurpose: Cookie is inaccessible to client-side scripts (JavaScript)
    options.Cookie.IsEssential = true;   //cokkie is neccesary for functional work 
});

builder.Services.Configure<StripeSetting>(builder.Configuration.GetSection("StripeSetting"));
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));  //..----> for Email.
builder.Services.Configure<SmsSettings>(builder.Configuration.GetSection("Twilio"));   //------->>> for twilio




var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseSession();
app.UseRouting();
StripeConfiguration.ApiKey = builder.Configuration.GetSection("StripeSetting")["Secretkey"];




app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{area=Customer}/{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
