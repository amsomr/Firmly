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
    public class XiaomiFirmwareService
    {
        private readonly HttpClient _httpClient;
        private const string JsonUrl = "https://raw.githubusercontent.com/XiaomiFirmwareUpdater/miui-updates-tracker/master/data/latest.json";
        private List<XiaomiFirmwareRaw>? _cachedFirmwares;

        public XiaomiFirmwareService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<List<Firmware>> SearchFirmwaresAsync(string deviceName)
        {
            if (_cachedFirmwares == null)
            {
                await RefreshCacheAsync();
            }

            if (_cachedFirmwares == null) return new List<Firmware>();

            return _cachedFirmwares
                .Where(f => f.Device.Contains(deviceName, StringComparison.OrdinalIgnoreCase))
                .Select(f => new Firmware
                {
                    Version = f.Version,
                    BuildId = f.Version, // Xiaomi uses version as build often, or we need to parse it
                    ReleaseDate = DateTime.TryParse(f.Date, out var date) ? date : DateTime.MinValue,
                    Url = f.Link,
                    Sha1sum = "", // Not always available in this JSON
                    Md5sum = "",
                    Size = long.TryParse(f.Size, out var size) ? size : 0, // Size might be string "3.5 GB" or bytes
                    Signed = true, // Usually if it's there it's valid, but no strict signed field in simplified view
                    Filename = f.Filename
                })
                .ToList();
        }

        public async Task RefreshCacheAsync()
        {
            try
            {
                var response = await _httpClient.GetStringAsync(JsonUrl);
                _cachedFirmwares = JsonConvert.DeserializeObject<List<XiaomiFirmwareRaw>>(response);
            }
            catch (Exception)
            {
                _cachedFirmwares = new List<XiaomiFirmwareRaw>();
            }
        }

        private class XiaomiFirmwareRaw
        {
            [JsonProperty("device")]
            public string Device { get; set; } = "";

            [JsonProperty("version")]
            public string Version { get; set; } = "";

            [JsonProperty("date")]
            public string Date { get; set; } = "";

            [JsonProperty("link")]
            public string Link { get; set; } = "";

            [JsonProperty("filename")]
            public string Filename { get; set; } = "";
            
            [JsonProperty("size")]
            public string Size { get; set; } = "";
            
            [JsonProperty("region")]
            public string Region { get; set; } = "";
        }
    }
}
