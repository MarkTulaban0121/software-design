namespace DescendingSort
{
    public partial class Form1 : Form
    {
        private Button btnSort;
        private ListBox listBoxResults;

        public Form1()
        {
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "OOP Descending Sort";
            this.Width = 700;
            this.Height = 400;

            btnSort = new Button();
            btnSort.Text = "Sort Descending";
            btnSort.Width = 150;
            btnSort.Height = 35;
            btnSort.Left = 80;
            btnSort.Top = 70;
            btnSort.Click += btnSort_Click;

            listBoxResults = new ListBox();
            listBoxResults.Width = 320;
            listBoxResults.Height = 180;
            listBoxResults.Left = 280;
            listBoxResults.Top = 70;

            this.Controls.Add(btnSort);
            this.Controls.Add(listBoxResults);
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            DescendingSorter sorter = new DescendingSorter();

            int[] numbers = { 3, 1, 5, 2, 4 };
            int[] sortedNumbers = sorter.SortDescending(numbers);

            listBoxResults.DataSource = null;
            listBoxResults.DataSource = sortedNumbers;
        }
    }

    public class DescendingSorter
    {
        public int[] SortDescending(int[] numbers)
        {
            Array.Sort(numbers);
            Array.Reverse(numbers);
            return numbers;
        }
    }
}