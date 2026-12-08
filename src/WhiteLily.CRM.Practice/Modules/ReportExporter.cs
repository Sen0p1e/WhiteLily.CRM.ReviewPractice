using System;
namespace WhiteLily.CRM.Modules
{
    // ПЗ №1, Вариант 6: Template Method (6 классов)
    public class ReportData { public string Title { get; set; } public string Body { get; set; } }
    public class ExportResult { public bool Success { get; set; } public string Path { get; set; } }
    public abstract class base_exporter
    {
        public ExportResult export_report(ReportData data) { Prepare(data); string fmt = FormatBody(data); return Save(fmt); }
        protected virtual void Prepare(ReportData data) { }
        protected abstract string FormatBody(ReportData data);
        protected abstract ExportResult Save(string formatted);
    }
    public class PdfReportExporter : base_exporter { protected override string FormatBody(ReportData d) => "[PDF]" + d.Body; protected override ExportResult Save(string f) => new ExportResult { Success = true, Path = "out.pdf" }; }
    public class CsvReportExporter : base_exporter { protected override string FormatBody(ReportData d) => d.Title + ";" + d.Body; protected override ExportResult Save(string f) => new ExportResult { Success = true, Path = "out.csv" }; }
    public class HtmlReportExporter : base_exporter { protected override string FormatBody(ReportData d) => "<h1>" + d.Title + "</h1>"; protected override ExportResult Save(string f) => new ExportResult { Success = true, Path = "out.html" }; }
}
