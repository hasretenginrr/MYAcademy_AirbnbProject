using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using MYAcademy_AirbnbProject.Data;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Services.Concrete;
using MYAcademy_AirbnbProject.Settings;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// MongoDB Settings
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

builder.Services.AddSingleton<MongoDbContext>(); 


// AutoMapper
builder.Services.AddAutoMapper(typeof(Program).Assembly);

// Dependency Injection
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IAmenityService, AmenityService>();

builder.Services.AddScoped<IDistrictService, DistrictService>();

builder.Services.AddScoped<IReviewService, ReviewService>();

builder.Services.AddScoped<IAppUserService, AppUserService>();

builder.Services.AddScoped<IAdminService, AdminService>();

builder.Services.AddScoped<IHouseService, HouseService>();

builder.Services.AddScoped<IHomeService, HomeService>();

builder.Services.AddScoped<IStaysService, StaysService>();

builder.Services.AddScoped<IReservationService, ReservationService>();

builder.Services.AddScoped<IDashboardService, DashboardService>();

builder.Services.Configure<GeminiSettings>(builder.Configuration.GetSection(GeminiSettings.SectionName));
builder.Services.AddHttpClient<IGeminiClient, GeminiClient>(client => client.BaseAddress = new Uri(GeminiClient.BaseUrl));
builder.Services.AddScoped<IAiService, AiService>();

builder.Services.AddScoped<IPasswordHasher<Admin>, PasswordHasher<Admin>>();
builder.Services.AddScoped<DatabaseSeeder>();
builder.Services.AddScoped<MongoIndexInitializer>();

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

// Doğrulama mesajları da SharedResource'tan çevrilir: DTO'lardaki Türkçe ErrorMessage metni anahtar olarak kullanılır
builder.Services.AddControllersWithViews()
    .AddViewLocalization()
    .AddDataAnnotationsLocalization(options =>
        options.DataAnnotationLocalizerProvider = (_, factory) => factory.Create(typeof(MYAcademy_AirbnbProject.SharedResource)));

// Model binding'in İngilizce varsayılan mesajları ("The value '' is invalid") seçili dile çevrilir
builder.Services.AddOptions<Microsoft.AspNetCore.Mvc.MvcOptions>()
    .Configure<Microsoft.Extensions.Localization.IStringLocalizerFactory>((options, factory) =>
    {
        var localizer = factory.Create(typeof(MYAcademy_AirbnbProject.SharedResource));
        var messages = options.ModelBindingMessageProvider;
        messages.SetValueMustNotBeNullAccessor(_ => localizer["Bu alan zorunludur."]);
        messages.SetMissingBindRequiredValueAccessor(_ => localizer["Bu alan zorunludur."]);
        messages.SetMissingKeyOrValueAccessor(() => localizer["Bu alan zorunludur."]);
        messages.SetMissingRequestBodyRequiredValueAccessor(() => localizer["Bu alan zorunludur."]);
        messages.SetAttemptedValueIsInvalidAccessor((value, _) => localizer["\"{0}\" geçerli bir değer değil.", value]);
        messages.SetNonPropertyAttemptedValueIsInvalidAccessor(value => localizer["\"{0}\" geçerli bir değer değil.", value]);
        messages.SetUnknownValueIsInvalidAccessor(_ => localizer["Girilen değer geçerli değil."]);
        messages.SetNonPropertyUnknownValueIsInvalidAccessor(() => localizer["Girilen değer geçerli değil."]);
        messages.SetValueIsInvalidAccessor(value => localizer["\"{0}\" geçerli bir değer değil.", value]);
        messages.SetValueMustBeANumberAccessor(_ => localizer["Bu alana bir sayı girin."]);
        messages.SetNonPropertyValueMustBeANumberAccessor(() => localizer["Bu alana bir sayı girin."]);
    });

var supportedCultures = AppCultures.All
    .Select(x => new CultureInfo(x.Code))
    .ToArray();

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture(AppCultures.Default);
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});


builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.Name = "Stayora.Auth";
    });


var app = builder.Build();
MYAcademy_AirbnbProject.Localization.AppText.Initialize(
    app.Services.GetRequiredService<Microsoft.Extensions.Localization.IStringLocalizerFactory>());
using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<MongoIndexInitializer>().EnsureIndexesAsync();
    await scope.ServiceProvider.GetRequiredService<DatabaseSeeder>().SeedAsync();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseRequestLocalization();
app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication(); 
app.UseAuthorization(); 


app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
