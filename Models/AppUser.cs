namespace DocumentManagerApi.Models
{
    public class AppUser
    {
        public string Id { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
        public DateTime CreatedAt { get; set; }

        public List<Document> Documents { get; set; } = new();
    }
}
