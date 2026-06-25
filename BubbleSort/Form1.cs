namespace BubbleSort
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
            this.Text = "Procedural Bubble Sort";
            this.Width = 700;
            this.Height = 400;

            btnSort = new Button();
            btnSort.Text = "Bubble Sort";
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

        public int[] BubbleSortNumbers(int[] numbers)
        {
            for (int i = 0; i < numbers.Length - 1; i++)
            {
                for (int j = 0; j < numbers.Length - i - 1; j++)
                {
                    if (numbers[j] > numbers[j + 1])
                    {
                        int temp = numbers[j];
                        numbers[j] = numbers[j + 1];
                        numbers[j + 1] = temp;
                    }
                }
            }

            return numbers;
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            int[] numbers = { 3, 1, 5, 2, 4 };
            int[] sortedNumbers = BubbleSortNumbers(numbers);

            listBoxResults.DataSource = null;
            listBoxResults.DataSource = sortedNumbers;
        }
    }
}