namespace Domain.Entities
{
    public class Topic
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public int UsesTotal { get; private set; }
        public List<Lesson> Lessons { get; private set; }

        private Topic() { }

        public Topic(string name)
        {
            Name = name;
            UsesTotal = 0;
        }

        public void AddUses()
        {
            UsesTotal++;
        }
    }
}
