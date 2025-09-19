
using ClosedXML.Excel;
using ConsoleApp2;
using System.IO;

public class ExcelGenerator
{
    public void GenerateExcelFile(Ropa[] arregloRopa, string ruta)
    {
        // Create a new workbook
        var wb = new ClosedXML.Excel.XLWorkbook();
        var ws = wb.Worksheets.Add("Ropa");

        // Encabezados
        ws.Cell(1, 1).Value = "Nombre";
        ws.Cell(1, 2).Value = "Talla";
        ws.Cell(1, 3).Value = "Color";
        ws.Cell(1, 4).Value = "Marca";
        ws.Cell(1, 5).Value = "Precio";

        // Datos
        for (int i = 0; i < arregloRopa.Length; i++)
        {
            Ropa r = arregloRopa[i];

            ws.Cell(i + 2, 1).Value = r.Nombre;
            ws.Cell(i + 2, 2).Value = r.Talla;
            ws.Cell(i + 2, 3).Value = r.Color;
            ws.Cell(i + 2, 4).Value = r.Marca;
            ws.Cell(i + 2, 5).Value = r.Precio;
        }

        // Estilos
        ws.Row(1).Style.Font.Bold = true;
        ws.Row(1).Style.Fill.BackgroundColor = XLColor.LightGray;
        ws.Column(5).Style.NumberFormat.Format = "$ #,##0.00"; // Precio
        ws.Columns().AdjustToContents();
        ws.RangeUsed().SetAutoFilter();

        // Save the file
        wb.SaveAs(ruta);
    }
}
