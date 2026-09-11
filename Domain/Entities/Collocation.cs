namespace Domain.Entities
{
    public class Collocation
    {
        public long Id { get; private set; }
        public string Text { get; private set; }
        public int UsesTotal { get; private set; }
        public int WordsCount { get; private set; } = 0;

        public List<CollocationAudio> CollocationAudios { get; set; } = new List<CollocationAudio>();

        private Collocation() { }

        public Collocation(string text)
        {
            Text = text;
            UsesTotal = 0;
            WordsCount = WordsCount = string.IsNullOrWhiteSpace(text)
                ? 0
                : text.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
        }

        public void AddUses()
        {
            UsesTotal++;
        }
    }
}
