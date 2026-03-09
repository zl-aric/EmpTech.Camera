using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using SixLabors.Fonts;
using SixLabors.ImageSharp.Drawing.Processing;

namespace EmpTech.PhotoStore.Implementations.XD
{
    /// <summary>
    /// 图像处理帮助类（兼容旧逻辑）
    /// </summary>
    public static class ImageHelper
    {
        /// <summary>
        /// 创建带水印的照片（兼容旧逻辑）
        /// </summary>
        public static void BuildWatermark(
            Image<Rgba32> imgPhoto,
            Image<Rgba32> imgWatermark,
            string rMarkText,
            string rDstImgPath,
            float alpha = 0.6f)
        {
            using var output = imgPhoto.Clone(ctx =>
            {
                // 1. 绘制原图（已在Clone中）

                // 2. 绘制文字水印（如果提供）
                if (!string.IsNullOrEmpty(rMarkText))
                {
                    DrawTextWatermark(ctx, rMarkText, imgPhoto.Width, imgPhoto.Height);
                }

                // 3. 绘制图片水印
                DrawImageWatermark(ctx, imgWatermark, imgPhoto.Width, imgPhoto.Height, alpha);
            });

            // 保存结果
            output.Save(rDstImgPath);
        }

        /// <summary>
        /// 灰度转换（兼容旧逻辑）
        /// </summary>
        public static void ToGrey(Image<Rgba32> img1)
        {
            img1.Mutate(x => x.Grayscale());
        }

        /// <summary>
        /// 二值化，并将背景透明化（兼容旧逻辑）
        /// </summary>
        public static void Thresholding(Image<Rgba32> img1)
        {
            // 计算Otsu阈值
            int threshold = CalculateOtsuThreshold(img1);

            // 应用二值化和透明化
            img1.ProcessPixelRows(pixelAccessor =>
            {
                for (int y = 0; y < pixelAccessor.Height; y++)
                {
                    var row = pixelAccessor.GetRowSpan(y);
                    for (int x = 0; x < row.Length; x++)
                    {
                        ref var pixel = ref row[x];
                        // 计算灰度值
                        byte gray = (byte)(0.299f * pixel.R + 0.587f * pixel.G + 0.114f * pixel.B);

                        if (gray > threshold)
                        {
                            // 前景色：红色
                            pixel = new Rgba32(255, 0, 0, 255);
                        }
                        else
                        {
                            // 背景色：白色透明
                            pixel = new Rgba32(255, 255, 255, 0);
                        }
                    }
                }
            });
        }

        /// <summary>
        /// 生成对比图（兼容旧逻辑）
        /// </summary>
        public static bool GetCompImg(string srcImg, string imgStr, string errImgFile, string compImgFile)
        {
            // base64转Bitmap
            byte[] imgByte = Convert.FromBase64String(imgStr);
            using var msImg = new MemoryStream(imgByte);
            using var errImg = Image.Load<Rgba32>(msImg);

            // 保存错误标记图
            errImg.Save(errImgFile);

            // 处理图像
            using var processedImg = errImg.Clone();
            ToGrey(processedImg);
            Thresholding(processedImg);

            // 加载原图
            using var bkImg = Image.Load<Rgba32>(srcImg);

            // 合成图像
            using var composite = bkImg.Clone(ctx =>
            {
                // 创建半透明的水印
                using var semiTransparent = processedImg.Clone();
                semiTransparent.Mutate(x => x.Opacity(0.4f));

                // 绘制到右上角
                ctx.DrawImage(semiTransparent, new Point(
                        bkImg.Width - processedImg.Width,
                        0),
                    1f);
            });

            composite.Save(compImgFile);
            return true;
        }

        #region 私有辅助方法

        /// <summary>
        /// 绘制文字水印（带阴影效果）- 更健壮的版本
        /// </summary>
        private static void DrawTextWatermark(IImageProcessingContext ctx, string text, int width, int height)
        {
            try
            {
                // 获取系统字体，按优先级尝试
                FontFamily family = SystemFonts.Families.First();
                string[] fontNames = ["Arial", "Microsoft YaHei", "SimSun", "宋体", "Segoe UI", "Tahoma"];

                foreach (var fontName in fontNames)
                {
                    if (SystemFonts.TryGet(fontName, out family))
                    {
                        break;
                    }
                }

                // 计算合适的字体大小
                float fontSize = 16;
                for (int size = 16; size >= 4; size -= 2)
                {
                    var font = family.CreateFont(size, FontStyle.Bold);
                    var sizeF = TextMeasurer.MeasureSize(text, new TextOptions(font));
                    if (sizeF.Width < width * 0.8)
                    {
                        fontSize = size;
                        break;
                    }
                }

                var finalFont = family.CreateFont(fontSize, FontStyle.Bold);

                // 计算位置（底部向上5%）
                var textSize = TextMeasurer.MeasureSize(text, new TextOptions(finalFont));
                float yPos = height - (height * 0.05f) - textSize.Height / 2;
                float xPos = width / 2;

                // 创建文本选项
                var textOptions = new RichTextOptions(finalFont)
                {
                    Origin = new PointF(xPos, yPos),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };

                // 绘制阴影（右下偏移1像素）
                var shadowOptions = new RichTextOptions(finalFont)
                {
                    Origin = new PointF(xPos + 1, yPos + 1),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };

                // 绘制阴影（60%透明度黑色）
                ctx.DrawText(shadowOptions, text, Color.FromRgba(0, 0, 0, 153));

                // 绘制文字（60%透明度白色）
                ctx.DrawText(textOptions, text, Color.FromRgba(255, 255, 255, 153));
            }
            catch (Exception ex)
            {
                // 如果文字水印失败，至少不影响图片处理
                Console.WriteLine($"文字水印绘制失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 绘制图片水印
        /// </summary>
        private static void DrawImageWatermark(IImageProcessingContext ctx, Image<Rgba32> watermark,
            int photoWidth, int photoHeight, float alpha)
        {
            // 计算水印大小
            int markWidth, markHeight;

            if (photoWidth <= watermark.Width)
            {
                markWidth = photoWidth;
                markHeight = (markWidth * watermark.Height) / watermark.Width;
            }
            else if (photoHeight <= watermark.Height)
            {
                markHeight = photoHeight;
                markWidth = (markHeight * watermark.Width) / watermark.Height;
            }
            else
            {
                markWidth = watermark.Width;
                markHeight = watermark.Height;
            }

            // 位置（右上角）
            int xPos = photoWidth - markWidth;
            int yPos = 0;

            // 调整水印大小并设置透明度
            using var resized = watermark.Clone();
            resized.Mutate(x => x.Resize(markWidth, markHeight));

            ctx.DrawImage(resized, new Point(xPos, yPos), alpha);
        }

        /// <summary>
        /// 计算Otsu阈值
        /// </summary>
        private static int CalculateOtsuThreshold(Image<Rgba32> image)
        {
            int[] histogram = new int[256];
            int totalPixels = image.Width * image.Height;

            // 计算直方图
            image.ProcessPixelRows(pixelAccessor =>
            {
                for (int y = 0; y < pixelAccessor.Height; y++)
                {
                    var row = pixelAccessor.GetRowSpan(y);
                    for (int x = 0; x < row.Length; x++)
                    {
                        ref var pixel = ref row[x];
                        byte gray = (byte)(0.299f * pixel.R + 0.587f * pixel.G + 0.114f * pixel.B);
                        histogram[gray]++;
                    }
                }
            });

            // Otsu算法
            double maxVariance = 0;
            int threshold = 0;
            int totalSum = 0;

            for (int i = 0; i < 256; i++)
                totalSum += i * histogram[i];

            int sumBackground = 0;
            int weightBackground = 0;
            int weightForeground = totalPixels;

            for (int t = 0; t < 256; t++)
            {
                weightBackground += histogram[t];
                if (weightBackground == 0) continue;

                weightForeground -= histogram[t];
                if (weightForeground == 0) break;

                sumBackground += t * histogram[t];
                double meanBackground = (double)sumBackground / weightBackground;
                double meanForeground = (double)(totalSum - sumBackground) / weightForeground;

                double variance = weightBackground * weightForeground *
                                  Math.Pow(meanBackground - meanForeground, 2);

                if (variance > maxVariance)
                {
                    maxVariance = variance;
                    threshold = t;
                }
            }

            return threshold;
        }

        #endregion
    }
}