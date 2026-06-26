using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;

namespace BimNinja.SheetExporter.Commands
{
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class SheetExportCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                var license = App.LicenseManager;
                if (!license.IsValid())
                {
                    var dlg = new UI.TrialLicenseWindow(license);
                    dlg.ShowDialog();
                    if (!license.IsValid())
                    {
                        TaskDialog.Show("BIM Ninja", "License required.");
                        return Result.Cancelled;
                    }
                }

                var doc = commandData.Application.ActiveUIDocument.Document;
                var window = new UI.SheetExporterWindow(doc);
                window.ShowDialog();
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }
    }
}
