namespace Task5._2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public class ArraySorter
        {
            private int[] numbers;

            public ArraySorter(int[] numbers)
            {
                this.numbers = numbers;
            }

            public void SortDescending()
            {
                int n = numbers.Length;
                for (int i = 0; i < n - 1; i++)
                {
                    for (int j = 0; j < n - i - 1; j++)
                    {
                        if (numbers[j] < numbers[j + 1]) 
                        {
                            int temp = numbers[j];
                            numbers[j] = numbers[j + 1];
                            numbers[j + 1] = temp;
                        }
                    }
                }
            }

            public int[] GetNumbers()
            {
                return numbers;
            }
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            int[] numbers = { 1, 10, 3, 2, 9, 7, 8, 6, 5, 4 };

            ArraySorter sorter = new ArraySorter(numbers);

            sorter.SortDescending();

            int[] sortedNumbers = sorter.GetNumbers();

            ListBoxResult.Items.Clear();
            foreach (int num in sortedNumbers)
            {
                ListBoxResult.Items.Add(num);
            }
        }

        private void ListBoxResult_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
