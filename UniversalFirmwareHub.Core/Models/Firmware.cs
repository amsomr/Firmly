using System;

namespace UniversalFirmwareHub.Core.Models
{
    public class Firmware
    {
        public string Version { get; set; } = string.Empty;
        public string BuildId { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }
        public string Url { get; set; } = string.Empty;
        public string Sha1sum { get; set; } = string.Empty;
        public string Md5sum { get; set; } = string.Empty;
        public long Size { get; set; }
        public bool Signed { get; set; }
        public string Filename { get; set; } = string.Empty;
    }
}
