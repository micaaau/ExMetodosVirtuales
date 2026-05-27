using System;
using System.Drawing;

namespace Figuras
{
    public class Figura
    {
        protected float escala;
        public Figura(float escala = 1.0f)
        {
            this.escala = escala;
        }
        public virtual void Dibujar(Pen pen, Graphics graphics, int x, int y)
        {
        }
    }

    public class Rectangulo : Figura
    {
        protected int alto;
        protected int ancho;
        public Rectangulo(int ancho, int alto, float escala = 1.0f) : base(escala)
        {
            this.ancho = ancho;
            this.alto = alto;
        }
        public override void Dibujar(Pen pen, Graphics graphics, int x, int y)
        {
            int w = (int)(ancho * escala);
            int h = (int)(alto * escala);
            Point[] points = new Point[4]
            {
                new Point(x, y),
                new Point(x + w, y),
                new Point(x + w, y + h),
                new Point(x, y + h)
            };
            graphics.DrawPolygon(pen, points);
        }
    }

    public class Cuadrado : Rectangulo
    {
        public Cuadrado(int lado, float escala = 1.0f) : base(lado, lado, escala)
        {
        }
    }

    public class Circulo : Figura
    {
        private int radio;
        public Circulo(int radio, float escala = 1.0f) : base(escala)
        {
            this.radio = radio;
        }
        public override void Dibujar(Pen pen, Graphics graphics, int x, int y)
        {
            int r = (int)(radio * escala);
            graphics.DrawEllipse(pen, x, y, r, r);

        }
    }

    public class TrianguloIsosceles : Figura
    {
        private int baseAncho;
        private int altura;
        public TrianguloIsosceles(int baseAncho, int altura, float escala = 1.0f) : base(escala)
        {
            this.baseAncho = baseAncho;
            this.altura = altura;
        }
        public override void Dibujar(Pen pen, Graphics graphics, int x, int y)
        {
            int b = (int)(baseAncho * escala);
            int h = (int)(altura * escala);
            Point[] points = new Point[3]
            {
                new Point(x + b / 2, y),
                new Point(x + b, y + h),
                new Point(x, y + h)
            };
            graphics.DrawPolygon(pen, points);
        }
    }

    public class TrianguloEquilatero : Figura
    {
        private int lado;
        public TrianguloEquilatero(int lado, float escala = 1.0f) : base(escala)
        {
            this.lado = lado;
        }
        public override void Dibujar(Pen pen, Graphics graphics, int x, int y)
        {
            int l = (int)(lado * escala);
            int h = (int)(l * Math.Sqrt(3) / 2);
            Point[] points = new Point[3]
            {
                new Point(x + l / 2, y),
                new Point(x + l, y + h),
                new Point(x, y + h)
            };
            graphics.DrawPolygon(pen, points);
        }
    }
}
