namespace Domain.Entities
{
    public class Collocation
    {
        public long Id { get; private set; }
        public string Text { get; private set; }
        public int UsesTotal { get; private set; }

        public List<CollocationAudio> CollocationAudios { get; set; } = new List<CollocationAudio>();

        private Collocation() { }

        public Collocation(string text)
        {
            Text = text;
            UsesTotal = 0;
        }

        public void AddUses()
        {
            UsesTotal++;
        }
    }
}
