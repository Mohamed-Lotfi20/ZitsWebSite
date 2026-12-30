using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using OfficeOpenXml;
using ClosedXML.Excel;

namespace ReportsBusiness
{
    public class ReportService
    {
        private static string path = AppDomain.CurrentDomain.BaseDirectory + "/Reports/";
        public static string GeneratePdfReport(string reportName, string Query, string CS, Dictionary<string, object> ExpectedParams = null)
        {
            try
            {
                ReportDocument reportDocument = new ReportDocument();
                reportDocument.Load(path + reportName);
                if (!String.IsNullOrEmpty(Query))
                {

                    DataTable DTReport = GetDataTable(Query, CS);
                    //handel errors of numbers
                    for (int i = 0; i < DTReport.Rows.Count; i++)
                    {
                        for (int j = 0; j < DTReport.Columns.Count; j++)
                        {
                            decimal num = 0;
                            DTReport.Columns[j].ReadOnly = false;
                            if (decimal.TryParse(DTReport.Rows[i][j].ToString(), out num) == true)
                            {
                                if (num % 1 == 0)
                                {
                                    int newNum = (int)num;
                                    DTReport.Rows[i][j] = newNum.ToString();

                                }
                                else
                                {
                                    DTReport.Rows[i][j] = num.ToString();
                                }
                            }
                        }
                    }
                    reportDocument.SetDataSource(DTReport);
                }
                if (ExpectedParams != null)
                    foreach (var pr in ExpectedParams)
                    {
                        try
                        {
                            reportDocument.SetParameterValue(pr.Key, pr.Value);
                        }
                        catch { }
                    }

                // لحد كده المفروض التقرير جهز 
                var stream = reportDocument.ExportToStream(ExportFormatType.PortableDocFormat);
                var halfPath = "/Reports/PDFReports/" + Guid.NewGuid() + ".pdf";
                string outpath = AppDomain.CurrentDomain.BaseDirectory + halfPath;
                using (FileStream fstream = new FileStream(outpath, FileMode.Create))
                {
                    stream.CopyTo(fstream);
                }



                reportDocument.Close();
                reportDocument.Dispose();
                return halfPath;
            }
            catch (Exception ex)
            {
                throw new Exception("حدث خطأ أثناء إنشاء التقرير", ex);
            }

        }

        public static string GenerateExcel(DataTable dt, string fileNameWithoutExtension, bool isArabic, Dictionary<string, string> columnTitles = null)
        {
            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Reports", "ExcelReports");
            Directory.CreateDirectory(folderPath);

            string fileName = fileNameWithoutExtension + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";
            string fullPath = Path.Combine(folderPath, fileName);

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Data");
                worksheet.RightToLeft = isArabic;

                // ✅ تحميل الجدول
                worksheet.Cell(1, 1).InsertTable(dt, "ReportTable", true);

                // ✅ تعديل أسماء الأعمدة لو في ترجمة
                if (columnTitles != null)
                {
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        string colName = dt.Columns[i].ColumnName;
                        if (columnTitles.ContainsKey(colName))
                        {
                            worksheet.Cell(1, i + 1).Value = columnTitles[colName];
                        }
                    }
                }

                worksheet.Columns().AdjustToContents();
                worksheet.Tables.First().Theme = XLTableTheme.TableStyleMedium9;

                workbook.SaveAs(fullPath);
            }

            return "/Reports/ExcelReports/" + fileName;
        }


        #region ado.net prepare ds
        public static DataTable GetDataTable(String Query, string cs)
        {
            var sqlcon = new SqlConnection(cs);
            Open(sqlcon);
            SqlCommand command = new SqlCommand(Query, sqlcon);
            DataTable dt = new DataTable();
            SqlDataReader sdr = command.ExecuteReader();
            dt.Load(sdr);
            Close(sqlcon);
            return dt;
        }
        public static void Open(SqlConnection con)
        {
            if (con.State == ConnectionState.Closed)
                con.Open();
        }

        public static void Close(SqlConnection con)
        {
            if (con.State == ConnectionState.Open)
                con.Close();
        }
       
        #endregion

    }
}
