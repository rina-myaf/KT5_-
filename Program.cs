using System;
using System.Windows.Forms;
using BookLibraryApp.Forms;
using BookLibraryApp.Data;
using BookLibraryApp.Models;

namespace BookLibraryApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            InitializeDatabase();
            SeedTestData();

            Application.Run(new MainForm());
        }

        static void InitializeDatabase()
        {
            try
            {
                using (var context = new DatabaseContext())
                {
                    context.Database.CreateIfNotExists();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации базы данных: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        static void SeedTestData()
        {
            try
            {
                using (var context = new DatabaseContext())
                {
                    if (!context.Authors.Any())
                    {
                        var authors = new[]
                        {
                            new Author { FirstName = "Лев", LastName = "Толстой", Biography = "Русский писатель" },
                            new Author { FirstName = "Фёдор", LastName = "Достоевский", Biography = "Русский писатель" },
                            new Author { FirstName = "Александр", LastName = "Пушкин", Biography = "Русский поэт" },
                            new Author { FirstName = "Антон", LastName = "Чехов", Biography = "Русский писатель" },
                            new Author { FirstName = "Иван", LastName = "Тургенев", Biography = "Русский писатель" }
                        };

                        context.Authors.AddRange(authors);
                        context.SaveChanges();
                    }

                    if (!context.Books.Any())
                    {
                        var author = context.Authors.FirstOrDefault(a => a.LastName == "Толстой");
                        if (author != null)
                        {
                            var book = new Book
                            {
                                Title = "Война и мир",
                                ISBN = "978-5-699-12044-3",
                                Year = 1869,
                                Pages = 1300,
                                Description = "Роман-эпопея",
                                AuthorId = author.Id
                            };

                            context.Books.Add(book);
                            context.SaveChanges();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при заполнении тестовых данных: {ex.Message}");
            }
        }
    }
}