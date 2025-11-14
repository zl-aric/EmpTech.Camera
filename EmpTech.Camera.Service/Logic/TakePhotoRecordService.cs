using EmpTech.Camera.Data;
using EmpTech.Camera.Data.Entities;
using EmpTech.Camera.Service.Lifetime;
using Microsoft.EntityFrameworkCore;

namespace EmpTech.Camera.Service.Logic;

public class TakePhotoRecordService(IDbContextFactory<EmpTechDbContext> contextFactory) : ITransientService
{
    /// <summary>
    /// 新增一条拍照成功记录
    /// </summary>
    /// <param name="documentNo"></param>
    public async Task AddAsync(string documentNo)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        var item = new TakePhotoRecord()
        {
            DocumentNo = documentNo,
            CreateTime = DateTime.Now
        };
        await context.TakePhotoRecords.AddAsync(item);
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// 查询最近的拍照次数
    /// </summary>
    /// <param name="documentNo">证件号码</param>
    /// <param name="intervalTime">间隔时间（分）</param>
    /// <returns></returns>
    public async Task<int> GetLastRecordCountAsync(string documentNo, int intervalTime)
    {
        var startTime = DateTime.Now.AddMinutes(0 - intervalTime);
        await using var context = await contextFactory.CreateDbContextAsync();
        var count = await context.TakePhotoRecords.Where(r => r.DocumentNo == documentNo && r.CreateTime >= startTime)
            .CountAsync();
        return count;
    }
}