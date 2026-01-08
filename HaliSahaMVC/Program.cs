using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// --- YENÝ EKLENEN KÝMLÝK DOÐRULAMA SERVÝSLERÝ ---
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login"; // Kullanýcý giriþ yapmadýðýnda yönlendirilecek sayfa
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    });
// --------------------------------------------------

builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient("HaliSahaApi", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiSettings:BaseUrl"]);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// --- ÖNEMLÝ SIRALAMA: BU ÝKÝ SATIRI EKLEYÝN ---
app.UseAuthentication(); // Kimlik doðrulamayý etkinleþtir
app.UseAuthorization();  // Yetkilendirmeyi etkinleþtir
// ---------------------------------------------

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Sahalar}/{action=Index}/{id?}");

app.Run();