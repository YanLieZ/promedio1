using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Alumno
    {
        private string nombre;
        private int nota1, nota2, nota3;

        public string Nombre
        {
           get => nombre;
           set => nombre = value;
        }

      public float Promedio()
        {
            return (nota1 + nota2 + nota3 * 2) / 3;
        }

    }
}
