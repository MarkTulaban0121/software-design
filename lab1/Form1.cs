namespace lab1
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
            this.Text = "Procedural Sort";
            this.Width = 700;
            this.Height = 400;

            btnSort = new Button();
            btnSort.Name = "btnSort";
            btnSort.Text = "Sort";
            btnSort.Width = 130;
            btnSort.Height = 35;
            btnSort.Left = 80;
            btnSort.Top = 70;
            btnSort.Click += btnSort_Click;

            listBoxResults = new ListBox();
            listBoxResults.Name = "listBoxResults";
            listBoxResults.Width = 320;
            listBoxResults.Height = 180;
            listBoxResults.Left = 260;
            listBoxResults.Top = 70;

            this.Controls.Add(btnSort);
            this.Controls.Add(listBoxResults);
        }

        public int[] ProceduralSort(int[] numbers)
        {
            Array.Sort(numbers);
            return numbers;
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            int[] numbers = { 3, 1, 5, 2, 4 };
            int[] sortedNumbers = ProceduralSort(numbers);

            listBoxResults.DataSource = null;
            listBoxResults.DataSource = sortedNumbers;
        }
    }
}