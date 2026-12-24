using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;

namespace NT106_GROUP10
{
    public static class ChatImageCompressor
    {
        private const int MaxDimension = 1280;
        private const long JpegQuality = 75L;

        /// <summary>
        /// Nén ảnh từ đường dẫn gốc và trả về đường dẫn file JPEG tạm sau khi nén.
        /// </summary>
        public static string CompressToTempJpeg(string inputPath)
        {
            if (string.IsNullOrWhiteSpace(inputPath) || !File.Exists(inputPath))
                throw new FileNotFoundException("Không tìm thấy file ảnh.", inputPath);

            string tempPath = Path.Combine(
                Path.GetTempPath(),
                $"chat_img_{Guid.NewGuid():N}.jpg");

            using (var source = Image.FromFile(inputPath))
            {
                FixExifOrientation(source);

                int newWidth = source.Width;
                int newHeight = source.Height;

                if (source.Width > MaxDimension || source.Height > MaxDimension)
                {
                    double ratio = Math.Min(
                        (double)MaxDimension / source.Width,
                        (double)MaxDimension / source.Height);

                    newWidth = Math.Max(1, (int)Math.Round(source.Width * ratio));
                    newHeight = Math.Max(1, (int)Math.Round(source.Height * ratio));
                }

                using (var resized = new Bitmap(newWidth, newHeight))
                {
                    using (var g = Graphics.FromImage(resized))
                    {
                        g.Clear(Color.White); // Tránh nền đen khi chuyển từ PNG trong suốt sang JPEG
                        g.CompositingQuality = CompositingQuality.HighQuality;
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.SmoothingMode = SmoothingMode.HighQuality;
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality;

                        g.DrawImage(source, 0, 0, newWidth, newHeight);
                    }

                    ImageCodecInfo jpgEncoder = ImageCodecInfo
                        .GetImageEncoders()
                        .FirstOrDefault(c => c.FormatID == ImageFormat.Jpeg.Guid);

                    if (jpgEncoder == null)
                    {
                        resized.Save(tempPath, ImageFormat.Jpeg);
                    }
                    else
                    {
                        using (var encoderParams = new EncoderParameters(1))
                        {
                            encoderParams.Param[0] = new EncoderParameter(Encoder.Quality, JpegQuality);
                            resized.Save(tempPath, jpgEncoder, encoderParams);
                        }
                    }
                }
            }

            return tempPath;
        }

        private static void FixExifOrientation(Image img)
        {
            const int orientationId = 0x0112;
            if (!img.PropertyIdList.Contains(orientationId))
                return;

            var prop = img.GetPropertyItem(orientationId);
            int val = BitConverter.ToUInt16(prop.Value, 0);

            RotateFlipType rotate = RotateFlipType.RotateNoneFlipNone;
            switch (val)
            {
                case 2: rotate = RotateFlipType.RotateNoneFlipX; break;
                case 3: rotate = RotateFlipType.Rotate180FlipNone; break;
                case 4: rotate = RotateFlipType.Rotate180FlipX; break;
                case 5: rotate = RotateFlipType.Rotate90FlipX; break;
                case 6: rotate = RotateFlipType.Rotate90FlipNone; break;
                case 7: rotate = RotateFlipType.Rotate270FlipX; break;
                case 8: rotate = RotateFlipType.Rotate270FlipNone; break;
            }

            if (rotate != RotateFlipType.RotateNoneFlipNone)
            {
                img.RotateFlip(rotate);
                img.RemovePropertyItem(orientationId);
            }
        }
    }
}