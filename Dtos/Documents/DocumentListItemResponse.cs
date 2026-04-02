namespace DocumentManagerApi.Dtos.Documents
{
    public class DocumentListItemResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool IsPublic { get; set; }
        public string OwnerName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
