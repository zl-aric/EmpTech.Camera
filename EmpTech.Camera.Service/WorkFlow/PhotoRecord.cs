using System.Collections.ObjectModel;

namespace EmpTech.Camera.Service.WorkFlow;

/// <summary>
/// 拍照时数据存储模型
/// </summary>
public class PhotoRecord
{
    private bool _hasSetMasterPhotoPath;
    
    /// <summary>
    /// 裁切图照片
    /// </summary>
    private Dictionary<string, List<PhotoItem>> _cropPhotos { get; } = [];

    public ReadOnlyDictionary<string, List<PhotoItem>> CropPhotos => new(_cropPhotos);

    /// <summary>
    /// 母片
    /// </summary>
    public string MasterPhotoPath { get; private set; } = "";

    public void AddCropPhoto(PhotoItem photoItem)
    {
        if (!_cropPhotos.TryGetValue(photoItem.PhotoType, out var value))
        {
            value = [];
            _cropPhotos[photoItem.PhotoType] = value;
        }

        value.Add(photoItem);
    }

    public void SetMasterPhotoPath(string path)
    {
        if (_hasSetMasterPhotoPath) return;
        MasterPhotoPath = path;
        _hasSetMasterPhotoPath = true;
    }
}