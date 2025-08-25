namespace WebApplication10.Data.Entities
{
    public class User
    {
        public int Id { get; set; }
        public required string Username { get; set; }
        public required string Email { get; set; }
        public string? Password { get; set; }
        public byte[] PasswordHash { get; set; } = Array.Empty<byte>();
        public DateTime CreatedAt { get; set; }
        public byte[] Salt { get; set; } = new byte[0];
    }
}
