namespace lab2
{
    public partial class Form1 : Form
    {
        private TextBox txtFactorialInput;
        private Button btnFactorial;
        private Label lblFactorialResult;

        private TextBox txtArrayInput;
        private Button btnArraySum;
        private Label lblArraySumResult;

        private TextBox txtFibonacciInput;
        private Button btnFibonacci;
        private Label lblFibonacciResult;

        private TextBox txtBaseInput;
        private TextBox txtExponentInput;
        private Button btnPower;
        private Label lblPowerResult;

        public Form1()
        {
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "Laboratory Exercise 2 - Data Structures and Recursion";
            this.Width = 800;
            this.Height = 600;
            this.StartPosition = FormStartPosition.CenterScreen;

            Label title = new Label();
            title.Text = "Laboratory Exercise 2: Data Structures and Recursion";
            title.Left = 30;
            title.Top = 20;
            title.Width = 700;
            title.Height = 30;
            title.Font = new Font("Arial", 14, FontStyle.Bold);
            this.Controls.Add(title);

            Label lbl1 = new Label();
            lbl1.Text = "Task 1: Recursive Factorial";
            lbl1.Left = 30;
            lbl1.Top = 70;
            lbl1.Width = 300;
            lbl1.Font = new Font("Arial", 10, FontStyle.Bold);
            this.Controls.Add(lbl1);

            txtFactorialInput = new TextBox();
            txtFactorialInput.Left = 30;
            txtFactorialInput.Top = 100;
            txtFactorialInput.Width = 150;
            txtFactorialInput.PlaceholderText = "Enter number";
            this.Controls.Add(txtFactorialInput);

            btnFactorial = new Button();
            btnFactorial.Text = "Calculate Factorial";
            btnFactorial.Left = 200;
            btnFactorial.Top = 98;
            btnFactorial.Width = 150;
            btnFactorial.Click += btnFactorial_Click;
            this.Controls.Add(btnFactorial);

            lblFactorialResult = new Label();
            lblFactorialResult.Text = "Factorial Result:";
            lblFactorialResult.Left = 370;
            lblFactorialResult.Top = 103;
            lblFactorialResult.Width = 350;
            this.Controls.Add(lblFactorialResult);

            Label lbl2 = new Label();
            lbl2.Text = "Task 2: Sum of Array Elements Using Recursion";
            lbl2.Left = 30;
            lbl2.Top = 160;
            lbl2.Width = 400;
            lbl2.Font = new Font("Arial", 10, FontStyle.Bold);
            this.Controls.Add(lbl2);

            txtArrayInput = new TextBox();
            txtArrayInput.Left = 30;
            txtArrayInput.Top = 190;
            txtArrayInput.Width = 250;
            txtArrayInput.PlaceholderText = "Example: 1,2,3,4,5";
            this.Controls.Add(txtArrayInput);

            btnArraySum = new Button();
            btnArraySum.Text = "Calculate Sum";
            btnArraySum.Left = 300;
            btnArraySum.Top = 188;
            btnArraySum.Width = 150;
            btnArraySum.Click += btnArraySum_Click;
            this.Controls.Add(btnArraySum);

            lblArraySumResult = new Label();
            lblArraySumResult.Text = "Array Sum Result:";
            lblArraySumResult.Left = 470;
            lblArraySumResult.Top = 193;
            lblArraySumResult.Width = 250;
            this.Controls.Add(lblArraySumResult);

            Label lbl3 = new Label();
            lbl3.Text = "Task 3A: Recursive Fibonacci Sequence";
            lbl3.Left = 30;
            lbl3.Top = 250;
            lbl3.Width = 400;
            lbl3.Font = new Font("Arial", 10, FontStyle.Bold);
            this.Controls.Add(lbl3);

            txtFibonacciInput = new TextBox();
            txtFibonacciInput.Left = 30;
            txtFibonacciInput.Top = 280;
            txtFibonacciInput.Width = 150;
            txtFibonacciInput.PlaceholderText = "Enter n";
            this.Controls.Add(txtFibonacciInput);

            btnFibonacci = new Button();
            btnFibonacci.Text = "Calculate Fibonacci";
            btnFibonacci.Left = 200;
            btnFibonacci.Top = 278;
            btnFibonacci.Width = 150;
            btnFibonacci.Click += btnFibonacci_Click;
            this.Controls.Add(btnFibonacci);

            lblFibonacciResult = new Label();
            lblFibonacciResult.Text = "Fibonacci Result:";
            lblFibonacciResult.Left = 370;
            lblFibonacciResult.Top = 283;
            lblFibonacciResult.Width = 350;
            this.Controls.Add(lblFibonacciResult);

            Label lbl4 = new Label();
            lbl4.Text = "Task 3B: Recursive Power Calculation";
            lbl4.Left = 30;
            lbl4.Top = 340;
            lbl4.Width = 400;
            lbl4.Font = new Font("Arial", 10, FontStyle.Bold);
            this.Controls.Add(lbl4);

            txtBaseInput = new TextBox();
            txtBaseInput.Left = 30;
            txtBaseInput.Top = 370;
            txtBaseInput.Width = 120;
            txtBaseInput.PlaceholderText = "Base";
            this.Controls.Add(txtBaseInput);

            txtExponentInput = new TextBox();
            txtExponentInput.Left = 170;
            txtExponentInput.Top = 370;
            txtExponentInput.Width = 120;
            txtExponentInput.PlaceholderText = "Exponent";
            this.Controls.Add(txtExponentInput);

            btnPower = new Button();
            btnPower.Text = "Calculate Power";
            btnPower.Left = 310;
            btnPower.Top = 368;
            btnPower.Width = 150;
            btnPower.Click += btnPower_Click;
            this.Controls.Add(btnPower);

            lblPowerResult = new Label();
            lblPowerResult.Text = "Power Result:";
            lblPowerResult.Left = 480;
            lblPowerResult.Top = 373;
            lblPowerResult.Width = 250;
            this.Controls.Add(lblPowerResult);
        }

        private int Factorial(int n)
        {
            if (n == 0 || n == 1)
                return 1;

            return n * Factorial(n - 1);
        }

        private int SumArray(int[] numbers, int index)
        {
            if (index >= numbers.Length)
                return 0;

            return numbers[index] + SumArray(numbers, index + 1);
        }

        private int Fibonacci(int n)
        {
            if (n == 0)
                return 0;

            if (n == 1)
                return 1;

            return Fibonacci(n - 1) + Fibonacci(n - 2);
        }

        private int Power(int baseNumber, int exponent)
        {
            if (exponent == 0)
                return 1;

            return baseNumber * Power(baseNumber, exponent - 1);
        }

        private void btnFactorial_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtFactorialInput.Text, out int number) && number >= 0)
            {
                int result = Factorial(number);
                lblFactorialResult.Text = "Factorial Result: " + result;
            }
            else
            {
                MessageBox.Show("Please enter a valid non-negative number.");
            }
        }

        private void btnArraySum_Click(object sender, EventArgs e)
        {
            try
            {
                int[] numbers = txtArrayInput.Text
                    .Split(',')
                    .Select(n => int.Parse(n.Trim()))
                    .ToArray();

                int result = SumArray(numbers, 0);
                lblArraySumResult.Text = "Array Sum Result: " + result;
            }
            catch
            {
                MessageBox.Show("Please enter numbers separated by commas. Example: 1,2,3,4,5");
            }
        }

        private void btnFibonacci_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtFibonacciInput.Text, out int number) && number >= 0)
            {
                int result = Fibonacci(number);
                lblFibonacciResult.Text = "Fibonacci Result: " + result;
            }
            else
            {
                MessageBox.Show("Please enter a valid non-negative number.");
            }
        }

        private void btnPower_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtBaseInput.Text, out int baseNumber) &&
                int.TryParse(txtExponentInput.Text, out int exponent) &&
                exponent >= 0)
            {
                int result = Power(baseNumber, exponent);
                lblPowerResult.Text = "Power Result: " + result;
            }
            else
            {
                MessageBox.Show("Please enter a valid base and non-negative exponent.");
            }
        }
    }
}