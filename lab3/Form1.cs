namespace lab3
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
            this.Text = "Laboratory Exercise 3 - Object-Oriented Design";
            this.Width = 750;
            this.Height = 450;
            this.StartPosition = FormStartPosition.CenterScreen;

            Label title = new Label();
            title.Text = "Bookstore System using OOP";
            title.Left = 30;
            title.Top = 25;
            title.Width = 500;
            title.Height = 35;
            title.Font = new Font("Arial", 16, FontStyle.Bold);
            this.Controls.Add(title);

            btnShowBooks = new Button();
            btnShowBooks.Text = "Show Book Information";
            btnShowBooks.Left = 30;
            btnShowBooks.Top = 80;
            btnShowBooks.Width = 200;
            btnShowBooks.Height = 40;
            btnShowBooks.Click += btnShowBooks_Click;
            this.Controls.Add(btnShowBooks);

            listBoxBooks = new ListBox();
            listBoxBooks.Left = 260;
            listBoxBooks.Top = 80;
            listBoxBooks.Width = 420;
            listBoxBooks.Height = 280;
            this.Controls.Add(listBoxBooks);
        }

        private void btnShowBooks_Click(object sender, EventArgs e)
        {
            listBoxBooks.Items.Clear();

            Book[] books =
            {
                new Book
                {
                    Title = "Basic Programming",
                    Author = "John Doe"
                },
                new Magazine
                {
                    Title = "Tech Monthly",
                    Author = "Jane Smith",
                    IssueNumber = 45
                },
                new Ebook
                {
                    Title = "Learning C#",
                    Author = "Mark Lee",
                    FileSize = 12.5
                },
                new Textbook
                {
                    Title = "Object-Oriented Design",
                    Author = "Alan Brooks",
                    Subject = "Software Design"
                },
                new AudioBook
                {
                    Title = "Clean Code Audio",
                    Author = "Robert Martin",
                    Duration = 8.5,
                    Narrator = "David Allen"
                }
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

        public virtual string GetInfo()
        {
            return $"Book: {Title} by {Author}";
        }
    }

    public class Magazine : Book
    {
        public int IssueNumber { get; set; }

        public override string GetInfo()
        {
            return $"Magazine: {Title} by {Author} - Issue #{IssueNumber}";
        }
    }

    public class Ebook : Book
    {
        public double FileSize { get; set; }

        public override string GetInfo()
        {
            return $"Ebook: {Title} by {Author} - File Size: {FileSize} MB";
        }
    }

    public class Textbook : Book
    {
        public string Subject { get; set; }

        public override string GetInfo()
        {
            return $"Textbook: {Title} by {Author} - Subject: {Subject}";
        }
    }

    public class AudioBook : Book
    {
        public double Duration { get; set; }
        public string Narrator { get; set; }

        public override string GetInfo()
        {
            return $"AudioBook: {Title} by {Author} - {Duration} hours, Narrated by {Narrator}";
        }
    }
}