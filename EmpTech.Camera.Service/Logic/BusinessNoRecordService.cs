using EmpTech.Camera.Data;
using EmpTech.Camera.Data.Entities;
using EmpTech.Camera.Service.Lifetime;
using Microsoft.EntityFrameworkCore;

namespace EmpTech.Camera.Service.Logic;

public class BusinessNoRecordService(IDbContextFactory<EmpTechDbContext> contextFactory) : ITransientService
{
    /// <summary>
    /// 获取最新的序列号
    /// </summary>
    /// <param name="key">应该是日期格式</param>
    /// <returns></returns>
    public async Task<int> GetNewNoAsync(string key)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        var index = 1;

        var record = await context.BusinessNoRecords.FirstOrDefaultAsync(r => r.Key == key);
        if (record == null)
        {
            var item = new BusinessNoRecord()
            {
                Key = key,
                Value = index,
                CreateTime = DateTime.Now
            };
            await context.BusinessNoRecords.AddAsync(item);
        }
        else
        {
            index = record.Value + 1;
            record.Value++;
        }

        await context.SaveChangesAsync();
        return index;
    }
}