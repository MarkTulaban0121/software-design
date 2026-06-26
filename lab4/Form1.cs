namespace lab4
{
    public partial class Form1 : Form
    {
        private Button btnShowBooks;
        private ListBox listBoxBooks;

        public Form1()
        {
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "Lab 4 - Software Testing and Quality";
            this.Width = 800;
            this.Height = 450;
            this.StartPosition = FormStartPosition.CenterScreen;

            btnShowBooks = new Button();
            btnShowBooks.Text = "Show Book Info";
            btnShowBooks.Left = 40;
            btnShowBooks.Top = 40;
            btnShowBooks.Width = 180;
            btnShowBooks.Height = 40;
            btnShowBooks.Click += btnShowBooks_Click;
            this.Controls.Add(btnShowBooks);

            listBoxBooks = new ListBox();
            listBoxBooks.Left = 250;
            listBoxBooks.Top = 40;
            listBoxBooks.Width = 450;
            listBoxBooks.Height = 280;
            this.Controls.Add(listBoxBooks);
        }

        private void btnShowBooks_Click(object sender, EventArgs e)
        {
            listBoxBooks.Items.Clear();

            Book[] books =
            {
                new Book("Generic Book", "John Smith"),
                new Magazine("Tech Weekly", "Jane Doe", 12),
                new Ebook("Learn C#", "Mark Jones", 5),
                new Textbook("OOP Guide", "Alan Brooks", "Software Design")
            };

            foreach (Book book in books)
            {
                listBoxBooks.Items.Add(book.GetInfo());
            }
        }
    }

    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }

        public Book(string title, string author)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty.");

            if (string.IsNullOrWhiteSpace(author))
                throw new ArgumentException("Author cannot be empty.");

            Title = title;
            Author = author;
        }

        public virtual string GetInfo()
        {
            return $"{Title} by {Author}";
        }
    }

    public class Magazine : Book
    {
        public int IssueNumber { get; set; }

        public Magazine(string title, string author, int issueNumber)
            : base(title, author)
        {
            if (issueNumber <= 0)
                throw new ArgumentException("Issue number must be positive.");

            IssueNumber = issueNumber;
        }

        public override string GetInfo()
        {
            return $"{Title} - Issue {IssueNumber}";
        }
    }

    public class Ebook : Book
    {
        public double FileSizeMB { get; set; }

        public Ebook(string title, string author, double fileSizeMB)
            : base(title, author)
        {
            if (fileSizeMB <= 0)
                throw new ArgumentException("File size must be positive.");

            FileSizeMB = fileSizeMB;
        }

        public override string GetInfo()
        {
            return $"{Title} (Ebook, {FileSizeMB}MB)";
        }
    }

    public class Textbook : Book
    {
        public string Subject { get; set; }

        public Textbook(string title, string author, string subject)
            : base(title, author)
        {
            if (string.IsNullOrWhiteSpace(subject))
                throw new ArgumentException("Subject cannot be empty.");

            Subject = subject;
        }

        public override string GetInfo()
        {
            return $"{Title} - Subject: {Subject}";
        }
    }
}