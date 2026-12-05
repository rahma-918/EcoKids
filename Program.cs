using EcoKids.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Enregistrement des services personnalisés (Injection de dépendances)
builder.Services.AddSingleton<EcoKids.Services.ITriService, EcoKids.Services.TriService>();
builder.Services.AddSingleton<EcoKids.Services.IQuizService, EcoKids.Services.QuizService>();
builder.Services.AddScoped<EcoKids.Services.IJoueurService, EcoKids.Services.JoueurService>();
builder.Services.AddScoped<EcoKids.Services.IMissionService, EcoKids.Services.MissionService>();
builder.Services.AddScoped<EcoKids.Services.IBadgeService, EcoKids.Services.BadgeService>();
builder.Services.AddScoped<EcoKids.Services.IParentService, EcoKids.Services.ParentService>();

// TON SERVICE AJOUTÉ ICI
builder.Services.AddSingleton<EcoKids.Services.IConseilService, EcoKids.Services.ConseilService>();

// Configuration de la base de données de Rahma
builder.Services.AddDbContext<EcoKidsContext>(o => o.UseSqlite("Data Source=ecokids.db"));

// Configuration des sessions
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddScoped<EcoKids.Services.IActiviteService, EcoKids.Services.ActiviteService>();

var app = builder.Build();

// Migration de la base de données
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<EcoKidsContext>().Database.Migrate();
}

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

// Middleware de Rahma (redirige vers le profil si pas créé) - CORRIGÉ ICI
app.Use(async (ctx, next) =>
{
    if (!Path.HasExtension(ctx.Request.Path.Value))
    {
        // La correction est sur cette ligne : ctx.RequestServices au lieu de ctx.Request.Services
        var joueur = ctx.RequestServices.GetRequiredService<EcoKids.Services.IJoueurService>().Obtenir();

        if (!joueur.ProfilCree &&
            !ctx.Request.Path.StartsWithSegments("/Profil", StringComparison.OrdinalIgnoreCase))
        {
            ctx.Response.Redirect("/Profil");
            return;
        }
    }
    await next();
});

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();