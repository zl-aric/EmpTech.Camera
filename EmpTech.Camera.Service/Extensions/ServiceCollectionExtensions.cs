using EmpTech.Camera.Service.IDCard;
using EmpTech.Camera.Service.Lifetime;
using EmpTech.Camera.Service.OCR;
using EmpTech.Camera.Service.PhotoCapture;
using EmpTech.Camera.Service.Printer.A4;
using EmpTech.Camera.Service.Printer.EntrySlip;
using EmpTech.Camera.Service.Printer.Photo;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.Service.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddServiceModule(this IServiceCollection collection)
        {
            collection.Scan(scan => scan
                    .FromAssembliesOf(typeof(ServiceCollectionExtensions))
                    .AddClasses(classes => classes.AssignableTo<ISingletonService>()).AsSelf().WithSingletonLifetime()
                    .AddClasses(classes => classes.AssignableTo<ITransientService>()).AsSelf().WithTransientLifetime()
                    .AddClasses(classes => classes.AssignableTo<IScopedService>()).AsSelf().WithScopedLifetime());
            collection.AddIdCardReader();
            collection.AddPhotoCapture();
            collection.AddOCRReader();
            collection.AddEntrySlipPrinter();
            collection.AddPhotoPrinter();
            collection.AddA4Printer();
        }
    }
}
