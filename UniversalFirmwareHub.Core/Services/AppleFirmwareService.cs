using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UniversalFirmwareHub.Core.Interfaces;
using UniversalFirmwareHub.Core.Models;

namespace UniversalFirmwareHub.Core.Services
{
    public class AppleFirmwareService : IFirmwareService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://api.ipsw.me/v4";

        public AppleFirmwareService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<List<Firmware>> GetFirmwaresAsync(string deviceIdentifier)
        {
            try
            {
                var response = await _httpClient.GetStringAsync($"{BaseUrl}/device/{deviceIdentifier}?type=ipsw");
                var deviceData = JsonConvert.DeserializeObject<IpswDeviceResponse>(response);

                if (deviceData?.Firmwares == null)
                    return new List<Firmware>();

                return deviceData.Firmwares
                    .Where(f => f.Signed)
                    .Select(f => new Firmware
                    {
                        Version = f.Version,
                        BuildId = f.BuildId,
                        ReleaseDate = f.ReleaseDate,
                        Url = f.Url,
                        Sha1sum = f.Sha1sum,
                        Md5sum = f.Md5sum,
                        Size = f.FileSize,
                        Signed = f.Signed,
                        Filename = System.IO.Path.GetFileName(new Uri(f.Url).LocalPath)
                    })
                    .ToList();
            }
            catch (Exception)
            {
                // Log error
                return new List<Firmware>();
            }
        }

        private class IpswDeviceResponse
        {
            [JsonProperty("name")]
            public string Name { get; set; }

            [JsonProperty("identifier")]
            public string Identifier { get; set; }

            [JsonProperty("firmwares")]
            public List<IpswFirmware> Firmwares { get; set; }
        }

        private class IpswFirmware
        {
            [JsonProperty("identifier")]
            public string Identifier { get; set; }

            [JsonProperty("version")]
            public string Version { get; set; }

            [JsonProperty("buildid")]
            public string BuildId { get; set; }

            [JsonProperty("sha1sum")]
            public string Sha1sum { get; set; }

            [JsonProperty("md5sum")]
            public string Md5sum { get; set; }

            [JsonProperty("filesize")]
            public long FileSize { get; set; }

            [JsonProperty("url")]
            public string Url { get; set; }

            [JsonProperty("releasedate")]
            public DateTime ReleaseDate { get; set; }

            [JsonProperty("uploaddate")]
            public DateTime UploadDate { get; set; }

            [JsonProperty("signed")]
            public bool Signed { get; set; }
        }
    }
}
