using System.Diagnostics.Contracts;

namespace Domain.Entities
{
    public class UserCollectionSettings
    {
        public long UserId { get; set; }
        public User User { get; set; }

        public long CollectionId { get; set; }
        public Collection Collection { get; set; }

        public DateTime OpenedAt { get; set; }
        public bool IsFavorite { get; set; }

        private UserCollectionSettings() { }

        public UserCollectionSettings(long userId, long collectionId)
        {
            UserId = userId;
            CollectionId = collectionId;
        }

        public UserCollectionSettings(long userId, Collection collection)
        {
            UserId = userId;
            Collection = collection;
        }
    }
}
