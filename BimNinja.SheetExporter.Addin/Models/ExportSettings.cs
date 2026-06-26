namespace BimNinja.SheetExporter.Models
{
    public enum ExportFormat
    {
        PDF,
        DWG,
        DWF
    }

    public class ExportSettings
    {
        public ExportFormat Format { get; set; } = ExportFormat.PDF;
        public string OutputFolder { get; set; } = "";
        public string NamingPattern { get; set; } = "SheetNumber - SheetName";
        public bool CombineToSingleFile { get; set; } = false;
        public bool OpenFolderAfterExport { get; set; } = true;
        public bool HideCropBoundaries { get; set; } = true;
        public bool HideScopeBoxes { get; set; } = true;
    }
}
