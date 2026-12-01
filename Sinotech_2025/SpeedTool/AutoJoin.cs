using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace Sinotech_2025.SpeedTool
{
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    //[Transaction(TransactionMode.Automatic)]
    public class AutoJoin : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData,
                               ref string message,
                               ElementSet elements)
        {
            UIApplication uiapp = commandData.Application;
            UIDocument uidoc = uiapp.ActiveUIDocument;
            Document doc = uidoc.Document;
            var window = new AutoJoinWindow(doc.ActiveView.Name);
            new System.Windows.Interop.WindowInteropHelper(window).Owner = uiapp.MainWindowHandle;
            if (window.ShowDialog() == true)
                new AutoJoinOperation(doc).Execute(window.HostCategory, window.TargetCategories, window.Unjoin);
            return Result.Succeeded;
        }
    }
}
