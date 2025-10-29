namespace Neo.DTO
{
    public class CreateCommentDto
    {
        public string Content { get; set; } = string.Empty;
        public int LessonId { get; set; }
    }
}
