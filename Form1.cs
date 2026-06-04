using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp23
{
    public partial class Form1 : Form
    {
        double a = 1;


    public Form1()
        {
            InitializeComponent();

            this.Paint += Form1_Paint;
            btnDraw.Click += btnDraw_Click;
        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            double.TryParse(txtA.Text, out a);

            this.Invalidate();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            int centerX = this.ClientSize.Width / 2;
            int centerY = this.ClientSize.Height / 2;

            g.Clear(Color.White);

            Pen axisPen = new Pen(Color.Black, 2);

            g.DrawLine(axisPen, 0, centerY,
                this.ClientSize.Width, centerY);

            g.DrawLine(axisPen, centerX, 0,
                centerX, this.ClientSize.Height);

            Font f = new Font("Arial", 10);

            g.DrawString("X", f, Brushes.Black,
                this.ClientSize.Width - 20, centerY + 5);

            g.DrawString("Y", f, Brushes.Black,
                centerX + 5, 10);

            for (int i = -10; i <= 10; i++)
            {
                int x = centerX + i * 20;

                g.DrawLine(Pens.Black,
                    x,
                    centerY - 3,
                    x,
                    centerY + 3);

                g.DrawString(i.ToString(),
                    f,
                    Brushes.Black,
                    x - 5,
                    centerY + 5);
            }

            Pen graphPen = new Pen(Color.Red, 2);

            PointF? previousPoint = null;

            for (double t = -5; t <= 5; t += 0.05)
            {
                double x = t * t;
                double y = a * t * t * t;

                float screenX =
                    centerX + (float)(x * 10);

                float screenY =
                    centerY - (float)(y * 2);

                PointF currentPoint =
                    new PointF(screenX, screenY);

                if (previousPoint != null)
                {
                    g.DrawLine(graphPen,
                        previousPoint.Value,
                        currentPoint);
                }

                previousPoint = currentPoint;
            }
        }
    }


}
