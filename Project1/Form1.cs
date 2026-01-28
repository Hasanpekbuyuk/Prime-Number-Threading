namespace Project1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            int limit;

            if(int.TryParse(textBox1.Text,out limit))
            {
                listBox1.Items.Clear();

                Thread thread1 = new Thread(() => FindPrimes(limit,listBox1));
                thread1.IsBackground = true;
                thread1.Start();
            }
            else
            {
                MessageBox.Show("Please enter a valid integer.");
            }
        }

        private void button2_Click(object sender, EventArgs e) {
            
            int limit;

            if(int.TryParse(textBox2.Text,out limit))
            {
                listBox2.Items.Clear();
                
                Thread thread2 = new Thread(() => FindPrimes(limit,listBox2));
                thread2.IsBackground = true;
                thread2.Start();
            }
            else
            {
                MessageBox.Show("Please enter a valid integer.");
            }
        }

        private void FindPrimes(int limit, ListBox targetList)
        {
            for (int number = 2; number <= limit; number++)
            {
                if (IsPrime(number))
                {
                    targetList.Invoke((MethodInvoker)delegate
                    {
                        targetList.Items.Add(number);
                        targetList.TopIndex = targetList.Items.Count - 1;
                    });
                    
                    Thread.Sleep(50); 
                }
            }
        }
        private bool IsPrime(int number)
        {
            if (number < 2) return false;
            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0) return false;
            }
            return true;
        }
    }
}

