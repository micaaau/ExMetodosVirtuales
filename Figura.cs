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
        
        // Constructor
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
                new Point(x,y), 
		new Point(x + w, y),
                new Point(x + w, y + h), 
                new Point(x, y + h),  
            };
            // DrawPolygon dibuja un poligono dado un conjunto de puntos y un lapiz
            graphics.DrawPolygon(pen, points);
        }
    }

    public class Cuadrado : Rectangulo
    {
        // Constructor. Un cuadrado es un rectangulo con ancho = alto
        public Cuadrado(int lado, float escala = 1.0f) : base(lado,lado, escala)
        {
        }
    }


    public class Circulo : Figura
    {
        private int radio;

        // Constructor
        public Circulo(int radio, float escala = 1.0f) : base(escala)
        {
            this.radio= radio;
        }

        public override void Dibujar(Pen pen, Graphics graphics, int x, int y)
        {
	    int r = (int)(radio * escala);
            graphics.DrawEllipse(pen,x,y, r, r);
        }
    }
}
