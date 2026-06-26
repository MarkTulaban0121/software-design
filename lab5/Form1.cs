using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace lab5
{
    public partial class Form1 : Form
    {
        TextBox txtAuthorName, txtBookTitle, txtBookID, txtSearchAuthor;
        Button btnAddBook, btnShowBooks, btnUpdateBook, btnDeleteBook, btnSearchAuthor;
        ListBox lstBooks;

        public Form1()
        {
            InitializeComponent();
            CreateGUI();
        }

        void CreateGUI()
        {
            this.Text = "Lab 5 - Bookstore Database System";
            this.Width = 700;
            this.Height = 500;

            Label lblAuthor = new Label() { Text = "Author Name:", Left = 30, Top = 30, Width = 100 };
            txtAuthorName = new TextBox() { Left = 140, Top = 25, Width = 200 };

            Label lblTitle = new Label() { Text = "Book Title:", Left = 30, Top = 70, Width = 100 };
            txtBookTitle = new TextBox() { Left = 140, Top = 65, Width = 200 };

            Label lblID = new Label() { Text = "Book ID:", Left = 30, Top = 110, Width = 100 };
            txtBookID = new TextBox() { Left = 140, Top = 105, Width = 200 };

            Label lblSearch = new Label() { Text = "Search Author:", Left = 30, Top = 150, Width = 100 };
            txtSearchAuthor = new TextBox() { Left = 140, Top = 145, Width = 200 };

            btnAddBook = new Button() { Text = "Add Book", Left = 380, Top = 25, Width = 130 };
            btnShowBooks = new Button() { Text = "Show Books", Left = 380, Top = 65, Width = 130 };
            btnUpdateBook = new Button() { Text = "Update Book", Left = 380, Top = 105, Width = 130 };
            btnDeleteBook = new Button() { Text = "Delete Book", Left = 520, Top = 105, Width = 130 };
            btnSearchAuthor = new Button() { Text = "Search Author", Left = 380, Top = 145, Width = 130 };

            lstBooks = new ListBox() { Left = 30, Top = 200, Width = 620, Height = 220 };

            this.Controls.AddRange(new Control[]
            {
                lblAuthor, txtAuthorName, lblTitle, txtBookTitle,
                lblID, txtBookID, lblSearch, txtSearchAuthor,
                btnAddBook, btnShowBooks, btnUpdateBook,
                btnDeleteBook, btnSearchAuthor, lstBooks
            });

            btnAddBook.Click += BtnAddBook_Click;
            btnShowBooks.Click += BtnShowBooks_Click;
            btnUpdateBook.Click += BtnUpdateBook_Click;
            btnDeleteBook.Click += BtnDeleteBook_Click;
            btnSearchAuthor.Click += BtnSearchAuthor_Click;
        }

        void BtnAddBook_Click(object sender, EventArgs e)
        {
            using (var db = new BookstoreContext())
            {
                var author = new Author { Name = txtAuthorName.Text };
                var book = new Book { Title = txtBookTitle.Text, Author = author };

                db.Authors.Add(author);
                db.Books.Add(book);
                db.SaveChanges();

                MessageBox.Show("Book added successfully!");
                ShowBooks();
            }
        }

        void BtnShowBooks_Click(object sender, EventArgs e)
        {
            ShowBooks();
        }

        void ShowBooks()
        {
            lstBooks.Items.Clear();

            using (var db = new BookstoreContext())
            {
                var books = db.Books.Include("Author").ToList();

                foreach (var book in books)
                {
                    lstBooks.Items.Add($"{book.BookID} - {book.Title} by {book.Author.Name}");
                }
            }
        }

        void BtnUpdateBook_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBookID.Text, out int id))
            {
                MessageBox.Show("Please enter a valid Book ID.");
                return;
            }

            using (var db = new BookstoreContext())
            {
                var book = db.Books.Include("Author").FirstOrDefault(b => b.BookID == id);

                if (book == null)
                {
                    MessageBox.Show("Book not found.");
                    return;
                }

                book.Title = txtBookTitle.Text;
                book.Author.Name = txtAuthorName.Text;
                db.SaveChanges();

                MessageBox.Show("Book updated successfully!");
                ShowBooks();
            }
        }

        void BtnDeleteBook_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBookID.Text, out int id))
            {
                MessageBox.Show("Please enter a valid Book ID.");
                return;
            }

            using (var db = new BookstoreContext())
            {
                var book = db.Books.FirstOrDefault(b => b.BookID == id);

                if (book == null)
                {
                    MessageBox.Show("Book not found.");
                    return;
                }

                db.Books.Remove(book);
                db.SaveChanges();

                MessageBox.Show("Book deleted successfully!");
                ShowBooks();
            }
        }

        void BtnSearchAuthor_Click(object sender, EventArgs e)
        {
            lstBooks.Items.Clear();

            using (var db = new BookstoreContext())
            {
                var books = db.Books
                    .Include("Author")
                    .Where(b => b.Author.Name.Contains(txtSearchAuthor.Text))
                    .ToList();

                foreach (var book in books)
                {
                    lstBooks.Items.Add($"{book.BookID} - {book.Title} by {book.Author.Name}");
                }
            }
        }
    }

    public class Author
    {
        public int AuthorID { get; set; }
        public string Name { get; set; }
        public virtual ICollection<Book> Books { get; set; }
    }

    public class Book
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public int AuthorID { get; set; }
        public virtual Author Author { get; set; }
    }

    public class BookstoreContext : DbContext
    {
        public BookstoreContext() : base(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=BookstoreDB;Integrated Security=True")
        {
        }

        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
    }
}