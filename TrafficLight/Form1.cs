using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TrafficLight
{
    public partial class Form1 : Form
    {
        int color = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Start_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void Stop_Click(object sender, EventArgs e)
        {

            timer1?.Stop();
            button3.BackColor = Color.White;
            button4.BackColor = Color.White;
            button5.BackColor = Color.White;
            color = 0;
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            if (color == 0)
            {
                button3.BackColor = Color.Red;
                color = 1;
            }
            else if (color == 1)
            {
                button4.BackColor = Color.Yellow;
                color = 2;
            }
            else if (color == 2)
            {
                button5.BackColor = Color.Green;
            }
        }
    }
}
