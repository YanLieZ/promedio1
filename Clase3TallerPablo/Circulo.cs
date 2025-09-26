using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clase3TallerPablo
{
    internal class Circulo
    {
        private float r;
       

        public Circulo(float r)
        {
            this.r = r;


        }
        
        public float Area()
        {
            return (float)(Math.PI * Math.Pow(r, 2));

        }
        
    }
}
