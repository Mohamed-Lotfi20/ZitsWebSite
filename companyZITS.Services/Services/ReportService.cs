using ClosedXML.Excel;
using Microsoft.Data.SqlClient;
using System.Data;

namespace companyZITS.Services.Services
{
    public class ReportService
    {
        public enum GroupByType
        {
            Daily,
            Weekly,
            Monthly
        }

        #region ado.net prepare ds
        public static DataTable GetDataTable(string Query, string cs)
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

        //public static void GeneratePdfReport(string reportName)
        //{
        //    try
        //    {
        //        ReportDocument reportDocument = new ReportDocument();

        //        // تحميل التقرير من مجلد Reports
        //        string reportPath = Path.Combine(Directory.GetCurrentDirectory(), "Reports", reportName);
        //        reportDocument.Load(reportPath, OpenReportMethod.OpenReportByTempCopy);

        //        // حفظ التقرير PDF في wwwroot/reports
        //        string wwwRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "reports");
        //        if (!Directory.Exists(wwwRoot))
        //            Directory.CreateDirectory(wwwRoot);

        //        string fileName = $"{Path.GetFileNameWithoutExtension(reportName)}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
        //        string fullPath = Path.Combine(wwwRoot, fileName);

        //        reportDocument.ExportToDisk(ExportFormatType.PortableDocFormat, fullPath);

        //        reportDocument.Close();
        //        reportDocument.Dispose();
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("حدث خطأ أثناء إنشاء التقرير", ex);
        //    }

        //}

        public static string GenerateExcel(
            DataTable dt,
            string folderName,
            string fileNameWithoutExtension,
            bool isArabic,
            Dictionary<string, string>? columnTitles = null)
        {
            string folderPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "Reports",
                "ExcelReports",
                folderName);

            Directory.CreateDirectory(folderPath);

            string fileName = fileNameWithoutExtension + ".xlsx";
            string fullPath = Path.Combine(folderPath, fileName);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }

            using (var workbook = new ClosedXML.Excel.XLWorkbook())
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

                            if (isArabic)
                            {
                                worksheet.Column(i + 1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
                            }
                        }
                    }
                }
                worksheet.Columns().AdjustToContents();
                worksheet.Tables.First().Theme = ClosedXML.Excel.XLTableTheme.TableStyleMedium9;

                workbook.SaveAs(fullPath);
            }
            string relativePath = Path.Combine(
                "Reports",
                "ExcelReports",
                folderName,
                fileName
            ).Replace("\\", "/");

            return "/" + relativePath;
        }

        public string GenerateTopCustomersReport(int menuId, string langColumn, bool isArabic, string connectionString, DateTime? startDate, DateTime? endDate)
        {
            string query = $@"
            SELECT 
                U.FullName, 
                U.Mobile,
                UA.Address,
                G.{langColumn} AS Government,
                C.{langColumn} AS City,
                COUNT(MO.Id) AS TotalOrders,
                SUM(MO.OrderTotal) AS TotalAmount
            FROM 
                MenusOrders MO
                JOIN Users U ON MO.UserId = U.Id
                INNER JOIN UsersAddress UA ON MO.AddressId = UA.Id
                INNER JOIN Cities C ON C.Id = UA.CityId
                INNER JOIN Governments G ON G.Id = UA.GovernmentId
            WHERE 
                MO.IsCompleted = 1
                AND MO.MenuId = @MenuId
                AND (@StartDate IS NULL OR MO.OrderDate >= @StartDate)
                AND (@EndDate IS NULL OR MO.OrderDate < DATEADD(DAY, 1, @EndDate))
            GROUP BY 
                U.FullName, U.Mobile, UA.Address, G.{langColumn}, C.{langColumn}
            ORDER BY 
                TotalAmount DESC;
        ";

            using (var sqlcon = new SqlConnection(connectionString))
            {
                Open(sqlcon);
                using (var command = new SqlCommand(query, sqlcon))
                {
                    command.Parameters.AddWithValue("@MenuId", menuId);
                    command.Parameters.AddWithValue("@StartDate", (object?)startDate ?? DBNull.Value);
                    command.Parameters.AddWithValue("@EndDate", (object?)endDate ?? DBNull.Value);

                    DataTable dt = new DataTable();
                    using (var reader = command.ExecuteReader())
                    {
                        dt.Load(reader);
                    }

                    var columnTitles = isArabic
                        ? new Dictionary<string, string>
                        {
                            ["FullName"] = "اسم العميل",
                            ["Mobile"] = "رقم الهاتف",
                            ["Address"] = "العنوان",
                            ["Government"] = "المحافظة",
                            ["City"] = "المدينة",
                            ["TotalOrders"] = "عدد الطلبات",
                            ["TotalAmount"] = "إجمالي المبلغ"
                        }
                        : new Dictionary<string, string>
                        {
                            ["FullName"] = "Customer Name",
                            ["Mobile"] = "Mobile",
                            ["Address"] = "Address",
                            ["Government"] = "Governorate",
                            ["City"] = "City",
                            ["TotalOrders"] = "Orders Count",
                            ["TotalAmount"] = "Total Amount"
                        };


                    string folderName = $"Menu_{menuId}";
                    return GenerateExcel(dt, folderName, "Report", isArabic, columnTitles);
                }
            }
        }






        public string GenerateTotalSalesReport(int menuId, string langColumn, bool isArabic, string connectionString, DateTime? startDate, DateTime? endDate)
        {
            string query = @"
                SELECT
                COUNT(*) AS TotalOrders,
                SUM(OrderTotal) AS TotalSalesAmount
                FROM MenusOrders
                WHERE 
                MenuId = @MenuId
                AND IsCompleted = 1
                AND (@StartDate IS NULL OR OrderDate >= @StartDate)
                AND (@EndDate IS NULL OR OrderDate < DATEADD(DAY, 1, @EndDate));
                 ";

            using (var sqlcon = new SqlConnection(connectionString))
            {
                Open(sqlcon);

                using (var command = new SqlCommand(query, sqlcon))
                {
                    command.Parameters.AddWithValue("@MenuId", menuId);
                    command.Parameters.AddWithValue("@StartDate", (object?)startDate ?? DBNull.Value);
                    command.Parameters.AddWithValue("@EndDate", (object?)endDate ?? DBNull.Value);

                    DataTable dt = new DataTable();
                    using (var sdr = command.ExecuteReader())
                    {
                        dt.Load(sdr);
                    }

                    var columnTitles = isArabic
                        ? new Dictionary<string, string>
                        {
                            ["TotalOrders"] = "إجمالي عدد الطلبات",
                            ["TotalSalesAmount"] = "إجمالي القيمة المالية",
                        }
                        : new Dictionary<string, string>
                        {
                            ["TotalOrders"] = "Total Orders",
                            ["TotalSalesAmount"] = "Total Sales Amount",
                        };

                    string folderName = $"Menu_{menuId}";
                    return GenerateExcel(dt, folderName, "Report", isArabic, columnTitles);
                }
            }
        }

        public string GenerateOrdersGroupReport(int menuId, GroupByType groupBy, bool isArabic, string connectionString, DateTime? startDate, DateTime? endDate)
        {
            string dateFormat = groupBy switch
            {
                GroupByType.Daily => "CONVERT(date, OrderDate)",
                GroupByType.Weekly => "DATEPART(week, OrderDate)",
                GroupByType.Monthly => "FORMAT(OrderDate, 'yyyy-MM')",
                _ => "CONVERT(date, OrderDate)"
            };

            string labelColumn = groupBy switch
            {
                GroupByType.Daily => "CAST(CONVERT(date, OrderDate) AS VARCHAR)",
                GroupByType.Weekly => "'Week ' + CAST(DATEPART(week, OrderDate) AS VARCHAR)",
                GroupByType.Monthly => "FORMAT(OrderDate, 'yyyy-MM')",
                _ => "CAST(CONVERT(date, OrderDate) AS VARCHAR)"
            };

            string query = $@"
            SELECT 
                {labelColumn} AS Period,
                COUNT(*) AS TotalOrders,
                SUM(OrderTotal) AS TotalAmount
            FROM MenusOrders
            WHERE 
                MenuId = @MenuId
                AND IsCompleted = 1
                AND (@StartDate IS NULL OR OrderDate >= @StartDate)
                AND (@EndDate IS NULL OR OrderDate < DATEADD(DAY, 1, @EndDate))
            GROUP BY {dateFormat}
            ORDER BY {dateFormat}
             ";

            using (var sqlcon = new SqlConnection(connectionString))
            {
                Open(sqlcon);
                using (var command = new SqlCommand(query, sqlcon))
                {
                    command.Parameters.AddWithValue("@MenuId", menuId);
                    command.Parameters.AddWithValue("@StartDate", (object?)startDate ?? DBNull.Value);
                    command.Parameters.AddWithValue("@EndDate", (object?)endDate ?? DBNull.Value);

                    DataTable dt = new DataTable();
                    using (var reader = command.ExecuteReader())
                    {
                        dt.Load(reader);
                    }

                    var columnTitles = isArabic
                        ? new Dictionary<string, string>
                        {
                            ["Period"] = "الفترة",
                            ["TotalOrders"] = "عدد الطلبات",
                            ["TotalAmount"] = "إجمالي المبيعات"
                        }
                        : new Dictionary<string, string>
                        {
                            ["Period"] = "Period",
                            ["TotalOrders"] = "Total Orders",
                            ["TotalAmount"] = "Total Amount"
                        };

                    string folderName = $"Menu_{menuId}";
                    return GenerateExcel(dt, folderName, "Report", isArabic, columnTitles);
                }
            }
        }

        public static string GenerateDailyMenuOrdersExcel(int menuId, bool isArabic, string connectionString, DateTime? startDate, DateTime? endDate)
        {
            string itemName = isArabic ? "TopItemName" : "TopItemName_En";
            string query = $@"
            SELECT 
                OrderDay,
                {itemName} AS TopItemName,
                OrderCount,
                TotalAmount,
                CustomerCount,
                TopItemCount,
                PeakHour
            FROM ReportView
            WHERE 
                MenuId = @MenuId
                AND (@StartDate IS NULL OR OrderDay >= @StartDate)
                AND (@EndDate IS NULL OR OrderDay <= @EndDate)
            ORDER BY OrderDay DESC;
        ";

            using (var sqlcon = new SqlConnection(connectionString))
            {
                sqlcon.Open();

                using (var command = new SqlCommand(query, sqlcon))
                {
                    command.Parameters.AddWithValue("@MenuId", menuId);
                    command.Parameters.AddWithValue("@StartDate", (object?)startDate ?? DBNull.Value);
                    command.Parameters.AddWithValue("@EndDate", (object?)endDate ?? DBNull.Value);

                    DataTable dt = new DataTable();
                    using (var sdr = command.ExecuteReader())
                    {
                        dt.Load(sdr);
                    }

                    var columnTitles = isArabic
                        ? new Dictionary<string, string>
                        {
                            ["OrderDay"] = "تاريخ الطلب",
                            ["TopItemName"] = "العنصر الأكثر طلبًا",
                            ["OrderCount"] = "عدد الطلبات",
                            ["TotalAmount"] = "إجمالي المبيعات",
                            ["CustomerCount"] = "عدد العملاء",
                            ["TopItemCount"] = "عدد مرات طلب العنصر الأعلى",
                            ["PeakHour"] = "ساعة الذروة"
                        }
                        : new Dictionary<string, string>
                        {
                            ["OrderDay"] = "Order Date",
                            ["TopItemName"] = "Top Ordered Item",
                            ["OrderCount"] = "Order Count",
                            ["TotalAmount"] = "Total Sales",
                            ["CustomerCount"] = "Customer Count",
                            ["TopItemCount"] = "Top Item Orders",
                            ["PeakHour"] = "Peak Hour"
                        };

                    string folderName = $"Menu_{menuId}";
                    return GenerateExcel(dt, folderName, "Report", isArabic, columnTitles);
                }
            }
        }

        public static string GenerateOrdersReport(string connectionString, int menuId, bool isArabic,
            int? orderStatusId = null, bool currentDateOnly = false)

        {
            string orderStatusLang = isArabic ? "OrderStatusName_Ar" : "OrderStatusName_En";
            string query = $@"
            SELECT 
                FullName, 
                OrderTotal,
                OrderDate,
                {orderStatusLang} AS OrderStatus
            FROM 
                MenusOrdersView
            WHERE 
                MenuId = @MenuId
                AND (@OrderStatusId IS NULL OR @OrderStatusId = 0 OR OrderStatusId = @OrderStatusId)
                AND (@CurrentDateOnly = 0 OR CAST(OrderDate AS DATE) = CAST(GETDATE() AS DATE))
            ORDER BY 
                OrderDate DESC";

            using (var sqlcon = new SqlConnection(connectionString))
            {
                Open(sqlcon);
                using (var command = new SqlCommand(query, sqlcon))
                {
                    command.Parameters.AddWithValue("@MenuId", menuId);
                    command.Parameters.AddWithValue("@OrderStatusId", (object?)orderStatusId ?? DBNull.Value);
                    command.Parameters.AddWithValue("@CurrentDateOnly", currentDateOnly ? 1 : 0);

                    DataTable dt = new DataTable();
                    using (var reader = command.ExecuteReader())
                    {
                        dt.Load(reader);
                    }

                    var columnTitles = isArabic
                        ? new Dictionary<string, string>
                        {
                            ["FullName"] = "اسم العميل",
                            ["OrderTotal"] = "إجمالي الطلب",
                            ["OrderDate"] = "تاريخ الطلب",
                            ["OrderStatus"] = "حالة الطلب"
                        }
                        : new Dictionary<string, string>
                        {
                            ["FullName"] = "Customer Name",
                            ["OrderTotal"] = "Total",
                            ["OrderDate"] = "Order Date",
                            ["OrderStatus"] = "Status"
                        };
                    string statusText = "AllOrders";

                    if (orderStatusId.HasValue && orderStatusId != 0)
                    {
                        var statusNames = isArabic
                            ? new Dictionary<int, string>
                            {
                                [1] = "مكتمل",
                                [2] = "ملغي",
                                [3] = "قيد_الانتظار",
                                [4] = "تم_التوصيل",
                                [5] = "تم_الشحن"
                            }
                            : new Dictionary<int, string>
                            {
                                [1] = "Completed",
                                [2] = "Cancelled",
                                [3] = "Pending",
                                [4] = "Delivered",
                                [5] = "Shipped"
                            };

                        if (statusNames.TryGetValue(orderStatusId.Value, out var statusName))
                        {
                            statusText = statusName.Replace(" ", "_");
                        }
                    }

                    string folderName = $"Menu_{menuId}";
                    return GenerateExcel(dt, folderName, "Report", isArabic, columnTitles);
                }
            }

        }

        public string GeneratePeakHoursReport(int menuId, bool isArabic, string connectionString, DateTime? startDate, DateTime? endDate)
        {
            string query = @"
            SELECT
            DATEPART(HOUR, OrderDate) AS HourOfDay,
            COUNT(*) AS TotalOrders,
            SUM(OrderTotal) AS TotalAmount
            FROM MenusOrders
            WHERE
            MenuId = @MenuId
            AND IsCompleted = 1
            AND (@StartDate IS NULL OR OrderDate >= @StartDate)
            AND (@EndDate IS NULL OR OrderDate < DATEADD(DAY, 1, @EndDate))
            GROUP BY DATEPART(HOUR, OrderDate)
            ORDER BY HourOfDay";
            using (var sqlcon = new SqlConnection(connectionString))
            {
                Open(sqlcon);
                using (var command = new SqlCommand(query, sqlcon))
                {
                    command.Parameters.AddWithValue("@MenuId", menuId);
                    command.Parameters.AddWithValue("@StartDate", (object?)startDate ?? DBNull.Value);
                    command.Parameters.AddWithValue("@EndDate", (object?)endDate ?? DBNull.Value);

                    DataTable dt = new DataTable();
                    using (var reader = command.ExecuteReader())
                    {
                        dt.Load(reader);
                    }

                    var columnTitles = isArabic
                        ? new Dictionary<string, string>
                        {
                            ["HourOfDay"] = "الساعة",
                            ["TotalOrders"] = "عدد الطلبات",
                            ["TotalAmount"] = "إجمالي المبلغ"
                        }
                        : new Dictionary<string, string>
                        {
                            ["HourOfDay"] = "Hour",
                            ["TotalOrders"] = "Total Orders",
                            ["TotalAmount"] = "Total Amount"
                        };

                    string folderName = $"Menu_{menuId}";
                    return GenerateExcel(dt, folderName, "Report", isArabic, columnTitles);
                }
            }

        }

        public string GenerateSellingItemsReport(int menuId, bool isArabic, string connectionString, DateTime? startDate, DateTime? endDate, string sortOrder = "DESC")
        {
            string itemName = isArabic ? "Name" : "Name_En";

            string query = $@"
            SELECT
                MI.{itemName} AS ItemName,
                COUNT(MOD.Id) AS OrdersCount,
                SUM(MOD.Quantity) AS TotalQuantity,
                SUM(MOD.Total) AS TotalRevenue
            FROM
                MenusOrdersDetails MOD
                JOIN MenuProducts MI ON MOD.ItemId = MI.Id
                JOIN MenusOrders MO ON MOD.MenuOrderId = MO.Id
            WHERE
                MO.MenuId = @MenuId
                AND MO.IsCompleted = 1
                AND (@StartDate IS NULL OR MO.OrderDate >= @StartDate)
                AND (@EndDate IS NULL OR MO.OrderDate < DATEADD(DAY, 1, @EndDate))
            GROUP BY
                MI.{itemName}
            ORDER BY
                TotalRevenue {sortOrder}
        ";

            using (var sqlcon = new SqlConnection(connectionString))
            {
                Open(sqlcon);
                using (var command = new SqlCommand(query, sqlcon))
                {
                    command.Parameters.AddWithValue("@MenuId", menuId);
                    command.Parameters.AddWithValue("@StartDate", (object?)startDate ?? DBNull.Value);
                    command.Parameters.AddWithValue("@EndDate", (object?)endDate ?? DBNull.Value);

                    DataTable dt = new DataTable();
                    using (var reader = command.ExecuteReader())
                    {
                        dt.Load(reader);
                    }

                    var columnTitles = isArabic
                        ? new Dictionary<string, string>
                        {
                            ["ItemName"] = "اسم المنتج",
                            ["OrdersCount"] = "عدد الطلبات",
                            ["TotalQuantity"] = "إجمالي الكمية",
                            ["TotalRevenue"] = "إجمالي الإيراد"
                        }
                        : new Dictionary<string, string>
                        {
                            ["ItemName"] = "Item Name",
                            ["OrdersCount"] = "Orders Count",
                            ["TotalQuantity"] = "Total Quantity",
                            ["TotalRevenue"] = "Total Revenue"
                        };

                    string folderName = $"Menu_{menuId}";
                    return GenerateExcel(dt, folderName, "Report", isArabic, columnTitles);
                }
            }
        }

        public string GenerateAverageOrderValueReport(int menuId, bool isArabic, string connectionString, DateTime? startDate, DateTime? endDate)
        {
            string query = @"
            SELECT 
                COUNT(*) AS TotalOrders,
                SUM(OrderTotal) AS TotalRevenue,
                AVG(OrderTotal) AS AverageOrderValue
            FROM 
                MenusOrders
            WHERE 
                MenuId = @MenuId
                AND IsCompleted = 1
                AND (@StartDate IS NULL OR OrderDate >= @StartDate)
                AND (@EndDate IS NULL OR OrderDate < DATEADD(DAY, 1, @EndDate))";

            using (var sqlcon = new SqlConnection(connectionString))
            {
                Open(sqlcon);
                using (var command = new SqlCommand(query, sqlcon))
                {
                    command.Parameters.AddWithValue("@MenuId", menuId);
                    command.Parameters.AddWithValue("@StartDate", (object?)startDate ?? DBNull.Value);
                    command.Parameters.AddWithValue("@EndDate", (object?)endDate ?? DBNull.Value);

                    DataTable dt = new DataTable();
                    using (var reader = command.ExecuteReader())
                    {
                        dt.Load(reader);
                    }

                    var columnTitles = isArabic
                        ? new Dictionary<string, string>
                        {
                            ["TotalOrders"] = "عدد الطلبات",
                            ["TotalRevenue"] = "إجمالي الإيراد",
                            ["AverageOrderValue"] = "متوسط قيمة الطلب"
                        }
                        : new Dictionary<string, string>
                        {
                            ["TotalOrders"] = "Total Orders",
                            ["TotalRevenue"] = "Total Revenue",
                            ["AverageOrderValue"] = "Average Order Value"
                        };

                    string folderName = $"Menu_{menuId}";
                    return GenerateExcel(dt, folderName, "Report", isArabic, columnTitles);
                }
            }
        }

        public string GenerateCustomerFrequencyReport(int menuId, bool isArabic, string connectionString, DateTime? startDate, DateTime? endDate)
        {
            string query = @"
                SELECT 
                    MO.UserId,
                    MO.FullName,
                    COUNT(*) AS TotalOrders,
                    SUM(MO.OrderTotal) AS TotalSpent,
                    MAX(MO.OrderDate) AS LastOrderDate
                FROM 
                    MenusOrdersView MO
                WHERE 
                    MO.MenuId = @MenuId
                    AND MO.IsCompleted = 1
                    AND (@StartDate IS NULL OR MO.OrderDate >= @StartDate)
                    AND (@EndDate IS NULL OR MO.OrderDate < DATEADD(DAY, 1, @EndDate))
                GROUP BY 
                    MO.UserId,
                    MO.FullName
                ORDER BY 
                    TotalOrders DESC";

            using var sqlcon = new SqlConnection(connectionString);
            Open(sqlcon);
            using var command = new SqlCommand(query, sqlcon);
            command.Parameters.AddWithValue("@MenuId", menuId);
            command.Parameters.AddWithValue("@StartDate", (object?)startDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@EndDate", (object?)endDate ?? DBNull.Value);

            DataTable dt = new DataTable();
            using var reader = command.ExecuteReader();
            dt.Load(reader);

            var columnTitles = isArabic
                ? new Dictionary<string, string>
                {
                    ["FullName"] = "اسم العميل",
                    ["TotalOrders"] = "عدد الطلبات",
                    ["TotalSpent"] = "إجمالي الإنفاق",
                    ["LastOrderDate"] = "آخر طلب"
                }
                : new Dictionary<string, string>
                {
                    ["FullName"] = "Customer Name",
                    ["TotalOrders"] = "Total Orders",
                    ["TotalSpent"] = "Total Spent",
                    ["LastOrderDate"] = "Last Order Date"
                };

            string folderName = $"Menu_{menuId}";
            return GenerateExcel(dt, folderName, "Report", isArabic, columnTitles);
        }

        public static string GenerateProductStatsReport(string connectionString, int menuId, bool isArabic,
         DateTime? startDate = null, DateTime? endDate = null, string? search = null)
        {
            using (var sqlcon = new SqlConnection(connectionString))
            {
                Open(sqlcon);

                using (var command = new SqlCommand("GetMenuProductOrderStats", sqlcon))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@startDate", (object?)startDate ?? DBNull.Value);
                    command.Parameters.AddWithValue("@endDate", (object?)endDate ?? DBNull.Value);
                    command.Parameters.AddWithValue("@menuId", menuId);
                    command.Parameters.AddWithValue("@SearchValue", (object?)search ?? DBNull.Value);

                    DataTable dt = new DataTable();
                    using (var reader = command.ExecuteReader())
                    {
                        dt.Load(reader);
                    }

                    var columnTitles = isArabic
                        ? new Dictionary<string, string>
                        {
                            ["RowNo"] = "م",
                            ["Name"] = "المنتج",
                            ["Title"] = "الاسم التجاري",
                            ["MenuCategoryName"] = "القسم",
                            ["MenuSubCategoryName"] = "التصنيف الفرعي",
                            ["ProductCount"] = "عدد مرات الطلب"
                        }
                        : new Dictionary<string, string>
                        {
                            ["RowNo"] = "No.",
                            ["Name_En"] = "Product",
                            ["Title_En"] = "Trade Name",
                            ["MenuCategoryName_En"] = "Category",
                            ["MenuSubCategoryName_En"] = "Sub Category",
                            ["ProductCount"] = "Times Ordered"
                        };

                    string folderName = $"Menu_{menuId}";
                    return GenerateExcel(dt, folderName, "Report", isArabic, columnTitles);
                }
            }
        }
        public static string GenerateActiveSubscriptionsReport(string connectionString, bool isArabic)
        {
            string sql = @"
            SELECT 
                FullName,
                Mobile,
                LicenseTypeName,
                StartDate,
                EndDate,
                Price,
                CreatedAt
            FROM ActiveSubscriptionsView
            ORDER BY CreatedAt DESC";


            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                conn.Open();
                adapter.Fill(dt);
            }

            Dictionary<string, string> columnTitles = isArabic
                ? new Dictionary<string, string>
                {
                { "FullName", "الاسم الكامل" },
                { "Mobile", "رقم الجوال" },
                { "LicenseTypeName", "نوع الترخيص" },
                { "StartDate", "تاريخ البداية" },
                { "EndDate", "تاريخ النهاية" },
                { "Price", "سعر الاشتراك" },
                { "CreatedAt", "تاريخ الإنشاء" }
                        }
                        : new Dictionary<string, string>
                        {
                { "FullName", "Full Name" },
                { "Mobile", "Mobile" },
                { "LicenseTypeName", "License Type" },
                { "StartDate", "Start Date" },
                { "EndDate", "End Date" },
                { "Price", "Subscription Price" },
                { "CreatedAt", "Created At" }
                        };


            string folderName = "Admin";
            string fileName = "ActiveSubscriptionsReport";
            string filePath = GenerateExcel(dt, folderName, fileName, isArabic, columnTitles);
            return filePath;
        }
        public class ReportFilter
        {
            public DateTime? StartDay { get; set; }
            public DateTime? EndDay { get; set; }
            public ReportType ReportType { get; set; }
            public GroupByType? GroupBy { get; set; }
        }
        public enum ReportType
        {
            TopCustomers = 1,
            TotalSales = 2,
            GroupedOrders = 3,
            PeakHours = 4,
            TopSellingItems = 5,
            LeastSellingItems = 6,
            AverageOrder = 7,
            CustomerFrequency = 8,
        }
    }
}