using System;
using System.Linq;
using System.Windows.Forms;
using BookLibraryApp.Models;
using BookLibraryApp.Data;

namespace BookLibraryApp.Forms
{
    public partial class BookForm : Form
    {
        private DatabaseContext _context;
        public Book CurrentBook { get; private set; }
        private bool _isEditMode;

        public BookForm()
        {
            InitializeComponent();
            _context = new DatabaseContext();
            _isEditMode = false;
            CurrentBook = new Book();
            LoadAuthors();
        }

        public BookForm(Book book) : this()
        {
            _isEditMode = true;
            CurrentBook = book;
            LoadBookData();
            this.Text = "Редактирование книги";
            btnSave.Text = "Сохранить";
        }

        private void LoadAuthors()
        {
            var authors = _context.Authors.OrderBy(a => a.LastName).ToList();
            comboBoxAuthor.DataSource = authors;
            comboBoxAuthor.DisplayMember = "FullName";
            comboBoxAuthor.ValueMember = "Id";
        }

        private void LoadBookData()
        {
            textBoxTitle.Text = CurrentBook.Title;
            textBoxISBN.Text = CurrentBook.ISBN;
            numericYear.Value = CurrentBook.Year;
            numericPages.Value = CurrentBook.Pages;
            textBoxDescription.Text = CurrentBook.Description;
            comboBoxAuthor.SelectedValue = CurrentBook.AuthorId;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            SaveBookData();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(textBoxTitle.Text))
            {
                MessageBox.Show("Введите название книги", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (comboBoxAuthor.SelectedValue == null)
            {
                MessageBox.Show("Выберите автора", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void SaveBookData()
        {
            CurrentBook.Title = textBoxTitle.Text.Trim();
            CurrentBook.ISBN = textBoxISBN.Text.Trim();
            CurrentBook.Year = (int)numericYear.Value;
            CurrentBook.Pages = (int)numericPages.Value;
            CurrentBook.Description = textBoxDescription.Text.Trim();
            CurrentBook.AuthorId = (int)comboBoxAuthor.SelectedValue;

            if (!_isEditMode)
            {
                _context.Books.Add(CurrentBook);
            }

            _context.SaveChanges();
        }
    }
}