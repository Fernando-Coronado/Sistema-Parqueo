using SistemaParqueo.DAL;
using SistemaParqueo.DAL.Repositories;
using SistemaParqueo.BLL.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// 1. Leer la cadena de conexión de Clever Cloud desde appsettings.json
string connectionString = "Server=bgf99ldi24hamsleemx5-mysql.services.clever-cloud.com;Port=3306;Database=bgf99ldi24hamsleemx5;Uid=uutjmm2efurq2dmx;Pwd=VWuVgF2Neg8arkxbgEF8;SslMode=Required;";
// 2. Inyección de dependencias para generar la independencia estricta entre capas
builder.Services.AddScoped<AuthService>();
builder.Services.AddSingleton(new ConexionDB(connectionString));

// Registrar Repositorios (DAL)
builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddScoped<TicketRepository>();
builder.Services.AddScoped<TarifaRepository>(); // <--- ¡AGREGADO PARA CONECTAR TARIFAS!

// Registrar Servicios de Lógica de Negocio (BLL)
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<TicketService>();
builder.Services.AddScoped<TarifaService>(); // <--- ¡AGREGADO PARA MANTENER LAS N-CAPAS STRICTAS!

// 3. Configurar el sistema de autenticación de seguridad para el Login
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


// ====== CÓDIGO DE INYECCIÓN DIRECTA DE ADMINISTRADOR ======
try
{
    using (var conn = new MySqlConnector.MySqlConnection(connectionString))
    {
        conn.Open();
        
        // 1. Limpiamos cualquier intento previo defectuoso
        using (var cmdDel = new MySqlConnector.MySqlCommand("DELETE FROM Usuarios WHERE username = 'admin';", conn))
        {
            cmdDel.ExecuteNonQuery();
        }
        
        // 2. Inyectamos el usuario con Estado = 1 (Activo) y el SHA2 de SQL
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