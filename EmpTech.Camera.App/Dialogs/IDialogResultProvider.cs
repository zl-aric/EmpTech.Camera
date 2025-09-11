using System.Threading.Tasks;

namespace EmpTech.Camera.App.Dialogs;

public interface IDialogResultProvider
{
    Task<DialogResult> Result { get; }
}