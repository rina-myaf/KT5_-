using System;
using System.Linq;
using System.Windows.Forms;
using BookLibraryApp.Data;
using BookLibraryApp.Models;

namespace BookLibraryApp.Forms
{
    public partial class ReportForm : Form
    {
        private DatabaseContext _context;

        public ReportForm()
        {
            InitializeComponent();
            _context = new DatabaseContext();
            LoadReportData();
        }

        private void LoadReportData()
        {
            var reportData = _context.Authors
                .Select(a => new
                {
                    Author = a.GetFullName(),
                    BookCount = a.Books.Count,
                    OldestBook = a.Books.Min(b => (int?)b.Year) ?? 0,
                    NewestBook = a.Books.Max(b => (int?)b.Year) ?? 0,
                    TotalPages = a.Books.Sum(b => (int?)b.Pages) ?? 0
                })
                .OrderByDescending(x => x.BookCount)
                .ToList();

            dataGridViewReport.DataSource = reportData;
            UpdateChart(reportData);
            UpdateSummary(reportData);
        }

        private void UpdateChart(System.Collections.IList reportData)
        {
            chartAuthors.Series["Books"].Points.Clear();

            foreach (dynamic item in reportData)
            {
                chartAuthors.Series["Books"].Points.AddXY(item.Author, item.BookCount);
            }
        }

        private void UpdateSummary(System.Collections.IList reportData)
        {
            int totalBooks = 0;
            int totalAuthors = reportData.Count;
            int totalPages = 0;

            foreach (dynamic item in reportData)
            {
                totalBooks += item.BookCount;
                totalPages += item.TotalPages;
            }

            lblSummary.Text = $"Всего авторов: {totalAuthors} | Всего книг: {totalBooks} | Всего страниц: {totalPages}";
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            using (var saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "CSV файлы|*.csv|TXT файлы|*.txt";
                saveDialog.FileName = $"report_{DateTime.Now:yyyyMMdd_HHmm}";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportToCsv(saveDialog.FileName);
                    MessageBox.Show("Отчет успешно экспортирован!", "Экспорт",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void ExportToCsv(string filePath)
        {
            var reportData = dataGridViewReport.DataSource as System.Collections.IList;

            using (var writer = new System.IO.StreamWriter(filePath, false, System.Text.Encoding.UTF8))
            {
                writer.WriteLine("Автор;Кол-во книг;Старейшая книга;Новейшая книга;Всего страниц");

                foreach (dynamic item in reportData)
                {
                    writer.WriteLine($"{item.Author};{item.BookCount};{item.OldestBook};{item.NewestBook};{item.TotalPages}");
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadReportData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}