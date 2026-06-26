using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab9
{
    public partial class Form1 : Form
    {
        TextBox txtSearch;
        Button btnSearch;
        ListBox listResults;

        public Form1()
        {
            InitializeComponent();
            CreateUI();
        }

        void CreateUI()
        {
            Text = "Lab 9 - Data Mining and Visualization from API";
            Size = new Size(800, 550);
            StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label
            {
                Text = "Google Books Data Mining and Visualization",
                Font = new Font("Arial", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };

            Label lblSearch = new Label
            {
                Text = "Search Title:",
                Location = new Point(25, 70),
                AutoSize = true
            };

            txtSearch = new TextBox
            {
                Location = new Point(120, 67),
                Width = 250,
                Text = "programming"
            };

            btnSearch = new Button
            {
                Text = "Mine and Visualize Data",
                Location = new Point(390, 65),
                Width = 180
            };

            listResults = new ListBox
            {
                Location = new Point(25, 115),
                Size = new Size(730, 360)
            };

            Controls.Add(lblTitle);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(btnSearch);
            Controls.Add(listResults);

            btnSearch.Click += async (s, e) => await MineBookDataAsync();
        }

        async Task MineBookDataAsync()
        {
            listResults.Items.Clear();
            btnSearch.Enabled = false;
            btnSearch.Text = "Loading...";

            try
            {
                using HttpClient client = new HttpClient();

                string query = Uri.EscapeDataString(txtSearch.Text);
                string url = $"https://www.googleapis.com/books/v1/volumes?q={query}&maxResults=20";

                string response = await client.GetStringAsync(url);

                using JsonDocument doc = JsonDocument.Parse(response);
                JsonElement root = doc.RootElement;

                Dictionary<string, int> categoryCounts = new Dictionary<string, int>();
                Dictionary<string, int> yearCounts = new Dictionary<string, int>();

                if (root.TryGetProperty("items", out JsonElement items))
                {
                    foreach (JsonElement item in items.EnumerateArray())
                    {
                        JsonElement info = item.GetProperty("volumeInfo");

                        if (info.TryGetProperty("categories", out JsonElement categories))
                        {
                            foreach (JsonElement category in categories.EnumerateArray())
                            {
                                string cat = category.GetString();

                                if (categoryCounts.ContainsKey(cat))
                                    categoryCounts[cat]++;
                                else
                                    categoryCounts[cat] = 1;
                            }
                        }

                        if (info.TryGetProperty("publishedDate", out JsonElement date))
                        {
                            string year = date.GetString();

                            if (!string.IsNullOrWhiteSpace(year) && year.Length >= 4)
                            {
                                year = year.Substring(0, 4);

                                if (yearCounts.ContainsKey(year))
                                    yearCounts[year]++;
                                else
                                    yearCounts[year] = 1;
                            }
                        }
                    }
                }

                listResults.Items.Add("BOOK CATEGORY TRENDS:");
                foreach (var category in categoryCounts)
                {
                    listResults.Items.Add($"{category.Key} - {category.Value} book(s)");
                }

                listResults.Items.Add("");
                listResults.Items.Add("PUBLICATION YEAR TRENDS:");
                foreach (var year in yearCounts.OrderBy(x => x.Key))
                {
                    listResults.Items.Add($"{year.Key} - {year.Value} book(s)");
                }

                MessageBox.Show("Data mining and visualization completed!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

            btnSearch.Enabled = true;
            btnSearch.Text = "Mine and Visualize Data";
        }
    }
}