using System;
using System.IO;
using System.Text;
using BusinessObjects;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;

namespace DataObjects
{
    public class XmlSaladDao : ISaladDao
    {
        public void SaveSaladReport(Salad salad, string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Рецепт салата");
            sb.AppendLine("Состав:");
            foreach (var item in salad.Items)
            {
                sb.AppendLine($" - {item.Product.Describe()} | Вес: {item.Grams:F1} г | Калорийность порции: {item.TotalCalories:F1} ккал");
            }
            sb.AppendLine($"Общий вес салата: {salad.TotalWeight():F1} г");
            sb.AppendLine($"Общая калорийность: {salad.TotalCalories():F1} ккал");

            var lowest = salad.FindLowestCalorieProduct();
            var highest = salad.FindHighestCalorieProduct();

            if (lowest != null)
                sb.AppendLine($"Самый низкокалорийный компонент: {lowest.Product.Name} ({lowest.Product.Calories:F1} ккал/100г)");
            if (highest != null)
                sb.AppendLine($"Самый калорийный компонент: {highest.Product.Name} ({highest.Product.Calories:F1} ккал/100г)");

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public void SaveSaladPdfReport(Salad salad, string filePath)
        {
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;

            using var document = new PdfDocument();
            document.Info.Title = "Отчёт по салату";
            var page = document.AddPage();
            page.Size = PdfSharp.PageSize.A4;

            using var gfx = XGraphics.FromPdfPage(page);

            var fontTitle = new XFont("Arial", 18, XFontStyleEx.Bold);
            var fontHeader = new XFont("Arial", 12, XFontStyleEx.Bold);
            var fontRegular = new XFont("Arial", 10.5, XFontStyleEx.Regular);

            double y = 40;
            double leftMargin = 40;

            gfx.DrawString("Конструктор салата — отчёт", fontTitle, XBrushes.DarkSlateGray,
                new XRect(0, y, page.Width.Point, 30), XStringFormats.TopCenter);
            y += 40;

            gfx.DrawString($"Дата: {DateTime.Now:dd.MM.yyyy HH:mm}", fontRegular, XBrushes.Gray, leftMargin, y);
            y += 25;

            gfx.DrawString("Состав салата:", fontHeader, XBrushes.Black, leftMargin, y);
            y += 22;

            gfx.DrawString("Ингредиент", fontHeader, XBrushes.Black, leftMargin, y);
            gfx.DrawString("Вес (г)", fontHeader, XBrushes.Black, leftMargin + 260, y);
            gfx.DrawString("Ккал/100г", fontHeader, XBrushes.Black, leftMargin + 340, y);
            gfx.DrawString("Порция (ккал)", fontHeader, XBrushes.Black, leftMargin + 430, y);
            y += 18;

            gfx.DrawLine(XPens.Gray, leftMargin, y, page.Width.Point - leftMargin, y);
            y += 12;

            if (salad.Items.Count == 0)
            {
                gfx.DrawString("Салат пуст.", fontRegular, XBrushes.Gray, leftMargin, y);
                y += 20;
            }
            else
            {
                foreach (var item in salad.Items)
                {
                    gfx.DrawString(item.Product.Describe(), fontRegular, XBrushes.Black, leftMargin, y);
                    gfx.DrawString($"{item.Grams:F1}", fontRegular, XBrushes.Black, leftMargin + 260, y);
                    gfx.DrawString($"{item.Product.Calories:F1}", fontRegular, XBrushes.Black, leftMargin + 340, y);
                    gfx.DrawString($"{item.TotalCalories:F1}", fontRegular, XBrushes.Black, leftMargin + 430, y);
                    y += 20;
                }
            }

            y += 10;
            gfx.DrawLine(XPens.Black, leftMargin, y, page.Width.Point - leftMargin, y);
            y += 20;

            gfx.DrawString($"Общий вес салата: {salad.TotalWeight():F1} г", fontHeader, XBrushes.Black, leftMargin, y);
            y += 22;
            gfx.DrawString($"Общая калорийность: {salad.TotalCalories():F1} ккал", fontHeader, XBrushes.DarkGreen, leftMargin, y);
            y += 30;

            var lowest = salad.FindLowestCalorieProduct();
            var highest = salad.FindHighestCalorieProduct();

            if (lowest != null)
            {
                gfx.DrawString($"Самый низкокалорийный компонент: {lowest.Product.Name} ({lowest.Product.Calories:F1} ккал/100г)",
                    fontRegular, XBrushes.DarkSlateGray, leftMargin, y);
                y += 18;
            }

            if (highest != null)
            {
                gfx.DrawString($"Самый калорийный компонент: {highest.Product.Name} ({highest.Product.Calories:F1} ккал/100г)",
                    fontRegular, XBrushes.DarkSlateGray, leftMargin, y);
            }

            document.Save(filePath);
        }
    }
}