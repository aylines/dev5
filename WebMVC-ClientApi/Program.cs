using WebMVC_ClientApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
// Enregistrer le client API
builder.Services.AddHttpClient<ProduitApiClient>(client =>
{
   // client.BaseAddress = new Uri("https://localhost:7115/");// URL de ton API WebApiF
    client.BaseAddress = new Uri("http://localhost:5049/");// URL de ton API WebApiF
}
);
// Client API nommé (pour AuthController)
builder.Services.AddHttpClient("ApiClient", client =>
{
    //access api avec https
    // client.BaseAddress = new Uri("https://localhost:7115/");
    //access api avec http
    client.BaseAddress = new Uri("http://localhost:5049/");
});

builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();

//Ajouter l'authentification par cookie
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Auth/Login";
    });


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

//app.UseHttpsRedirection();
app.UseStaticFiles();
//csp :juste après UseStaticFiles() :
app.Use(async (ctx, next) =>
{
    ctx.Response.Headers["Content-Security-Policy"] =
        "default-src 'self'; " +
        "script-src 'self'; " +
        "style-src 'self'; " +
        "img-src 'self'; " +
        "font-src 'self'; " +
        "object-src 'none'; " +
        "frame-ancestors 'none'; " +
        "base-uri 'self'; " +
        "form-action 'self';";

    await next();
});

app.UseRouting();

app.UseAuthorization();
app.UseSession();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Produit}/{action=Index}/{id?}");

app.Run();
