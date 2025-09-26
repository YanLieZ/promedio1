using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Clase3TallerPablo
{
    internal class Triangulez
    {

        private float b;
        private float h;


        public Triangulez(float b, float h)
        {
            this.b = b;
            this.h = h;


        }
        public Triangulez(string b, string h)
        {
            this.b = float.Parse (b);
            this.h = float.Parse (h);
        }


        public float Area()
        {
         return (b * h / 2);

        }
    }
}
