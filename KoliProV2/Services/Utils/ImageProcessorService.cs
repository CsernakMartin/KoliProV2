using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats.Jpeg;
using System.IO;

namespace KoliProV2.Services
{
    public class ImageProcessorService : IImageProcessorService
    {
        public async Task<byte[]> ProcessAvatarAsync(string filePath)
        {
            return await Task.Run(() =>
            {
                using var image = Image.Load(filePath);
                image.Mutate(x => x.Resize(new ResizeOptions
                {
                    Size = new Size(400, 400),
                    Mode = ResizeMode.Max
                }));

                using var ms = new MemoryStream();
                image.SaveAsJpeg(ms, new JpegEncoder { Quality = 75 });
                return ms.ToArray();
            });
        }
    }
}
