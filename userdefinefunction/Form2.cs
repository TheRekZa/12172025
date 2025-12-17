using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace userdefinefunction
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double height = 0.0;
            double weight = 0.0;
            double triangleArea = 0.0;
            if (double.TryParse(textBox1.Text, out height)
                && double.TryParse(textBox2.Text, out weight))
            {
                triangleArea = CalculatTriangleArea(height, weight);
                label6.Text = triangleArea.ToString("F2");
            }
        }

        private double CalculatTriangleArea(double height, double weight)
        {
            double area = 0.5 * height * weight;
            return area;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            double radius = 0.0;
            double circleArea = 0.0;
            if (double.TryParse(textBox4.Text, out radius))
            {
                radius = CalculatCircimference(radius);
                label7.Text = radius.ToString("F2");
                circleArea = CalculateCircleArea(radius);
                label8.Text = circleArea.ToString("F2");
            }
        }
        private double CalculatCircimference(double radius)
        {
            return 2 * Math.PI * radius;
        }
        private double CalculateCircleArea(double radius)
        {
            return Math.PI * radius * radius;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int i = 0;
            if (int.TryParse(textBox3.Text, out i))
            {
                label10.Text = i.ToString();
                label13.Text = RandomNextNumber(ref i).ToString();
                textBox3.Text = i.ToString();
            }
        }
        private int RandomNextNumber(ref int i)
        {
            Random rand = new Random();
            i = rand.Next(1, 100);
            return i;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            double sumary = 0.0;
            string[] inputs = textBox5.Lines;
            double[] numbers = new double[inputs.Length];
            for (int i = 0; i < inputs.Length; i++)
            {
                if (double.TryParse(inputs[i], out numbers[i]))
                {
                    numbers[i] = 0.0;
                }
            }
            sumary = CalculateSumary(numbers);
            MessageBox.Show("ผลรวม = " + sumary.ToString("F2"));
        }

        private double CalculateSumary(double[] numbers)
        {
            return numbers.Sum();
        }
    }
}

