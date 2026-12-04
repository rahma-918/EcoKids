var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Enregistrement des services personnalisés
builder.Services.AddSingleton<EcoKids.Services.ITriService, EcoKids.Services.TriService>();
builder.Services.AddSingleton<EcoKids.Services.IQuizService, EcoKids.Services.QuizService>();
builder.Services.AddScoped<EcoKids.Services.IJoueurService, EcoKids.Services.JoueurService>();

// VOTRE SERVICE
builder.Services.AddSingleton<EcoKids.Services.IConseilService, EcoKids.Services.ConseilService>();

// LES SERVICES DE RAHMA
builder.Services.AddScoped<EcoKids.Services.IMissionService, EcoKids.Services.MissionService>();
builder.Services.AddScoped<EcoKids.Services.IBadgeService, EcoKids.Services.BadgeService>();

// Configuration des sessions (CRUCIAL)
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

// On construit l'application
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();