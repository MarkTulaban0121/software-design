using System;
using System.Drawing;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab8
{
    public partial class Form1 : Form
    {
        TextBox txtISBN, txtBookDetails;
        Button btnFetchBook;

        public Form1()
        {
            InitializeComponent();
            CreateUI();
        }

        void CreateUI()
        {
            Text = "Lab 8 - API Integration";
            Size = new Size(750, 550);
            StartPosition = FormStartPosition.CenterScreen;

            Label title = new Label
            {
                Text = "Google Books API Integration",
                Font = new Font("Arial", 18, FontStyle.Bold),
                Location = new Point(25, 20),
                AutoSize = true
            };

            Label lblISBN = new Label
            {
                Text = "Enter ISBN:",
                Location = new Point(30, 75),
                AutoSize = true
            };

            txtISBN = new TextBox
            {
                Location = new Point(110, 72),
                Width = 250,
                Text = "9780131103627"
            };

            btnFetchBook = new Button
            {
                Text = "Fetch Book",
                Location = new Point(380, 70),
                Width = 120
            };

            txtBookDetails = new TextBox
            {
                Location = new Point(30, 120),
                Size = new Size(670, 350),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 10)
            };

            Controls.Add(title);
            Controls.Add(lblISBN);
            Controls.Add(txtISBN);
            Controls.Add(btnFetchBook);
            Controls.Add(txtBookDetails);

            btnFetchBook.Click += async (s, e) =>
            {
                string isbn = txtISBN.Text.Trim();
                txtBookDetails.Text = await GetBookInfoFromAPIAsync(isbn);
            };
        }

        async Task<string> GetBookInfoFromAPIAsync(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
                return "Please enter an ISBN first.";

            try
            {
                using HttpClient client = new HttpClient();
                client.Timeout = TimeSpan.FromSeconds(10);

                string url = $"https://www.googleapis.com/books/v1/volumes?q=isbn:{isbn}";
                string response = await client.GetStringAsync(url);

                using JsonDocument document = JsonDocument.Parse(response);
                JsonElement root = document.RootElement;

                int totalItems = root.GetProperty("totalItems").GetInt32();

                if (totalItems == 0)
                    return "No book found for this ISBN.";

                JsonElement volumeInfo = root
                    .GetProperty("items")[0]
                    .GetProperty("volumeInfo");

                string title = volumeInfo.TryGetProperty("title", out JsonElement titleValue)
                    ? titleValue.GetString()
                    : "No title found";

                string publisher = volumeInfo.TryGetProperty("publisher", out JsonElement publisherValue)
                    ? publisherValue.GetString()
                    : "No publisher found";

                string publishedDate = volumeInfo.TryGetProperty("publishedDate", out JsonElement dateValue)
                    ? dateValue.GetString()
                    : "No published date found";

                string authors = "No author found";

                if (volumeInfo.TryGetProperty("authors", out JsonElement authorsValue))
                {
                    authors = "";

                    foreach (JsonElement author in authorsValue.EnumerateArray())
                    {
                        authors += author.GetString() + ", ";
                    }

                    authors = authors.TrimEnd(',', ' ');
                }

                string description = volumeInfo.TryGetProperty("description", out JsonElement descValue)
                    ? descValue.GetString()
                    : "No description found";

                return
                    $"Title: {title}\r\n" +
                    $"Author/s: {authors}\r\n" +
                    $"Publisher: {publisher}\r\n" +
                    $"Published Date: {publishedDate}\r\n\r\n" +
                    $"Description:\r\n{description}";
            }
            catch (HttpRequestException)
            {
                return "API request failed. Please check your internet connection or try again later.";
            }
            catch (TaskCanceledException)
            {
                return "The request timed out. The API may be slow or unavailable.";
            }
            catch (Exception ex)
            {
                return "An error occurred while getting book information: " + ex.Message;
            }
        }
    }
}