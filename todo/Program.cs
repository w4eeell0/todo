using todo.Mappers;
using todo.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDistributedMemoryCache(); // Pour stocker les sessions en mémoire
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Durée de la session
    options.Cookie.HttpOnly = true; // Sécurité
    options.Cookie.IsEssential = true; // Nécessaire pour GDPR
    options.Cookie.Name = ".TodoApp.Session"; // Nom du cookie
});

builder.Services.AddHttpContextAccessor();

// Enregistrer vos services
builder.Services.AddScoped<todoMapper>();
builder.Services.AddScoped<todoService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<AuthMapper>();



var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseSession();        // Initialize session first
app.UseRouting();        // Then handle routing
app.UseAuthorization();  // Then authorization

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=todo}/{action=List}/{id?}")
    .WithStaticAssets();


app.Run();
