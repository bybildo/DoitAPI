namespace Domain.Entities
{
    public class UserCollectionAccess
    {
        public long UserId { get; set; }
        public User User { get; set; }
        public long CollectionId { get; set; }
        public Collection Collection { get; set; }

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        private UserCollectionAccess() { }

        public UserCollectionAccess(long userId, long collectionId)
        {
            UserId = userId;
            CollectionId = collectionId;
        }

        public UserCollectionAccess(long userId, Collection collection)
        {
            UserId = userId;
            Collection = collection;
        }
    }
}
