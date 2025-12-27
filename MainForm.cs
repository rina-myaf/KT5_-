using System;
using System.Text;
using System.Windows.Forms;

public partial class MainForm : Form
{
    private readonly DatabaseContext _context;
    private readonly IRepository<Book> _bookRepository;

    public MainForm()
    {
        InitializeComponent();
        _context = new DatabaseContext();
        _bookRepository = new GenericRepository<Book>(_context);

        LoadData();
        InitializeComponents();
    }

    private void InitializeComponents()
    {
        dataGridViewBooks.AutoGenerateColumns = false;
        dataGridViewBooks.Columns.Add("Id", "ID");
        dataGridViewBooks.Columns.Add("Title", "Название");
        dataGridViewBooks.Columns.Add("Author", "Автор");
        dataGridViewBooks.Columns.Add("Year", "Год");

        comboBoxFilter.Items.AddRange(new[] { "Все", "Последние 5 лет", "По автору" });

        dateTimePickerYear.Format = DateTimePickerFormat.Custom;
        dateTimePickerYear.CustomFormat = "yyyy";
        dateTimePickerYear.ShowUpDown = true;

        var fileMenu = new ToolStripMenuItem("Файл");
        fileMenu.DropDownItems.Add("Экспорт в CSV", null, ExportToCsv);
        fileMenu.DropDownItems.Add("Выход", null, (s, e) => Close());

        menuStrip1.Items.Add(fileMenu);

        timerRefresh.Interval = 30000;
        timerRefresh.Tick += (s, e) => LoadData();
        timerRefresh.Start();
    }

    private void LoadData()
    {
        var books = _bookRepository.GetAll()
            .Include(b => b.Author)
            .ToList();

        dataGridViewBooks.DataSource = books;
    }
    private void btnAdd_Click(object sender, EventArgs e)
    {
        var bookForm = new BookForm();
        if (bookForm.ShowDialog() == DialogResult.OK)
        {
            _bookRepository.Add(bookForm.Book);
            _bookRepository.Save();
            LoadData();
        }
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        if (dataGridViewBooks.SelectedRows.Count > 0)
        {
            var bookId = (int)dataGridViewBooks.SelectedRows[0].Cells["Id"].Value;
            var book = _bookRepository.GetById(bookId);

            var bookForm = new BookForm(book);
            if (bookForm.ShowDialog() == DialogResult.OK)
            {
                _bookRepository.Update(bookForm.Book);
                _bookRepository.Save();
                LoadData();
            }
        }
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (dataGridViewBooks.SelectedRows.Count > 0 &&
            MessageBox.Show("Удалить книгу?", "Подтверждение",
            MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            var bookId = (int)dataGridViewBooks.SelectedRows[0].Cells["Id"].Value;
            _bookRepository.Delete(bookId);
            _bookRepository.Save();
            LoadData();
        }
    }

    private void ExportToCsv(object sender, EventArgs e)
    {
        using (var saveDialog = new SaveFileDialog())
        {
            saveDialog.Filter = "CSV файлы|*.csv";
            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                var books = _bookRepository.GetAll().Include(b => b.Author);
                var csvContent = "Title,Author,Year,ISBN\n";

                foreach (var book in books)
                {
                    csvContent += $"{book.Title},{book.Author.FullName},{book.Year},{book.ISBN}\n";
                }

                File.WriteAllText(saveDialog.FileName, csvContent, Encoding.UTF8);
                MessageBox.Show("Данные экспортированы!");
            }
        }
    }
}