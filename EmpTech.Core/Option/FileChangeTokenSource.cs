using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;

namespace EmpTech.Core.Option;

public class FileChangeTokenSource<T>(string filePath) : IOptionsChangeTokenSource<T>
    where T : BaseOption<T>, new()
{
    public string Name => Options.DefaultName;
    public IChangeToken GetChangeToken() => new ConfigurationReloadToken(filePath);
}