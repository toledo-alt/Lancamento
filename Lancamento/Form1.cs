using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lancamento
{
    public partial class Form1 : Form
    {
        private double initialVelocity;
        private double launchAngleRad;
        private const double Gravity = 9.81;

        private double elapsedTime = 0;
        private double currentX = 0;
        private double currentY = 0;

        private readonly Point startPoint = new Point(50, 350);
        private const float ScaleFactor = 5.0f;

        public Form1()
        {
            InitializeComponent();
            InitSimulation();
        }

        private void InitSimulation()
        {
            timer1.Interval = 20;
            this.DoubleBuffered = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pictureBox1.Image = Image.FromFile(@"C:\Users\Gustavo\Downloads\canhoes-como-surgiram-e-como-funcionam-essas-armas-de-artilharia-5.jpg");
            pictureBox2.Image = Image.FromFile(@"C:\Users\Gustavo\Downloads\db4reoe-1790b1fb-98b7-446f-9318-4fc9aacf89e0.png");

            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;

            pictureBox1.Size = new Size(80, 60);
            pictureBox1.Location = new Point(startPoint.X - 20, startPoint.Y - 30);

            pictureBox2.Size = new Size(25, 25);
            pictureBox2.Location = startPoint;
        }

        private void btnLancar_Click(object? sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            elapsedTime += 0.05;

            currentX = initialVelocity * Math.Cos(launchAngleRad) * elapsedTime;
            currentY = (initialVelocity * Math.Sin(launchAngleRad) * elapsedTime) - (0.5 * Gravity * elapsedTime * elapsedTime);

            int drawX = startPoint.X + (int)(currentX * ScaleFactor);
            int drawY = startPoint.Y - (int)(currentY * ScaleFactor);

            pictureBox2.Location = new Point(drawX, drawY);

            if (currentY <= 0 && elapsedTime > 0)
            {
                timer1.Stop();
            }
        }

        private void txt1_TextChanged(object sender, EventArgs e)
        {

        }

        void pegarCoordenada()
        {
            double valX = 0, valY = 0;
            double.TryParse(txt1.Text, out valX);
            double.TryParse(txt2.Text, out valY);
        }

        private void btn_Click(object sender, EventArgs e)
        {
            bool validVelocity = double.TryParse(txt1.Text, out double velInput);
            bool validAngle = double.TryParse(txt2.Text, out double angleInput);

            if (validVelocity && validAngle)
            {
                initialVelocity = velInput;
                launchAngleRad = angleInput * (Math.PI / 180.0);

                elapsedTime = 0;
                currentX = 0;
                currentY = 0;

                pictureBox2.Location = startPoint;
                timer1.Start();
            }
            else
            {
                MessageBox.Show("Invalid values! Enter speed in txt1 and angle in txt2.");
            }
        }
    }
}