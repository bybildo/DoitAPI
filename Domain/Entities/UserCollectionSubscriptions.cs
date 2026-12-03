namespace Domain.Entities
{
    public class UserCollectionSubscriptions
    {
        public long UserId { get; set; }
        public User User { get; set; }

        public long CollectionId { get; set; }
        public Collection Collection { get; set; }

        public long? ParentCollectionId { get; set; }
        public Collection? ParentCollection { get; set; }

        public DateTime SignedAt { get; set; } = DateTime.UtcNow;

        private UserCollectionSubscriptions() { }
        public UserCollectionSubscriptions(long userId, long collectionId)
        {
            UserId = userId;
            CollectionId = collectionId;
        }

        public UserCollectionSubscriptions(long userId, Collection collection)
        {
            UserId = userId;
            Collection = collection;
        }
    }
}
