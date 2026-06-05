namespace SistemaParqueo.DAL.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public int Estado { get; set; } // 1 = Activo, 0 = Inactivo
    }
}
