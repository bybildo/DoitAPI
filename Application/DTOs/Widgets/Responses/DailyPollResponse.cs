namespace Application.DTOs.Widgets.Responses
{
    public class DailyPollResponse
    {
        public string Question { get; set; } = null!;
        public int? SelectedOptionOrder { get; set; }
        public bool HasVoted => SelectedOptionOrder.HasValue;
        public List<DailyPollOptionResponse> Options { get; set; } = new();
    }

    public class DailyPollOptionResponse
    {
        public int Order { get; set; }
        public string Text { get; set; } = null!;
        public string? ImageUrl { get; set; }
        public double? Percentage { get; set; }
    }
}
