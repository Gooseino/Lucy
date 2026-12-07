namespace API1.DTOs
{
    public class TokenDTO
    {
        public string AccessToken { get; set; } = null!;

        public DateTime ExpiresAt { get; set; }

        public int UserId { get; set; }

        public string Username { get; set; } = null!;

        public string Role { get; set; } = null!;
    }
}
