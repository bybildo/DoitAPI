namespace Domain.Entities
{
    public class CollocationAudio
    {
        public long Id { get; private set; }
        public long CollocationId { get; private set; }
        public Collocation Collocation { get; private set; } 

        public string SpeechLanguageCode { get; private set; } 
        public string VoiceName { get;  private set; } 
        public string Url { get;  private set; }

        private CollocationAudio() { }

        public CollocationAudio(long collocationId, string speechLanguageCode, string voiceName, string url)
        {
            CollocationId = collocationId;
            SpeechLanguageCode = speechLanguageCode;
            VoiceName = voiceName;
            Url = url;
        }
    }
}
