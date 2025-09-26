using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clase3TallerPablo
{
    internal class Rectangulo
    {
        private float b;
        private float h;


        public Rectangulo(float b, float h)
        {
            this.b = b;
            this.h = h;


        }
        public Rectangulo(string b, string h)
        {
            this.b = float.Parse(b);
            this.h = float.Parse(h);
        }


        public float Area()
        {
            return b * h;

        }
    }
}
