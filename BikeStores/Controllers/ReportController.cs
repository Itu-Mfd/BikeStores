using BikeStores.Models;
using BikeStores.ViewModel;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace BikeStores.Controllers
{
    public class ReportController : Controller
    {
        private readonly BikeStoreDbContext db = new BikeStoreDbContext();
        private readonly string archiveRel = "~/Reports/Archive/";

        public ReportController()
        {
            var path = System.Web.Hosting.HostingEnvironment.MapPath(archiveRel);
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
        }

        // ===================== INDEX =====================
        public async Task<ActionResult> Index(string reportType = "popular")
        {
            var vm = new ReportViewModel { ReportType = reportType };

            switch (reportType)
            {
                case "sales": vm.SalesFrequency = await BuildSalesFrequency(); break;
                case "customers": vm.CustomerRanking = await BuildCustomerRanking(); break;
                case "staff": vm.StaffRanking = await BuildStaffRanking(); break;
                default: vm.PopularProducts = await BuildPopularProducts(); break;
            }

            var path = Server.MapPath(archiveRel);
            vm.ArchiveFiles = Directory.GetFiles(path)
                .Where(f => !f.EndsWith(".txt"))
                .Select(Path.GetFileName).ToList();

            ViewBag.Descriptions = Directory.GetFiles(path, "*.txt")
                .ToDictionary(f => Path.GetFileNameWithoutExtension(f), f => System.IO.File.ReadAllText(f));

            return View(vm);
        }

        // ===================== REPORT BUILDERS =====================
        private async Task<List<PopularProductReport>> BuildPopularProducts()
        {
            return await (from oi in db.OrderItems
                          join p in db.Products on oi.product_id equals p.product_id
                          join b in db.Brands on p.brand_id equals b.brand_id
                          join c in db.Categories on p.category_id equals c.category_id
                          group new { oi, p, b, c } by new { p.product_name, b.brand_name, c.category_name } into g
                          orderby g.Sum(x => x.oi.quantity) descending
                          select new PopularProductReport
                          {
                              ProductName = g.Key.product_name,
                              BrandName = g.Key.brand_name,
                              CategoryName = g.Key.category_name,
                              OrderCount = g.Count(),
                              TotalRevenue = g.Sum(x => (x.oi.list_price - (x.oi.list_price * x.oi.discount)) * x.oi.quantity)
                          }).Take(25).ToListAsync();
        }

        private async Task<List<SalesFrequencyReport>> BuildSalesFrequency()
        {
            return await (from o in db.Orders
                          join oi in db.OrderItems on o.order_id equals oi.order_id
                          group new { o, oi } by DbFunctions.TruncateTime(o.order_date) into g
                          orderby g.Key
                          select new SalesFrequencyReport
                          {
                              OrderDate = g.Key.Value,
                              TotalOrders = g.Select(x => x.o.order_id).Distinct().Count(),
                              TotalQuantity = g.Sum(x => x.oi.quantity),
                              TotalRevenue = g.Sum(x => (x.oi.list_price - (x.oi.list_price * x.oi.discount)) * x.oi.quantity)
                          }).ToListAsync();
        }

        private async Task<List<CustomerRankingReport>> BuildCustomerRanking()
        {
            return await (from o in db.Orders
                          join c in db.Customers on o.customer_id equals c.customer_id
                          join oi in db.OrderItems on o.order_id equals oi.order_id
                          group new { o, c, oi } by new { c.customer_id, c.first_name, c.last_name, c.email } into g
                          orderby g.Sum(x => (x.oi.list_price - (x.oi.list_price * x.oi.discount)) * x.oi.quantity) descending
                          select new CustomerRankingReport
                          {
                              CustomerName = g.Key.first_name + " " + g.Key.last_name,
                              Email = g.Key.email,
                              TotalOrders = g.Select(x => x.o.order_id).Distinct().Count(),
                              TotalQuantity = g.Sum(x => x.oi.quantity),
                              TotalSpent = g.Sum(x => (x.oi.list_price - (x.oi.list_price * x.oi.discount)) * x.oi.quantity)
                          }).Take(25).ToListAsync();
        }

        private async Task<List<StaffRankingReport>> BuildStaffRanking()
        {
            return await (from o in db.Orders
                          join s in db.Staffs on o.staff_id equals s.staff_id
                          join oi in db.OrderItems on o.order_id equals oi.order_id
                          group new { o, s, oi } by new { s.staff_id, s.first_name, s.last_name, s.email } into g
                          orderby g.Sum(x => (x.oi.list_price - (x.oi.list_price * x.oi.discount)) * x.oi.quantity) descending
                          select new StaffRankingReport
                          {
                              StaffName = g.Key.first_name + " " + g.Key.last_name,
                              Email = g.Key.email,
                              TotalSales = g.Select(x => x.o.order_id).Distinct().Count(),
                              TotalQuantity = g.Sum(x => x.oi.quantity),
                              TotalRevenue = g.Sum(x => (x.oi.list_price - (x.oi.list_price * x.oi.discount)) * x.oi.quantity)
                          }).Take(25).ToListAsync();
        }

        // ===================== EXPORT: Excel =====================
        [HttpPost]
        [ValidateInput(false)]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ExportExcel(string reportType, string fileName, string description)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                TempData["Error"] = "Filename is required before saving the report.";
                return RedirectToAction("Index", new { reportType });
            }

            var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Report");
            int row = 1;

            ws.Cell(row++, 1).Value = $"Report: {reportType.ToUpper()}";
            ws.Cell(row++, 1).Value = $"Generated: {DateTime.Now}";

            switch (reportType)
            {
                case "sales":
                    var sales = await BuildSalesFrequency();
                    ws.Cell(row, 1).Value = "Date";
                    ws.Cell(row, 2).Value = "Orders";
                    ws.Cell(row, 3).Value = "Quantity";
                    ws.Cell(row++, 4).Value = "Revenue";
                    foreach (var s in sales)
                    {
                        ws.Cell(row, 1).Value = s.OrderDate.ToShortDateString();
                        ws.Cell(row, 2).Value = s.TotalOrders;
                        ws.Cell(row, 3).Value = s.TotalQuantity;
                        ws.Cell(row++, 4).Value = s.TotalRevenue;
                    }
                    break;

                case "customers":
                    var cust = await BuildCustomerRanking();
                    ws.Cell(row, 1).Value = "Customer";
                    ws.Cell(row, 2).Value = "Email";
                    ws.Cell(row, 3).Value = "Orders";
                    ws.Cell(row, 4).Value = "Quantity";
                    ws.Cell(row++, 5).Value = "Spent";
                    foreach (var c in cust)
                    {
                        ws.Cell(row, 1).Value = c.CustomerName;
                        ws.Cell(row, 2).Value = c.Email;
                        ws.Cell(row, 3).Value = c.TotalOrders;
                        ws.Cell(row, 4).Value = c.TotalQuantity;
                        ws.Cell(row++, 5).Value = c.TotalSpent;
                    }
                    break;

                case "staff":
                    var staff = await BuildStaffRanking();
                    ws.Cell(row, 1).Value = "Staff";
                    ws.Cell(row, 2).Value = "Email";
                    ws.Cell(row, 3).Value = "Sales";
                    ws.Cell(row, 4).Value = "Quantity";
                    ws.Cell(row++, 5).Value = "Revenue";
                    foreach (var s in staff)
                    {
                        ws.Cell(row, 1).Value = s.StaffName;
                        ws.Cell(row, 2).Value = s.Email;
                        ws.Cell(row, 3).Value = s.TotalSales;
                        ws.Cell(row, 4).Value = s.TotalQuantity;
                        ws.Cell(row++, 5).Value = s.TotalRevenue;
                    }
                    break;

                default:
                    var pop = await BuildPopularProducts();
                    ws.Cell(row, 1).Value = "Product";
                    ws.Cell(row, 2).Value = "Brand";
                    ws.Cell(row, 3).Value = "Category";
                    ws.Cell(row, 4).Value = "Orders";
                    ws.Cell(row++, 5).Value = "Revenue";
                    foreach (var p in pop)
                    {
                        ws.Cell(row, 1).Value = p.ProductName;
                        ws.Cell(row, 2).Value = p.BrandName;
                        ws.Cell(row, 3).Value = p.CategoryName;
                        ws.Cell(row, 4).Value = p.OrderCount;
                        ws.Cell(row++, 5).Value = p.TotalRevenue;
                    }
                    break;
            }

            ws.Columns().AdjustToContents();

            var savePath = Path.Combine(Server.MapPath(archiveRel), $"{fileName}.xlsx");
            using (var ms = new MemoryStream())
            {
                wb.SaveAs(ms);
                System.IO.File.WriteAllBytes(savePath, ms.ToArray());

                if (!string.IsNullOrWhiteSpace(description))
                {
                    var descPath = Path.ChangeExtension(savePath, ".txt");
                    System.IO.File.WriteAllText(descPath, description);
                }

                TempData["Success"] = $"{fileName}.xlsx saved successfully.";
                return File(ms.ToArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"{fileName}.xlsx");
            }
        }

        // ===================== EXPORT: PDF =====================
        [HttpPost]
        [ValidateInput(false)]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ExportPdf(string reportType, string fileName, string description)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                TempData["Error"] = "Filename is required before saving the report.";
                return RedirectToAction("Index", new { reportType });
            }

            // Prepare file path
            var pdfPath = Path.Combine(Server.MapPath(archiveRel), $"{fileName}.pdf");

            // Create PDF document
            using (var fs = new FileStream(pdfPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                Document doc = new Document(PageSize.A4, 40, 40, 60, 60);
                PdfWriter writer = PdfWriter.GetInstance(doc, fs);
                doc.Open();

                // ======= HEADER =======
                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, new BaseColor(99, 102, 241));
                var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 11, BaseColor.WHITE);
                var headerBg = new BaseColor(30, 32, 45);
                var cellBg = new BaseColor(50, 50, 60);

                doc.Add(new Paragraph($"BikeStores - {reportType.ToUpper()} REPORT", titleFont));
                doc.Add(new Paragraph($"Generated: {DateTime.Now}", normalFont));
                doc.Add(new Paragraph(" ")); // spacer

                // ======= TABLE =======
                PdfPTable table;
                switch (reportType)
                {
                    case "sales":
                        var sales = await BuildSalesFrequency();
                        table = new PdfPTable(4) { WidthPercentage = 100 };
                        AddPdfHeader(table, new[] { "Date", "Orders", "Quantity", "Revenue" }, headerBg);
                        foreach (var s in sales)
                            AddPdfRow(table, new[] { s.OrderDate.ToString("yyyy-MM-dd"), s.TotalOrders.ToString(), s.TotalQuantity.ToString(), s.TotalRevenue.ToString("C") }, cellBg);
                        break;

                    case "customers":
                        var cust = await BuildCustomerRanking();
                        table = new PdfPTable(5) { WidthPercentage = 100 };
                        AddPdfHeader(table, new[] { "Customer", "Email", "Orders", "Quantity", "Spent" }, headerBg);
                        foreach (var c in cust)
                            AddPdfRow(table, new[] { c.CustomerName, c.Email, c.TotalOrders.ToString(), c.TotalQuantity.ToString(), c.TotalSpent.ToString("C") }, cellBg);
                        break;

                    case "staff":
                        var staff = await BuildStaffRanking();
                        table = new PdfPTable(5) { WidthPercentage = 100 };
                        AddPdfHeader(table, new[] { "Staff", "Email", "Sales", "Quantity", "Revenue" }, headerBg);
                        foreach (var s in staff)
                            AddPdfRow(table, new[] { s.StaffName, s.Email, s.TotalSales.ToString(), s.TotalQuantity.ToString(), s.TotalRevenue.ToString("C") }, cellBg);
                        break;

                    default:
                        var pop = await BuildPopularProducts();
                        table = new PdfPTable(5) { WidthPercentage = 100 };
                        AddPdfHeader(table, new[] { "Product", "Brand", "Category", "Orders", "Revenue" }, headerBg);
                        foreach (var p in pop)
                            AddPdfRow(table, new[] { p.ProductName, p.BrandName, p.CategoryName, p.OrderCount.ToString(), p.TotalRevenue.ToString("C") }, cellBg);
                        break;
                }

                doc.Add(table);

                // ======= DESCRIPTION =======
                if (!string.IsNullOrWhiteSpace(description))
                {
                    doc.Add(new Paragraph(" "));
                    var descTitle = new Paragraph("Report Notes:", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14, BaseColor.LIGHT_GRAY));
                    doc.Add(descTitle);
                    doc.Add(new Paragraph(description, normalFont));
                    System.IO.File.WriteAllText(Path.ChangeExtension(pdfPath, ".txt"), description);
                }

                doc.Close();
            }

            TempData["Success"] = $"{fileName}.pdf saved successfully.";
            var bytes = System.IO.File.ReadAllBytes(pdfPath);
            return File(bytes, "application/pdf", $"{fileName}.pdf");
        }

        // ======= HELPER METHODS =======
        private void AddPdfHeader(PdfPTable table, string[] headers, BaseColor bg)
        {
            var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11, BaseColor.WHITE);
            foreach (var h in headers)
            {
                var cell = new PdfPCell(new Phrase(h, headerFont))
                {
                    BackgroundColor = bg,
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Padding = 6
                };
                table.AddCell(cell);
            }
        }

        private void AddPdfRow(PdfPTable table, string[] values, BaseColor bg)
        {
            var cellFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, BaseColor.WHITE);
            foreach (var v in values)
            {
                var cell = new PdfPCell(new Phrase(v, cellFont))
                {
                    BackgroundColor = bg,
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Padding = 5
                };
                table.AddCell(cell);
            }
        }

        [HttpPost]
        [ValidateInput(false)]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ExportSelected(string reportType, string fileName, string exportFormat, string description)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                TempData["Error"] = "Filename is required before saving the report.";
                return RedirectToAction("Index", new { reportType });
            }

            if (string.IsNullOrWhiteSpace(exportFormat))
            {
                TempData["Error"] = "Please select an export format.";
                return RedirectToAction("Index", new { reportType });
            }

            if (exportFormat == "excel")
                return await ExportExcel(reportType, fileName, description);
            else
                return await ExportPdf(reportType, fileName, description);
        }


        // ===================== DOWNLOAD / DELETE =====================
        public FileResult Download(string fileName)
        {
            var full = Path.Combine(Server.MapPath(archiveRel), fileName);
            if (!System.IO.File.Exists(full))
                throw new FileNotFoundException($"File {fileName} not found.");

            var mime = fileName.EndsWith(".pdf")
                ? "application/pdf"
                : "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            return File(System.IO.File.ReadAllBytes(full), mime, fileName);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteFile(string fileName)
        {
            var full = Path.Combine(Server.MapPath(archiveRel), fileName);
            if (System.IO.File.Exists(full)) System.IO.File.Delete(full);
            var desc = Path.ChangeExtension(full, ".txt");
            if (System.IO.File.Exists(desc)) System.IO.File.Delete(desc);
            TempData["Success"] = $"Deleted {fileName}.";
            return RedirectToAction("Index");
        }

        // ===================== EDIT DESCRIPTION =====================
        [HttpPost]
        [ValidateInput(false)] // allow HTML content from CKEditor
        [ValidateAntiForgeryToken]
        public ActionResult EditDescription(string fileName, string newDescription)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                TempData["Error"] = "File name is missing.";
                return RedirectToAction("Index");
            }

            var descPath = Path.Combine(Server.MapPath(archiveRel), Path.GetFileNameWithoutExtension(fileName) + ".txt");

            try
            {
                System.IO.File.WriteAllText(descPath, newDescription ?? string.Empty);
                TempData["Success"] = $"Description for {fileName} updated successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error updating description: {ex.Message}";
            }

            return RedirectToAction("Index", "Report");
        }

    }
}
