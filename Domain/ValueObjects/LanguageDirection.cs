using Domain.Constants;
using Domain.Exceptions;

namespace Domain.ValueObjects
{
    public record LanguageDirection
    {
        public string FromLanguage { get; init; }
        public string ToLanguage { get; init; }

        public LanguageDirection(string fromLanguage, string toLanguage)
        {
            if (!SupportedLanguages.IsSupported(fromLanguage))
                throw new EntityCreationException(DomainErrors.LanguageNotSupported);

            if (!SupportedLanguages.IsSupported(toLanguage))
                throw new EntityCreationException(DomainErrors.LanguageNotSupported);

            FromLanguage = fromLanguage;
            ToLanguage = toLanguage;
        }
    }
}
