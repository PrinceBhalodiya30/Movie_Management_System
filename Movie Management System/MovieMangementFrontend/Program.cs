using Serilog;
using MovieMangementFrontend.Helpers;
using MovieMangementFrontend.Services;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("Logs/frontend_log.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddHttpContextAccessor();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(24);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Configure HttpClient mapped to the Web API
var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "https://localhost:7200/";

builder.Services.AddHttpClient("MovieManagementApi", client => {
    client.BaseAddress = new Uri(apiBaseUrl);
});

// Also register typed clients for services that use them
builder.Services.AddHttpClient<UserApiService>(client => {
    client.BaseAddress = new Uri(apiBaseUrl);
});
builder.Services.AddHttpClient<WatchlistApiService>(client => {
    client.BaseAddress = new Uri(apiBaseUrl);
});

// Register Helpers and API Services
builder.Services.AddScoped<SessionHelper>();
builder.Services.AddScoped(sp => new MovieApiService(sp.GetRequiredService<IHttpClientFactory>().CreateClient("MovieManagementApi"), sp.GetRequiredService<SessionHelper>()));
builder.Services.AddScoped(sp => new BookingApiService(sp.GetRequiredService<IHttpClientFactory>().CreateClient("MovieManagementApi"), sp.GetRequiredService<SessionHelper>()));
builder.Services.AddScoped(sp => new ReviewApiService(sp.GetRequiredService<IHttpClientFactory>().CreateClient("MovieManagementApi"), sp.GetRequiredService<SessionHelper>()));
builder.Services.AddScoped(sp => new AuthApiService(sp.GetRequiredService<IHttpClientFactory>().CreateClient("MovieManagementApi"), sp.GetRequiredService<SessionHelper>()));
builder.Services.AddScoped(sp => new CategoryApiService(sp.GetRequiredService<IHttpClientFactory>().CreateClient("MovieManagementApi"), sp.GetRequiredService<SessionHelper>()));
builder.Services.AddScoped(sp => new ActorApiService(sp.GetRequiredService<IHttpClientFactory>().CreateClient("MovieManagementApi"), sp.GetRequiredService<SessionHelper>()));
builder.Services.AddScoped(sp => new DashboardApiService(sp.GetRequiredService<IHttpClientFactory>().CreateClient("MovieManagementApi"), sp.GetRequiredService<SessionHelper>()));
builder.Services.AddScoped(sp => new OmdbApiService(sp.GetRequiredService<IHttpClientFactory>().CreateClient("MovieManagementApi"), sp.GetRequiredService<SessionHelper>()));
builder.Services.AddScoped(sp => new WatchlistApiService(sp.GetRequiredService<IHttpClientFactory>().CreateClient("MovieManagementApi"), sp.GetRequiredService<SessionHelper>()));
builder.Services.AddScoped(sp => new ShowtimeApiService(sp.GetRequiredService<IHttpClientFactory>().CreateClient("MovieManagementApi"), sp.GetRequiredService<SessionHelper>()));
builder.Services.AddScoped(sp => new AdminApiService(sp.GetRequiredService<IHttpClientFactory>().CreateClient("MovieManagementApi"), sp.GetRequiredService<SessionHelper>()));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseSerilogRequestLogging();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession(); // Important: UseSession before UseAuthorization!

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
