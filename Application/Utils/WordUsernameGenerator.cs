using Application.Interfaces.Internal;
using Application.Interfaces.Repositories;

namespace Application.Utils
{
    public class WordUsernameGenerator : IUsernameGenerator
    {
        private readonly IUserRepository _userRepository;
        private readonly Random _random = new();

        private readonly string[] _adjectives =
        {
            "Smart", "Fast", "Brave", "Clever", "Cool", "Happy", "Mighty", "Swift",
            "Lucky", "Fierce", "Wild", "Calm", "Bold", "Bright", "Sneaky", "Rapid",
            "Epic", "Crazy", "Noble", "Fearless", "Mysterious", "Powerful", "Silent",
            "Funny", "Witty", "Gentle", "Loyal", "Strong", "Quick", "Sharp",
            "Daring", "Charming", "Jolly", "Cheerful", "Energetic", "Awesome",
            "Legendary", "Brilliant", "Clever", "Fearless", "Adventurous", "Cosmic",
            "Frosty", "Stormy", "Sunny", "Shadowy", "Mystic", "Royal", "Tiny",
            "Giant", "Sneaky", "Speedy", "Bouncy", "Chill", "Savage", "Mighty",
            "Thunder", "Fluffy", "Grumpy", "Sleepy", "Hungry", "Curious", "Crafty",
            "Lively", "Spooky", "Lucky", "Zany", "Fantastic", "Magical", "Powerful"
        };
        
        private readonly string[] _nouns =
        {
            "Owl", "Fox", "Tiger", "Panda", "Wolf", "Bear", "Lion", "Hawk",
            "Eagle", "Falcon", "Dragon", "Phoenix", "Raven", "Shark", "Whale",
            "Dolphin", "Cobra", "Viper", "Panther", "Leopard", "Jaguar", "Cheetah",
            "Rabbit", "Bunny", "Koala", "Panda", "Monkey", "Gorilla", "Badger",
            "Otter", "Beaver", "Deer", "Moose", "Elk", "Fox", "Cat", "Dog",
            "Puppy", "Kitten", "Hamster", "Penguin", "Turtle", "Frog", "Gecko",
            "Lizard", "Dragon", "Griffin", "Unicorn", "Wizard", "Knight", "Ninja",
            "Pirate", "Robot", "Rocket", "Comet", "Meteor", "Star", "Moon",
            "Shadow", "Ghost", "Goblin", "Golem", "Monster", "Hero", "Legend",
            "Warrior", "Ranger", "Hunter", "Nomad", "Wizard", "Captain", "Adventurer"
        };

        public WordUsernameGenerator(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<string> GenerateRandomAsync(CancellationToken ct)
        {
            var adjective = _adjectives[_random.Next(_adjectives.Length)];
            var noun = _nouns[_random.Next(_nouns.Length)];

            var baseName = $"{adjective}{noun}";

            return await MakeUniqueAsync(baseName, ct);
        }

        private async Task<string> MakeUniqueAsync(string baseName, CancellationToken ct)
        {
            var highestSuffix = await _userRepository.GetFirstAvailableUsernameSuffixAsync(baseName, ct);

            if (highestSuffix == null)
            {
                return baseName;
            }

            var nextSuffix = highestSuffix.Value;

            return $"{baseName}{nextSuffix}";
        }
    }
}
