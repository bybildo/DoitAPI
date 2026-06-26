namespace Domain.Entities
{
    public class Collocation
    {
        public Guid Id { get; private set; }
        public string Text { get; private set; }

        private Collocation() { }

        public Collocation(string text)
        {
            Id = Guid.NewGuid();
            Text = text;
        }
    }
}
