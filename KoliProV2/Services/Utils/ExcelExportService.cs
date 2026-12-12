using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClosedXML.Excel;
using KoliProV2.Models;
using System.IO;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace KoliProV2.Services
{
    public class ExcelExportService : IExcelExportService
    {
        public async Task ExportResidentsAsync(IEnumerable<Resident> residents)
        {
            var picker = new FileSavePicker();
            picker.SuggestedStartLocation = PickerLocationId.Desktop;
            picker.FileTypeChoices.Add("Excel fájl", new List<string>() { ".xlsx" });
            picker.SuggestedFileName = $"Lakok_Export_{DateTime.Now:yyyyMMdd}";

            var hwnd = WindowNative.GetWindowHandle(((App)App.Current).MainWindow);
            InitializeWithWindow.Initialize(picker, hwnd);

            Windows.Storage.StorageFile file = await picker.PickSaveFileAsync();

            if (file != null)
            {
                using var stream = await file.OpenStreamForWriteAsync();
                using var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Lakók");

                string[] headers = { "Név", "Email", "Telefonszám", "Szobaszám", "Neptun", "Lakcím", "Státusz", "Születési Dátum", "Bejegyzési idő" };
                for (int i = 0; i < headers.Length; i++) worksheet.Cell(1, i + 1).Value = headers[i];

                var headerRange = worksheet.Range("A1:I1");
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

                var residentList = residents.ToList();
                for (int i = 0; i < residentList.Count; i++)
                {
                    worksheet.Cell(i + 2, 1).Value = residentList[i].FullName;
                    worksheet.Cell(i + 2, 2).Value = residentList[i].Email;
                    worksheet.Cell(i + 2, 3).Value = residentList[i].PhoneNumber;
                    worksheet.Cell(i + 2, 4).Value = residentList[i].RoomNumber;
                    worksheet.Cell(i + 2, 5).Value = residentList[i].NeptunCode;
                    worksheet.Cell(i + 2, 6).Value = residentList[i].Address;
                    worksheet.Cell(i + 2, 7).Value = residentList[i].Status;
                    worksheet.Cell(i + 2, 8).Value = residentList[i].BirthDate;
                    worksheet.Cell(i + 2, 9).Value = residentList[i].CreatedAt;
                }

                worksheet.Columns().AdjustToContents();
                workbook.SaveAs(stream);
            }
        }

        public async Task ExportActivityLogAsync(IEnumerable<GlobalActivityItem> activities)
        {
            var picker = new FileSavePicker();
            picker.SuggestedStartLocation = PickerLocationId.Desktop;
            picker.FileTypeChoices.Add("Excel fájl", new List<string>() { ".xlsx" });
            picker.SuggestedFileName = $"Koli_Aktivitas_{DateTime.Now:yyyy_MM_dd}";

            var hwnd = WindowNative.GetWindowHandle(((App)App.Current).MainWindow);
            InitializeWithWindow.Initialize(picker, hwnd);

            Windows.Storage.StorageFile file = await picker.PickSaveFileAsync();

            if (file != null)
            {
                using var stream = await file.OpenStreamForWriteAsync();
                using var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Tevékenységnapló");

                string[] headers = { "Időpont", "Kategória", "Esemény Részletei", "Állapot", "Rögzítette (Admin)" };
                for (int i = 0; i < headers.Length; i++) worksheet.Cell(1, i + 1).Value = headers[i];

                var headerRange = worksheet.Range("A1:E1");
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

                var activityList = activities.ToList();
                for (int i = 0; i < activityList.Count; i++)
                {
                    worksheet.Cell(i + 2, 1).Value = activityList[i].TimestampText;
                    worksheet.Cell(i + 2, 2).Value = activityList[i].Category;
                    worksheet.Cell(i + 2, 3).Value = activityList[i].Description;
                    worksheet.Cell(i + 2, 4).Value = activityList[i].Status ?? "";
                    worksheet.Cell(i + 2, 5).Value = activityList[i].RecordedBy ?? "Rendszer";
                }

                worksheet.Columns().AdjustToContents();
                workbook.SaveAs(stream);
            }
        }
    }
}
