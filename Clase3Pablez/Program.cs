using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clase3Pablez
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> alumnos = new List<string>();

            alumnos.Add("Pedro");
            alumnos.Add("Julio");
            alumnos.Add("Alberto");

            foreach (string alumno in alumnos)
            { 

                Console.WriteLine(alumno);
                Console.ReadLine();
            }

        }
    }
}
