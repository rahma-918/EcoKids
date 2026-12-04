var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Enregistrement des services personnalisés (Injection de dépendances)
builder.Services.AddSingleton<EcoKids.Services.ITriService, EcoKids.Services.TriService>();
builder.Services.AddSingleton<EcoKids.Services.IQuizService, EcoKids.Services.QuizService>();
builder.Services.AddScoped<EcoKids.Services.IJoueurService, EcoKids.Services.JoueurService>();

// AJOUT ICI : Le service pour les conseils écologiques
builder.Services.AddSingleton<EcoKids.Services.IConseilService, EcoKids.Services.ConseilService>();

// Configuration des sessions
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(); // Une seule fois !

// On construit l'application (UNE SEULE FOIS)
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Nécessaire pour charger le CSS et les images
app.UseRouting();

app.UseSession(); // Une seule fois, après UseRouting
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();