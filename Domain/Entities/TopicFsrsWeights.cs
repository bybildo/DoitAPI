using Domain.Constants;

namespace Domain.Entities
{
    public class TopicFsrsWeights
    {
        public long Id { get; private set; }
        public Guid UserId { get; private set; }
        public User User { get; private set; }
        public int TopicId { get; private set; }
        public Topic Topic { get; private set; }
        public double[] FsrsWeight { get; private set; }

        private TopicFsrsWeights() { }

        public TopicFsrsWeights(Guid userId, int topicId)
        {
            UserId = userId;
            TopicId = topicId;
            FsrsWeight = FsrsConstants.DefaultWeights;
        }
    }
}
