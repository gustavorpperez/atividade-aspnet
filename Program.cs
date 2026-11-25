using Bibliotec_MVC.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ConexaoPadrao")
    )
);

//configura a autenticação utilizando cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        // pagina para qual o usuario será direcionado caso não esteja autenticado.
        options.LoginPath = "/Login?index";

        // pagina para qual o usuario será direcionado ccaso não tenha permissão
        options.AccessDeniedPath = "/Login/AcessoNegado";

        // define o tempo de validade da altenticação
        // inatividade
        options.ExpireTimeSpan = TimeSpan.FromHours(2);

        // renova a validade da autenticaçãi conforme a atividade do usurio
        options.SlidingExpiration = true;

    });
    builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// a ordem é importante -> primeiro identifica o usuario, depois ve se ele tem permissão
// primeiro UseAuthentications();
// depois -> app.UseAuthorization();

// verifica se o usuario possui permissão para acessar o recurso solicitado
app.UseAuthentication();

// verifica se o usuario possui permissão para acessar o recurso solcitado
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=login}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

