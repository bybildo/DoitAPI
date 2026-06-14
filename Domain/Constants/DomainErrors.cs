namespace Domain.Constants
{
    public static class DomainErrors
    {
        public const string EmptyUserId = "AddLesson.EmptyUserId";
        public const string TitleLengthOutOfRange = "AddLesson.TitleLengthOutOfRange";
        public const string DescriptionLengthOutOfRange = "AddLesson.DescriptionLengthOutOfRange";
        public const string EmptyTopic = "AddLesson.EmptyTopic";
        public const string LanguagesNotAllowedForTopic = "AddLesson.LanguagesNotAllowedForTopic";
        public const string LanguagesRequiredForLanguageTopic = "AddLesson.LanguagesRequiredForLanguageTopic";
        public const string EmptyCards = "AddLesson.EmptyCards";
        public const string MaxCardsCountExceeded = "AddLesson.MaxCardsCountExceeded";
    }
}
