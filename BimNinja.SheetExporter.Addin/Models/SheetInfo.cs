using Autodesk.Revit.DB;
using System.Linq;

namespace BimNinja.SheetExporter.Models
{
    public class SheetInfo
    {
        public ElementId Id { get; set; }
        public string SheetNumber { get; set; }
        public string SheetName { get; set; }
        public bool IsSelected { get; set; } = true;
        public string Revision { get; set; }
        public string DrawnBy { get; set; }

        public static SheetInfo FromViewSheet(ViewSheet sheet)
        {
            var info = new SheetInfo
            {
                Id = sheet.Id,
                SheetNumber = sheet.SheetNumber,
                SheetName = sheet.Name
            };
            try
            {
                var p = sheet.GetParameters("Drawn By")?.FirstOrDefault();
                info.DrawnBy = p?.AsString() ?? "";
            }
            catch { }
            try
            {
                var p = sheet.GetParameters("Current Revision")?.FirstOrDefault();
                info.Revision = p?.AsString() ?? "";
            }
            catch { }
            return info;
        }
    }
}
