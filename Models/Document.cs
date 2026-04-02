namespace DocumentManagerApi.Models
{
    public class Document
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public bool IsPublic { get; set; }
        public bool IsDeleted { get; set; }
        public string OwnerId { get; set; } = string.Empty;
        public AppUser? Owner { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
