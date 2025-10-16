using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace fizzbuzz
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        
        {
            textBox4.Text = "";//resets textbox2
            int firstFactor = int.Parse(textBox3.Text);//parses first factor input
            int secondFactor = int.Parse(textBox2.Text);//parses second factor input
            int repeat = int.Parse(textBox1.Text);//parses input
            for (int counter = 0; counter < repeat; counter++)//loop as many times as repeat 
            {
                if ((counter + 1) % firstFactor == 0 & (counter + 1) % secondFactor == 0)//if counter has a factor of 3 and 5
                {
                    textBox4.Text = textBox4.Text + "FizzBuzz" + " ";//outputs result
                }
                else if ((counter + 1) % firstFactor == 0)//if counter has a factor of 5
                {
                    textBox4.Text = textBox4.Text + "Buzz" + " ";//outputs result
                }
                else if ((counter + 1) % secondFactor == 0)//if counter has a factor of 3
                {
                    textBox4.Text = textBox4.Text + "Fizz" + " ";//outputs result
                }
                else//if counter does not have a factor of 3 or 5
                {
                    int factor = 0;//factor counter set to 0
                    for (int i = 2; i <= (counter + 1); i++)//loops as many times as length of counter
                        if ((counter + 1) % i == 0)//if i is a factor of counter
                        {
                            factor++;//increment factor
                        }
                    if (factor > 1)//if counter is prime
                    {
                        textBox4.Text = textBox4.Text + "OOPS!" + " ";//outputs result
                    }
                    else//if counter is not a prime
                    {
                        textBox4.Text = textBox4.Text + (counter + 1).ToString() + " ";//outputs result
                    }
                }
            }
        }
    }
}
