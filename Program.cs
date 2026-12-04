using EcoKids.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Enregistrement des services personnalisés (Injection de dépendances)
builder.Services.AddSingleton<EcoKids.Services.ITriService, EcoKids.Services.TriService>();
builder.Services.AddSingleton<EcoKids.Services.IQuizService, EcoKids.Services.QuizService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddScoped<EcoKids.Services.IJoueurService, EcoKids.Services.JoueurService>();
builder.Services.AddScoped<EcoKids.Services.IMissionService, EcoKids.Services.MissionService>();
builder.Services.AddScoped<EcoKids.Services.IBadgeService, EcoKids.Services.BadgeService>();
builder.Services.AddDbContext<EcoKidsContext>(o => o.UseSqlite("Data Source=ecokids.db"));
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<EcoKidsContext>().Database.Migrate();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.Use(async (ctx, next) =>
{
    if (!Path.HasExtension(ctx.Request.Path.Value))   // ignore css/js/images
    {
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