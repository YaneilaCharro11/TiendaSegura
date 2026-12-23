using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Autenticación por cookies (C2: sesión segura de 15 minutos)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
        .AddCookie(o =>
        {
            o.LoginPath = "/Cuenta/Login";

            // C2 - GESTIÓN DE SESIONES
            o.ExpireTimeSpan = TimeSpan.FromMinutes(15);            // expira tras 15 min sin uso
            o.SlidingExpiration = true;                             // se renueva mientras se usa
            o.Cookie.Name = "TiendaSegura.Sesion";
            o.Cookie.HttpOnly = true;                               // JavaScript no puede leerla
            o.Cookie.SecurePolicy = CookieSecurePolicy.Always;      // solo viaja por HTTPS
            o.Cookie.SameSite = SameSiteMode.Strict;                // no se envía desde otros sitios
        });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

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