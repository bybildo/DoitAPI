namespace Domain.Constants
{
    public static class SupportedLanguages
    {
        private static readonly HashSet<string> _supportedCodes = new(StringComparer.OrdinalIgnoreCase)
        {
            "en", "uk", "pl", "ja", "fr", "de", "es", "it"
        };

        public static List<string> GetSupportedCodes() => _supportedCodes.ToList();

        public static bool IsSupported(string? code) =>
            code != null && _supportedCodes.Contains(code);
    }
}
