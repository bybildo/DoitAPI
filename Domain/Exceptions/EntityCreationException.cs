namespace Domain.Exceptions
{
    public class EntityCreationException : Exception
    {
        public int? numberAtTheEnd { get; private set; }

        public EntityCreationException(string message, int? numberAtTheEnd = null) : base(message)
        {
            this.numberAtTheEnd = numberAtTheEnd;
        }
    }
}
