using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab7
{
    public partial class Form1 : Form
    {
        List<Book> books = new List<Book>();
        int currentPage = 1;
        int pageSize = 10;

        ListBox listBoxBooks;
        Label lblPageNumber;
        TextBox txtSearch;
        Button btnPreviousPage, btnNextPage, btnExport, btnImport, btnSearch;

        public Form1()
        {
            InitializeComponent();
            CreateUI();
            GenerateSampleBooks();
            _ = LoadPageAsync();
        }

        void CreateUI()
        {
            Text = "Lab 7 - Advanced Async Programming";
            Size = new Size(760, 560);
            StartPosition = FormStartPosition.CenterScreen;

            Label title = new Label
            {
                Text = "Async Pagination and File I/O",
                Font = new Font("Arial", 18, FontStyle.Bold),
                Location = new Point(25, 20),
                AutoSize = true
            };

            lblPageNumber = new Label
            {
                Text = "Page 1",
                Location = new Point(30, 70),
                AutoSize = true,
                Font = new Font("Arial", 11, FontStyle.Bold)
            };

            btnPreviousPage = new Button { Text = "Previous Page", Location = new Point(120, 65), Width = 120 };
            btnNextPage = new Button { Text = "Next Page", Location = new Point(250, 65), Width = 120 };

            txtSearch = new TextBox { Location = new Point(30, 110), Width = 250 };
            btnSearch = new Button { Text = "Search Async", Location = new Point(290, 108), Width = 120 };

            btnExport = new Button { Text = "Export Books", Location = new Point(430, 108), Width = 120 };
            btnImport = new Button { Text = "Import Books", Location = new Point(560, 108), Width = 120 };

            listBoxBooks = new ListBox
            {
                Location = new Point(30, 155),
                Size = new Size(680, 330),
                Font = new Font("Consolas", 10)
            };

            Controls.AddRange(new Control[]
            {
                title, lblPageNumber, btnPreviousPage, btnNextPage,
                txtSearch, btnSearch, btnExport, btnImport, listBoxBooks
            });

            btnPreviousPage.Click += async (s, e) =>
            {
                if (currentPage > 1)
                {
                    currentPage--;
                    await LoadPageAsync();
                }
            };

            btnNextPage.Click += async (s, e) =>
            {
                int maxPage = (int)Math.Ceiling((double)books.Count / pageSize);
                if (currentPage < maxPage)
                {
                    currentPage++;
                    await LoadPageAsync();
                }
            };

            btnSearch.Click += async (s, e) => await SearchBooksAsync();
            btnExport.Click += async (s, e) => await ExportBooksAsync();
            btnImport.Click += async (s, e) => await ImportBooksAsync();
        }

        void GenerateSampleBooks()
        {
            for (int i = 1; i <= 35; i++)
            {
                books.Add(new Book
                {
                    BookID = i,
                    Title = "Book Title " + i,
                    AuthorName = "Author " + i
                });
            }
        }

        async Task LoadPageAsync()
        {
            try
            {
                await Task.Delay(300);

                listBoxBooks.Items.Clear();

                var pageBooks = books
                    .Skip((currentPage - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                foreach (Book book in pageBooks)
                {
                    listBoxBooks.Items.Add(book.GetInfo());
                }

                int maxPage = Math.Max(1, (int)Math.Ceiling((double)books.Count / pageSize));
                lblPageNumber.Text = $"Page {currentPage} of {maxPage}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading page: " + ex.Message);
            }
        }

        async Task SearchBooksAsync()
        {
            try
            {
                await Task.Delay(300);

                string keyword = txtSearch.Text.ToLower();

                var results = books
                    .Where(b => b.Title.ToLower().Contains(keyword))
                    .ToList();

                listBoxBooks.Items.Clear();

                foreach (Book book in results)
                {
                    listBoxBooks.Items.Add(book.GetInfo());
                }

                if (results.Count == 0)
                {
                    listBoxBooks.Items.Add("No matching books found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error: " + ex.Message);
            }
        }

        async Task ExportBooksAsync()
        {
            try
            {
                string filePath = "books_export.txt";

                var lines = books.Select(b => $"{b.BookID},{b.Title},{b.AuthorName}");

                await File.WriteAllLinesAsync(filePath, lines);

                MessageBox.Show("Books exported successfully to books_export.txt");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export error: " + ex.Message);
            }
        }

        async Task ImportBooksAsync()
        {
            try
            {
                string filePath = "books_export.txt";

                if (!File.Exists(filePath))
                {
                    MessageBox.Show("No exported file found.");
                    return;
                }

                string[] lines = await File.ReadAllLinesAsync(filePath);

                books.Clear();

                foreach (string line in lines)
                {
                    string[] parts = line.Split(',');

                    if (parts.Length == 3)
                    {
                        books.Add(new Book
                        {
                            BookID = int.Parse(parts[0]),
                            Title = parts[1],
                            AuthorName = parts[2]
                        });
                    }
                }

                currentPage = 1;
                await LoadPageAsync();

                MessageBox.Show("Books imported successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Import error: " + ex.Message);
            }
        }
    }

    public class Book
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public string AuthorName { get; set; }

        public string GetInfo()
        {
            return $"ID: {BookID} | Title: {Title} | Author: {AuthorName}";
        }
    }
}