using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Figuras
{
    public partial class Form1 : Form
    {
        Figura[] figuras;

        public Form1()
        {
            InitializeComponent();
            figuras = new Figura[5] 
            {
                new Circulo(60, escala: 0.7f),
                new Rectangulo(30,50, escala: 1.0f),
                new Cuadrado(45, escala: 1.3f),
		new TrianguloIsosceles(50, 60, escala: 1.5f),
		new TrianguloEquilatero(50, escala: 2.0f),
            };

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Graphics gr = pictureBox1.CreateGraphics();
            Random rnd = new Random();
            
            for (int i = 0; i < figuras.Length; i++)
            {
                Color color;
                do
                {
                    int r = rnd.Next(0, 180);
                    int g = rnd.Next(0, 180);
                    int b = rnd.Next(0, 180);
                    color = Color.FromArgb(r, g, b);
                    double luminosidad = (0.299 * r + 0.587 * g + 0.114 * b) / 255.0;
                    if (luminosidad > 0.4)
                        break; 
                } while (true);
                
                Pen pen = new Pen(color);
                figuras[i].Dibujar(pen,gr,i * 80, 50);
            }

        }
    }
}
//xbuild ExMetodosVirtuales.csproj && mono bin/Debug/ExMetodosVirtuales.exe

