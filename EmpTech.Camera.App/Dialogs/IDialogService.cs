using System.Threading.Tasks;
using Avalonia.Controls;
using EmpTech.Camera.App.Dialogs.ViewModels;

namespace EmpTech.Camera.App.Dialogs;

public interface IDialogService
{
    Task<DialogResult> ShowDialogAsync<T>() where T : DialogModelBase;

    void SetOwner(Window window);
}