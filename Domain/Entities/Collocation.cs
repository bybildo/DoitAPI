namespace Domain.Entities
{
    public class Collocation
    {
        public long Id { get; private set; }
        public string Text { get; private set; }

        private Collocation() { }

        public Collocation(string text)
        {
            Text = text;
        }
    }
}
