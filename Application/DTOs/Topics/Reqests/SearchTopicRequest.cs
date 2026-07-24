namespace Application.DTOs.Topics.Request
{
    public class SearchTopicRequest
    {
        public string? Text { get; set; } = "";
        public int Limit { get; set; } = 3;
    }
}
