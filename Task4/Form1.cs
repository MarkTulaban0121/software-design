namespace Task4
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
            this.Text = "OOP Sort";
            this.Width = 700;
            this.Height = 400;

            btnSort = new Button();
            btnSort.Text = "Sort";
            btnSort.Width = 130;
            btnSort.Height = 35;
            btnSort.Left = 80;
            btnSort.Top = 70;
            btnSort.Click += btnSort_Click;

            listBoxResults = new ListBox();
            listBoxResults.Width = 320;
            listBoxResults.Height = 180;
            listBoxResults.Left = 260;
            listBoxResults.Top = 70;

            this.Controls.Add(btnSort);
            this.Controls.Add(listBoxResults);
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            Sorter sorter = new Sorter();

            int[] numbers = { 3, 1, 5, 2, 4 };
            int[] sortedNumbers = sorter.SortNumbers(numbers);

            listBoxResults.DataSource = null;
            listBoxResults.DataSource = sortedNumbers;
        }
    }

    public class Sorter
    {
        public int[] SortNumbers(int[] numbers)
        {
            Array.Sort(numbers);
            return numbers;
        }
    }
}