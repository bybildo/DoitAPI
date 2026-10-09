namespace Domain.Constants
{
    public static class DomainErrors
    {
        public const string EmptyUserId = "AddLesson.EmptyUserId";
        public const string UserDoesNotExist = "AddLesson.EmptyDoesNotExist";
        public const string TitleEmpty = "AddLesson.TitleEmpty";
        public const string TitleLengthOutOfRange = "AddLesson.TitleLengthOutOfRange";
        public const string DescriptionLengthOutOfRange = "AddLesson.DescriptionLengthOutOfRange";
        public const string TopicDoesNotExist = "AddLesson.TopicDoesNotExist";
        public const string LanguagesNotAllowedForTopic = "AddLesson.LanguagesNotAllowedForTopic";
        public const string LanguagesRequiredForLanguageTopic = "AddLesson.LanguagesRequiredForLanguageTopic";
        public const string LanguageNotSupported = "AddLesson.LanguageNotSupported";
        public const string EmptyCards = "AddLesson.EmptyCards";
        public const string MaxCardsCountExceeded = "AddLesson.MaxCardsCountExceeded";
        public const string PasswordRequired = "AddLesson.PasswordRequired";
        public const string LessonDoesNotExist = "Lesson.LessonDoesNotExist";
        public const string CardDoesNotExist = "Card.CardDoesNotExist";
        public const string MaxTagCount = "Card.MaxTagCount";
        public const string DuplicatedLesson = "AddLesson.DuplicatedLesson";
        public const string UserNameNotValid = "User.UserNameNotValid";
        public const string UserAlreadyExists = "User.UserAlreadyExists";
        public const string PermisionDenied = "Access.PermisionDenied";
        public const string CollectionDoesNotExist = "Collection.DoesNotExist";
        public const string CopyPrivacyExeption = "Access.CopyPrivacyExeption";
    }
}
