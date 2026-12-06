using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Reporting.WinForms;
using System.Reflection;
using System.Drawing.Printing;
using System.IO;
using System.Drawing.Imaging;
using System.Drawing;
using System.Windows.Forms;
using Library.AppCore.LoadControls;

namespace ClinicManagement.DUI.PRINTS
{
    public static class PrintReport
    {

        private static int m_currentPageIndex;
        private static IList<Stream> m_streams;

        private static Stream CreateStream(string name,
          string fileNameExtension, Encoding encoding,
          string mimeType, bool willSeek)
        {
            string file_name = name + DateTime.Now.Ticks.ToString() + "." + fileNameExtension;

            Stream stream = new FileStream(Application.StartupPath + "\\Temp\\" + file_name, FileMode.Create);
            m_streams.Add(stream);
            return stream;
        }

        private static void Export(LocalReport report, BO.MD.Report pageSettings, bool print = true)
        {
            string deviceInfo =
                $@"<DeviceInfo>
                    <OutputFormat>EMF</OutputFormat>
                    <PageWidth>{pageSettings.SizeWidth.ToString()}mm</PageWidth>
                    <PageHeight>{pageSettings.SizeHeigth.ToString()}mm</PageHeight>
                    <MarginTop>{pageSettings.MarginTop.ToString()}mm</MarginTop>
                    <MarginLeft>{pageSettings.MarginLeft.ToString()}mm</MarginLeft>
                    <MarginRight>{pageSettings.MarginRigth.ToString()}mm</MarginRight>
                    <MarginBottom>{pageSettings.MarginBottom.ToString()}mm</MarginBottom>
                </DeviceInfo>";
            Warning[] warnings;
            m_streams = new List<Stream>();
            report.Render("Image", deviceInfo, CreateStream,
               out warnings);
            foreach (Stream stream in m_streams)
                stream.Position = 0;

            if (print)
            {
                Print(pageSettings);
            }
        }


        // Handler for PrintPageEvents
        private static void PrintPage(object sender, PrintPageEventArgs ev)
        {
            Metafile pageImage = new
               Metafile(m_streams[m_currentPageIndex]);

            // Adjust rectangular area with printer margins.
            Rectangle adjustedRect = new Rectangle(
                ev.PageBounds.Left - (int)ev.PageSettings.HardMarginX,
                ev.PageBounds.Top - (int)ev.PageSettings.HardMarginY,
                ev.PageBounds.Width,
                ev.PageBounds.Height);

            // Draw a white background for the report
            ev.Graphics.FillRectangle(Brushes.White, adjustedRect);

            // Draw the report content
            ev.Graphics.DrawImage(pageImage, adjustedRect);

            // Prepare for the next page. Make sure we haven't hit the end.
            m_currentPageIndex++;
            ev.HasMorePages = (m_currentPageIndex < m_streams.Count);
        }

        private static void Print(BO.MD.Report report)
        {
            if (m_streams == null || m_streams.Count == 0)
                throw new Exception("Error: no stream to print.");
            PrintDocument printDoc = new PrintDocument();
            if (!printDoc.PrinterSettings.IsValid)
            {
                throw new Exception("Error: cannot find the default printer.");
            }
            else
            {
                printDoc.PrinterSettings.Copies = (short)report.Copies;
                printDoc.PrinterSettings.PrinterName = report.PrinterName;
                printDoc.DefaultPageSettings.Landscape = report.Landscape;
                //printDoc.PrinterSettings.siz = new System.Drawing.Printing.PaperSize(report.PageSize, (int)report.PixelWidth, (int)report.PixelHeigth);
                printDoc.PrintPage += new PrintPageEventHandler(PrintPage);
                m_currentPageIndex = 0;
                printDoc.Print();
            }
        }

        public static void PrintToPrinter(this LocalReport report, BO.MD.Report objReport)
        {
            try
            {
                Export(report, objReport);
            }
            catch (Exception ex)
            {
                MessageBoxObject.MessagesError(null, $"Lỗi in phiếu:\n{ex.Message}");
            }
        }

        private static void DisposePrint()
        {
            if (m_streams != null)
            {
                foreach (Stream stream in m_streams)
                    stream.Close();
                m_streams = null;
            }
        }
    }
}