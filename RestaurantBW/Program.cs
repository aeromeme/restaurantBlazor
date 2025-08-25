using AutoMapper;
using Restaurant.Services;
using RestaurantBW.Components;

var builder = WebApplication.CreateBuilder(args);

// Register AutoMapper and your profile
builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddHttpClient();

builder.Services.AddScoped<Client>(sp =>
{
    var httpClient = sp.GetRequiredService<HttpClient>();
    var baseUrl = "http://localhost:5072"; // tu URL base
    return new Client(baseUrl, httpClient);
});

builder.Services.AddHttpClient<CategoryService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5072/"); // Use your API base URL
});

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(); // <-- Add this

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
