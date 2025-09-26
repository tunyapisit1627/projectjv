using System;
using System.Data;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Pdf.Tables;
using PointF = Syncfusion.Drawing.PointF;
using RectangleF = Syncfusion.Drawing.RectangleF;
using Color = Syncfusion.Drawing.Color;
using SizeF = Syncfusion.Drawing.SizeF;
using Microsoft.AspNetCore.Mvc;

namespace projectjv.Models
{
	public class gendatapdf
	{
        private readonly IWebHostEnvironment _env;
        private readonly string genpdfkey = "Ngo9BigBOggjHTQxAR8/V1NGaF5cXmdCf1FpRmJGdld5fUVHYVZUTXxaS00DNHVRdkdgWXlcdnRWRmBYUUFzXEs=";
        public gendatapdf(IWebHostEnvironment env)
        {
            _env = env;
        }
        public string genpdfkad(List<showdatastu> data)
		{

            PdfDocument document = new PdfDocument();
            var path = _env.WebRootPath + "/Font/THSarabun.ttf";
            Stream fontStream = new FileStream(Path.Combine(path), FileMode.Open, FileAccess.Read);
            //Create a new PDF true type font.  
            PdfTrueTypeFont BFont = new PdfTrueTypeFont(fontStream, 22, PdfFontStyle.Bold);
            PdfTrueTypeFont bFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Bold);
            PdfTrueTypeFont tFont = new PdfTrueTypeFont(fontStream, 16, PdfFontStyle.Italic);



            PdfPage page2 = document.Pages.Add();
            PdfGraphics graphics = page2.Graphics;

            PdfLightTable table = new PdfLightTable();
            //Create a DataTable.
            DataTable dataTable = new DataTable();
            //Add columns to the DataTable
            dataTable.Columns.Add("ลำดับ");
            dataTable.Columns.Add("รหัส");
            dataTable.Columns.Add("ชื่อ-สกุล");
            dataTable.Columns.Add("ชั้น");
            
            int a = 1;
            foreach(var i in data)
            {
                dataTable.Rows.Add(new object[] { a, i.s_code, i.name, i.classroom});
                a += 1;
            }

            float[] colWidthsaccing4 = { 100, 100, 500, 100};
            table.DataSource = dataTable;

            //Create PDF light table build style settings instance.
            PdfCellStyle headerStyle = new PdfCellStyle(tFont, PdfBrushes.Black, PdfPens.DarkBlue);
            headerStyle.BackgroundBrush = new PdfSolidBrush(Color.FromArgb(255, 64, 64));
            headerStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);
            PdfStringFormat format2 = new PdfStringFormat();

            //Set the text Alignment
            format2.Alignment = PdfTextAlignment.Left;

            //Set the line Alignment
            format2.LineAlignment = PdfVerticalAlignment.Middle;

            //Set right to left is true

            table.Columns[3].Width = 200;
            table.Columns[3].StringFormat = format2;
            PdfCellStyle defStyle = new PdfCellStyle();
            defStyle.Font = tFont;
            defStyle.BackgroundBrush = PdfBrushes.White;

            // defStyle.BorderPen = borderPen;
            defStyle.StringFormat = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);

            table.Style.HeaderStyle = headerStyle;
            //Show the header row
            table.Style.ShowHeader = true;

            //Repeate header in all the pages
            table.Style.RepeatHeader = true;
            //Set header data from column caption
            table.Style.HeaderSource = PdfHeaderSource.ColumnCaptions;
            //Set layout properties
            PdfLayoutFormat format = new PdfLayoutFormat();
            format.Layout = PdfLayoutType.Paginate;
            table.Style.DefaultStyle = defStyle;
            //Draw light table to the page of PDF document.
            table.Draw(page2, new PointF(10, 110));

            //Saving the PDF to the MemoryStream
            MemoryStream stream = new MemoryStream();

            document.Save(stream);

            //Set the position as '0'.
            stream.Position = 0;

            //Download the PDF document in the browser
            FileStreamResult fileStreamResult = new FileStreamResult(stream, "application/pdf");
            string namepdf = "สรุปรายชื่อนักเรียน.pdf";
            fileStreamResult.FileDownloadName = namepdf;

           // return fileStreamResult;

           return namepdf;
		}
	}
}

