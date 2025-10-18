using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Swap_project
{
    public partial class Form1 : Form
    {
        int x = 20;
        int y = 80;
        int row, column;
        TextBox[,] alltextBoxes;
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < column ; j+=2)
                {
                    string val1 = alltextBoxes[i, j].Text;
                    string val2 = alltextBoxes[i, j+1].Text;
                    alltextBoxes[i, j+1].Text = val1;
                    alltextBoxes[i, j].Text = val2;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int n= Convert.ToInt32(textBox2.Text);
            int m= Convert.ToInt32(textBox1.Text);
            if (m % 2 ==0)
            {
                row = n;
                column = m;
                alltextBoxes = new TextBox[row, column];    

                for (int j = 0; j < row; j++)
                {

                    for (int i = 0; i < column; i++)
                    {

                        TextBox tb = new TextBox();
                        tb.Name = $"tb{j}{i}";
                        tb.Text = $"{j}{i}";
                        tb.Font = new Font("Arial", 20);
                        tb.Width = 50;
                        tb.Location = new Point(x, y);
                        this.Controls.Add(tb);
                        alltextBoxes[j,i] = tb;
                        x += 80;
                    }
                    x = 20;
                    y += 60;
                }
                Button btn = new Button();
                btn.Text = "Swap";
                btn.Font = new Font("Arial", 20);
                btn.Height = 50;
                btn.Dock = DockStyle.Bottom;
                btn.Click += button2_Click;
                this.Controls.Add(btn);


            } 
        }
    }
}
