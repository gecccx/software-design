namespace Task_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public int RecursiveFibonacci(int n)
        {
            if (n == 0) return 0;
            if (n == 1) return 1;

            return RecursiveFibonacci(n - 1) + RecursiveFibonacci(n - 2);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCalculateFibonacci_Click(object sender, EventArgs e)
        {
            int n = int.Parse(txtFibonacciSequence.Text);
            int result = RecursiveFibonacci(n);
            lblResult.Text = $"Fibonacci : {result}";
        }

        public int RecursivePower(int x, int n)
        {
            if (n == 0) return 0;
            return x + RecursivePower(x, n - 1);
        }



        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCalculatePower_Click(object sender, EventArgs e)
        {
            int x = int.Parse(txtBase.Text);
            int n = int.Parse(txtExponent.Text);

            int result = RecursivePower(x, n);
            PowerResult1.Text = $" Power Result : {result}";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }

        private void txtExponent_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
