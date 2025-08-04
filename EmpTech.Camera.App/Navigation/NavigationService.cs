namespace EmpTech.Camera.App.Navigation;

// NavigationService.cs
public class NavigationService : INavigationService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly Stack<ViewModelBase> _backStack = new();
    
    public ViewModelBase? CurrentViewModel { get; private set; }
    public event EventHandler<NavigationEventArgs>? Navigated;
    
    public NavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }
    
    public void NavigateTo<TViewModel>() where TViewModel : ViewModelBase 
        => NavigateTo<TViewModel>(null);
    
    public void NavigateTo<TViewModel>(object? parameter) where TViewModel : ViewModelBase
    {
        var previousVm = CurrentViewModel;
        var nextVm = _serviceProvider.GetRequiredService<TViewModel>();
        
        _backStack.Push(nextVm); // 压入返回栈
        CurrentViewModel = nextVm;
        
        OnNavigated(previousVm, nextVm, parameter);
    }
    
    public bool GoBack()
    {
        if (_backStack.Count <= 1) 
            return false;
        
        var previousVm = _backStack.Pop(); // 移除当前页
        var nextVm = _backStack.Peek();   // 获取上一页
        
        CurrentViewModel = nextVm;
        OnNavigated(previousVm, nextVm, null);
        
        return true;
    }
    
    protected virtual void OnNavigated(ViewModelBase? from, ViewModelBase? to, object? parameter)
        => Navigated?.Invoke(this, new NavigationEventArgs(from, to, parameter));
}