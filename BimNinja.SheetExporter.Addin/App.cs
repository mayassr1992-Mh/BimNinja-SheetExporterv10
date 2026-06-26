using System;
using Autodesk.Revit.UI;
using Autodesk.Revit.DB;
using BimNinja.Licensing;
using System.IO;

namespace BimNinja.SheetExporter
{
    public class App : IExternalApplication
    {
        private static LicenseManager _licenseManager;
        public static LicenseManager LicenseManager => _licenseManager;

        public Result OnStartup(UIControlledApplication application)
        {
            try
            {
                string appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                _licenseManager = new LicenseManager(Path.Combine(appData, "BIMNinja", "license.dat"));

                string tabName = "BIM Ninja";
                try { application.CreateRibbonTab(tabName); } catch { }

                RibbonPanel panel = application.CreateRibbonPanel(tabName, "General");

                PushButtonData buttonData = new PushButtonData(
                    "SheetExporter",
                    "Sheet Exporter",
                    typeof(SheetExportCommand).Assembly.Location,
                    typeof(SheetExportCommand).FullName)
                {
                    ToolTip = "Export sheets to PDF/DWG/DWF",
                    LongDescription = "Batch export sheets with custom naming",
                };

                panel.AddItem(buttonData);
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error", ex.Message);
                return Result.Failed;
            }
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }
    }
}
