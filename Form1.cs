namespace calculator_UI
{
    public partial class Form1 : Form
    {
        double num1;
        double num2;
        string option;
        double result;
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            

        }

   
      
        private void button4_Click(object sender, EventArgs e)
        {
            label2.Text = label2.Text + "2";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label2.Text = label2.Text + "3";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            label2.Text = label2.Text + "4";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            label2.Text = label2.Text + "5";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            label2.Text = label2.Text + "6";
        }

        private void button10_Click(object sender, EventArgs e)
        {
            label2.Text = label2.Text + "7";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            label2.Text = label2.Text + "8";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            label2.Text = label2.Text + "9";
        }

        private void button16_Click(object sender, EventArgs e)
        {
            label2.Text = label2.Text + "0";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            label2.Text = label2.Text + "1";
        }

        private void button14_Click(object sender, EventArgs e)
        {
            option = "+";
            num1 = Convert.ToDouble(label2.Text);

            label2.Text = "";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            option = "/";
            num1 = Convert.ToDouble(label2.Text);
            label2.Text = "";
        }

        private void button12_Click(object sender, EventArgs e)
        {
            option = "*";
            num1 = Convert.ToDouble(label2.Text);
            label2.Text = "";
        }

        private void button13_Click(object sender, EventArgs e)
        {
            option = "-";
            num1 = Convert.ToDouble(label2.Text);
            label2.Text = "";
        }

        private void button15_Click(object sender, EventArgs e)
        {
            num2 = Convert.ToDouble(label2.Text);

            if (option == "+")
            {
                result = num1 + num2;
            }
            else if (option == "-")
            {
                result = num1 - num2;
            }
            else if (option == "/")
            {
                if (num2 != 0)
                    result = num1 / num2;
                else
                {
                    label2.Text = "Error";
                    return;
                }
            }
            else if (option == "*")
            {
                result = num1 * num2;
            }

            label2.Text = result.ToString();
        }
    }

}