using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KoliProV2.Services
{
    public interface IImageProcessorService
    {
        Task<byte[]> ProcessAvatarAsync(string filePath);
    }
}
