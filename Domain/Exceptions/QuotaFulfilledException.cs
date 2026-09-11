namespace Domain.Exceptions
{
    public class QuotaFulfilledException : Exception
    {
        public QuotaFulfilledException(string message) : base(message) { }
    }
}
