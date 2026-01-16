using System.Collections.Generic;
using System.Threading.Tasks;
using UniversalFirmwareHub.Core.Models;

namespace UniversalFirmwareHub.Core.Interfaces
{
    public interface IFirmwareService
    {
        Task<List<Firmware>> GetFirmwaresAsync(string deviceIdentifier);
    }
}
