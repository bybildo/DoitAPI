namespace Application.Utils
{
    public static class AzureSpeechUtils
    {
        private static readonly Dictionary<string, (string LanguageCode, string VoiceName)> _voiceMap = new(StringComparer.OrdinalIgnoreCase)
        {
            { "en", ("en-US", "en-US-GuyNeural") },
            { "uk", ("uk-UA", "uk-UA-OstapNeural") },  
            { "pl", ("pl-PL", "pl-PL-MarekNeural") },   
            { "ja", ("ja-JP", "ja-JP-KeitaNeural") },   
            { "fr", ("fr-FR", "fr-FR-HenriNeural") },     
            { "de", ("de-DE", "de-DE-ConradNeural") },  
            { "es", ("es-ES", "es-ES-AlvaroNeural") },   
            { "it", ("it-IT", "it-IT-DiegoNeural") }      
        };

        public static (string LanguageCode, string VoiceName) GetVoiceDetails(string shortCode)
        {
            if (string.IsNullOrWhiteSpace(shortCode))
            {
                return GetFallbackVoice();
            }

            if (_voiceMap.TryGetValue(shortCode, out var details))
            {
                return details;
            }

            return GetFallbackVoice();
        }

        private static (string LanguageCode, string VoiceName) GetFallbackVoice()
        {
            return ("en-US", "en-US-RyanMultilingualNeural");
        }
    }
}
