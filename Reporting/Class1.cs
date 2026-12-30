using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace Reporting
{
    public class ReportMaker
    {

        public static void GeneratePdfReport(string reportName)
        {
            try
            {
                ReportDocument reportDocument = new ReportDocument();

                // تحميل التقرير من مجلد Reports
                string reportPath = Path.Combine(Directory.GetCurrentDirectory(), "Reports", reportName);
                reportDocument.Load(reportPath, OpenReportMethod.OpenReportByTempCopy);

                // حفظ التقرير PDF في wwwroot/reports
                string wwwRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "reports");
                if (!Directory.Exists(wwwRoot))
                    Directory.CreateDirectory(wwwRoot);

                string fileName = $"{Path.GetFileNameWithoutExtension(reportName)}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
                string fullPath = Path.Combine(wwwRoot, fileName);

                reportDocument.ExportToDisk(ExportFormatType.PortableDocFormat, fullPath);

                reportDocument.Close();
                reportDocument.Dispose();
            }
            catch (Exception ex)
            {
                throw new Exception("حدث خطأ أثناء إنشاء التقرير", ex);
            }

        }
    }
}
