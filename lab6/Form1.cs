using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab6
{
    public partial class Form1 : Form
    {
        TextBox txtAuthorName, txtBookTitle, txtBookID, txtSearch;
        Button btnAddBook, btnFetchBooks, btnUpdateBook, btnDeleteBook, btnSearch;
        ListBox listBoxBooks;
        ProgressBar progressBar;

        List<Book> books = new List<Book>();
        int nextId = 1;

        public Form1()
        {
            InitializeComponent();
            CreateUI();
        }

        void CreateUI()
        {
            Text = "Lab 6 - Event-Driven and Concurrent Programming";
            Size = new Size(760, 560);
            StartPosition = FormStartPosition.CenterScreen;

            Label title = new Label
            {
                Text = "Bookstore Async System",
                Font = new Font("Arial", 18, FontStyle.Bold),
                Location = new Point(25, 20),
                AutoSize = true
            };

            Label lblAuthor = new Label { Text = "Author Name:", Location = new Point(30, 75), AutoSize = true };
            txtAuthorName = new TextBox { Location = new Point(140, 72), Width = 220 };

            Label lblBook = new Label { Text = "Book Title:", Location = new Point(30, 110), AutoSize = true };
            txtBookTitle = new TextBox { Location = new Point(140, 107), Width = 220 };

            Label lblID = new Label { Text = "Book ID:", Location = new Point(30, 145), AutoSize = true };
            txtBookID = new TextBox { Location = new Point(140, 142), Width = 220 };

            Label lblSearch = new Label { Text = "Search Title:", Location = new Point(30, 180), AutoSize = true };
            txtSearch = new TextBox { Location = new Point(140, 177), Width = 220 };

            btnAddBook = new Button { Text = "Add Book Async", Location = new Point(400, 70), Width = 150 };
            btnFetchBooks = new Button { Text = "Fetch Books Async", Location = new Point(560, 70), Width = 150 };
            btnUpdateBook = new Button { Text = "Update Book Async", Location = new Point(400, 110), Width = 150 };
            btnDeleteBook = new Button { Text = "Delete Book Async", Location = new Point(560, 110), Width = 150 };
            btnSearch = new Button { Text = "Search Async", Location = new Point(400, 150), Width = 150 };

            progressBar = new ProgressBar { Location = new Point(30, 220), Width = 680, Height = 25 };

            listBoxBooks = new ListBox
            {
                Location = new Point(30, 265),
                Size = new Size(680, 220),
                Font = new Font("Consolas", 10)
            };

            Controls.AddRange(new Control[]
            {
                title, lblAuthor, txtAuthorName, lblBook, txtBookTitle,
                lblID, txtBookID, lblSearch, txtSearch,
                btnAddBook, btnFetchBooks, btnUpdateBook, btnDeleteBook,
                btnSearch, progressBar, listBoxBooks
            });

            btnAddBook.Click += async (s, e) => await AddBookAsync();
            btnFetchBooks.Click += async (s, e) => await FetchBooksAsync();
            btnUpdateBook.Click += async (s, e) => await UpdateBookAsync();
            btnDeleteBook.Click += async (s, e) => await DeleteBookAsync();
            btnSearch.Click += async (s, e) => await SearchBooksAsync();
        }

        async Task ShowProgressAsync()
        {
            progressBar.Value = 0;
            for (int i = 0; i <= 100; i += 20)
            {
                progressBar.Value = i;
                await Task.Delay(120);
            }
        }

        async Task AddBookAsync()
        {
            if (txtAuthorName.Text == "" || txtBookTitle.Text == "")
            {
                MessageBox.Show("Please enter both author name and book title.");
                return;
            }

            await ShowProgressAsync();

            books.Add(new Book
            {
                BookID = nextId++,
                Title = txtBookTitle.Text,
                AuthorName = txtAuthorName.Text
            });

            MessageBox.Show("Book added successfully using async operation.");
            await FetchBooksAsync();
        }

        async Task FetchBooksAsync()
        {
            await ShowProgressAsync();

            listBoxBooks.Items.Clear();

            if (books.Count == 0)
            {
                listBoxBooks.Items.Add("No books available yet.");
                return;
            }

            foreach (Book book in books)
            {
                listBoxBooks.Items.Add(book.GetInfo());
            }
        }

        async Task UpdateBookAsync()
        {
            if (!int.TryParse(txtBookID.Text, out int id))
            {
                MessageBox.Show("Enter a valid Book ID.");
                return;
            }

            await ShowProgressAsync();

            Book book = books.FirstOrDefault(b => b.BookID == id);

            if (book == null)
            {
                MessageBox.Show("Book not found.");
                return;
            }

            book.Title = txtBookTitle.Text;
            book.AuthorName = txtAuthorName.Text;

            MessageBox.Show("Book updated asynchronously.");
            await FetchBooksAsync();
        }

        async Task DeleteBookAsync()
        {
            if (!int.TryParse(txtBookID.Text, out int id))
            {
                MessageBox.Show("Enter a valid Book ID.");
                return;
            }

            await ShowProgressAsync();

            Book book = books.FirstOrDefault(b => b.BookID == id);

            if (book == null)
            {
                MessageBox.Show("Book not found.");
                return;
            }

            books.Remove(book);
            MessageBox.Show("Book deleted asynchronously.");
            await FetchBooksAsync();
        }

        async Task SearchBooksAsync()
        {
            await ShowProgressAsync();

            string search = txtSearch.Text.ToLower();
            var results = books.Where(b => b.Title.ToLower().Contains(search)).ToList();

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