namespace Domain.Entities
{
    public class Topic
    {
        public int Id { get; private set; }
        public string Name { get; private set; }

        private Topic() { }

        public Topic(string name)
        {
            Name = name;
        }
    }
}
