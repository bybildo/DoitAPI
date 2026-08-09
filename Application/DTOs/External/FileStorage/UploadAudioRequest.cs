using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.External.FileStorage
{
    public class UploadAudioRequest<T>
    {
        public T Key { get; set; }
        public string Name { get; set; }
        public Stream File { get; set; }
    }
}
