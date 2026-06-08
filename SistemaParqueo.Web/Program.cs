using SistemaParqueo.DAL;
using SistemaParqueo.DAL.Repositories;
using SistemaParqueo.BLL.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Haciendo una llamada a la cadena de conexión de clever cloud
string connectionString = "Server=bgf99ldi24hamsleemx5-mysql.services.clever-cloud.com;Port=3306;Database=bgf99ldi24hamsleemx5;Uid=uutjmm2efurq2dmx;Pwd=VWuVgF2Neg8arkxbgEF8;SslMode=Required;";
// Haciendo uso de inyección de dependencias para poder separar el código en MVC
builder.Services.AddScoped<AuthService>();
builder.Services.AddSingleton(new ConexionDB(connectionString));

// Registrando los repositorios DAL
builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddScoped<TicketRepository>();
builder.Services.AddScoped<TarifaRepository>(); // inyectando el modulo de tarifas para editarlas y que sean dinámicas

// Registrar la logica de Negocio BLL
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<TicketService>();
builder.Services.AddScoped<TarifaService>(); 

//  Configurarando el sistema de autenticación de seguridad para el Login
builder.Services.AddControllersWithViews();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login"; // Redirigir aquí si no ha iniciado sesión
        options.ExpireTimeSpan = TimeSpan.FromMinutes(20);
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

// Habilitar Seguridad y Login en la plataforma
app.UseAuthentication();
app.UseAuthorization();



app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");


// validando usuario admin
try
{
    using (var conn = new MySqlConnector.MySqlConnection(connectionString))
    {
        conn.Open();
        
    
        using (var cmdDel = new MySqlConnector.MySqlCommand("DELETE FROM Usuarios WHERE username = 'admin';", conn))
        {
            cmdDel.ExecuteNonQuery();
        }
        
        //  Inyectamos el usuario  y el SHA2 de SQL
        string query = "INSERT INTO Usuarios (username, password_hash, estado) VALUES ('admin', SHA2('admin123', 256), 1);";
        using (var cmdIns = new MySqlConnector.MySqlCommand(query, conn))
        {
            cmdIns.ExecuteNonQuery();
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error al inyectar admin: {ex.Message}");
}
// ==========================================================

app.Run();