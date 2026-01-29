namespace CommentApi.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public string PageCode { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
