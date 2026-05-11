using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;

namespace EmpTech.QualityValidate.Bases;

public class PluginConstants
{
    public const string ManagerUploadFunc = "ManagerUploadFunc";
    public const string ConfirmPhotoFunc = "ConfirmPhoto";
    public const string QueryPhotoFunc = "QueryPhoto";
    public const string UploadPhotoFunc = "UploadPhoto";
    public const string ComparePhotoFunc = "ComparePhoto";
    public const string UploadHCInfoFunc = "UploadHCInfo";

    #region 插件名称常量

    public const string ChengDuPlugin = "ChengDuPlugin";
    public const string ChongQingPlugin = "ChongQingPlugin";
    public const string ChongQingNewPlugin = "ChongQingNewPlugin";
    public const string GuiLinPlugin = "GuiLinPlugin";
    public const string HNHZPlugin = "HNHZPlugin";
    public const string HuBeiPlugin = "HuBeiPlugin";
    public const string HuNanPlugin = "HuNanPlugin";
    public const string HuNanTempPlugin = "HuNanTempPlugin";
    public const string MockPlugin = "MockPlugin";
    public const string XDJiangXiPlugin = "XDJiangXiPlugin";
    public const string XDPlugin = "XDPlugin";
    public const string XDTokenPlugin = "XDTokenPlugin";

    #endregion


    public static string ConvertImageToJpegBase64(string sourceImagePath)
    {
        using var image = Image.Load(sourceImagePath);
        using var memoryStream = new MemoryStream();
        // 配置 JPEG 编码器
        var encoder = new JpegEncoder
        {
            Quality = 90,
            ColorType = JpegEncodingColor.YCbCrRatio420
        };
        image.Save(memoryStream, encoder);
        var byteImage = memoryStream.ToArray();
        var base64Image = Convert.ToBase64String(byteImage);
        return base64Image;
    }

    public static string ConvertImageToBase64(string imagePath)
    {
        var imageBytes = File.ReadAllBytes(imagePath);
        return Convert.ToBase64String(imageBytes);
    }
    
    public static void SaveBase64AsImage(string base64String, string outputPath)
    {
        var imageBytes = Convert.FromBase64String(base64String);
        // 将字节数组写入文件
        File.WriteAllBytes(outputPath, imageBytes);
    }
}