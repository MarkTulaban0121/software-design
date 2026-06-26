using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace lab9
{
    public partial class Form1 : Form
    {
        TextBox txtSearchTitle;
        Button btnSearchBooks;
        Chart chartCategories;
        Chart chartYears;

        public Form1()
        {
            InitializeComponent();
            CreateUI();
        }

        void CreateUI()
        {
            Text = "Lab 9 - Data Mining and Visualization from API";
            Size = new Size(950, 650);
            StartPosition = FormStartPosition.CenterScreen;

            Label title = new Label
            {
                Text = "Google Books Data Mining and Visualization",
                Font = new Font("Arial", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };

            Label lblSearch = new Label
            {
                Text = "Search Book Title:",
                Location = new Point(25, 70),
                AutoSize = true
            };

            txtSearchTitle = new TextBox
            {
                Location = new Point(140, 67),
                Width = 250,
                Text = "programming"
            };

            btnSearchBooks = new Button
            {
                Text = "Search and Visualize",
                Location = new Point(410, 65),
                Width = 160
            };

            chartCategories = new Chart
            {
                Location = new Point(25, 120),
                Size = new Size(420, 430)
            };

            chartYears = new Chart
            {
                Location = new Point(480, 120),
                Size = new Size(420, 430)
            };

            chartCategories.ChartAreas.Add(new ChartArea("CategoryArea"));
            chartYears.ChartAreas.Add(new ChartArea("YearArea"));

            chartCategories.Titles.Add("Book Categories");
            chartYears.Titles.Add("Publication Year Trends");

            Controls.Add(title);
            Controls.Add(lblSearch);
            Controls.Add(txtSearchTitle);
            Controls.Add(btnSearchBooks);
            Controls.Add(chartCategories);
            Controls.Add(chartYears);

            btnSearchBooks.Click += async (s, e) =>
            {
                btnSearchBooks.Enabled = false;
                btnSearchBooks.Text = "Loading...";

                var books = await FetchBooksAsync(txtSearchTitle.Text.Trim());

                DisplayCategoryChart(GetCategoryCounts(books));
                DisplayYearChart(GetYearCounts(books));

                btnSearchBooks.Enabled = true;
                btnSearchBooks.Text = "Search and Visualize";
            };
        }

        async Task<List<BookInfo>> FetchBooksAsync(string query)
        {
            List<BookInfo> books = new List<BookInfo>();

            if (string.IsNullOrWhiteSpace(query))
            {
                MessageBox.Show("Please enter a book title or keyword.");
                return books;
            }

            try
            {
                using HttpClient client = new HttpClient();
                client.Timeout = TimeSpan.FromSeconds(10);

                string url = "https://www.googleapis.com/books/v1/volumes?q=" +
                             Uri.EscapeDataString(query) + "&maxResults=40";

                string response = await client.GetStringAsync(url);

                using JsonDocument document = JsonDocument.Parse(response);
                JsonElement root = document.RootElement;

                if (!root.TryGetProperty("items", out JsonElement items))
                {
                    MessageBox.Show("No books found.");
                    return books;
                }

                foreach (JsonElement item in items.EnumerateArray())
                {
                    JsonElement info = item.GetProperty("volumeInfo");

                    BookInfo book = new BookInfo();

                    if (info.TryGetProperty("categories", out JsonElement categories))
                    {
                        foreach (JsonElement category in categories.EnumerateArray())
                        {
                            book.Categories.Add(category.GetString());
                        }
                    }

                    if (info.TryGetProperty("publishedDate", out JsonElement date))
                    {
                        string publishedDate = date.GetString();

                        if (!string.IsNullOrWhiteSpace(publishedDate) && publishedDate.Length >= 4)
                        {
                            if (int.TryParse(publishedDate.Substring(0, 4), out int year))
                            {
                                book.Year = year;
                            }
                        }
                    }

                    books.Add(book);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while fetching API data: " + ex.Message);
            }

            return books;
        }

        Dictionary<string, int> GetCategoryCounts(List<BookInfo> books)
        {
            Dictionary<string, int> categoryCounts = new Dictionary<string, int>();

            foreach (BookInfo book in books)
            {
                foreach (string category in book.Categories)
                {
                    if (categoryCounts.ContainsKey(category))
                        categoryCounts[category]++;
                    else
                        categoryCounts[category] = 1;
                }
            }

            return categoryCounts;
        }

        Dictionary<int, int> GetYearCounts(List<BookInfo> books)
        {
            Dictionary<int, int> yearCounts = new Dictionary<int, int>();

            foreach (BookInfo book in books)
            {
                if (book.Year > 0)
                {
                    if (yearCounts.ContainsKey(book.Year))
                        yearCounts[book.Year]++;
                    else
                        yearCounts[book.Year] = 1;
                }
            }

            return yearCounts;
        }

        void DisplayCategoryChart(Dictionary<string, int> categoryCounts)
        {
            chartCategories.Series.Clear();

            Series series = new Series("Categories");
            series.ChartType = SeriesChartType.Pie;

            foreach (var item in categoryCounts.Take(8))
            {
                series.Points.AddXY(item.Key, item.Value);
            }

            chartCategories.Series.Add(series);
        }

        void DisplayYearChart(Dictionary<int, int> yearCounts)
        {
            chartYears.Series.Clear();

            Series series = new Series("Years");
            series.ChartType = SeriesChartType.Column;

            foreach (var item in yearCounts.OrderBy(x => x.Key))
            {
                series.Points.AddXY(item.Key.ToString(), item.Value);
            }

            chartYears.Series.Add(series);
        }
    }

    public class BookInfo
    {
        public List<string> Categories { get; set; } = new List<string>();
        public int Year { get; set; }
    }
}