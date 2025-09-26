using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clase3TallerPablo
{
    internal class FormasGeometricas
    {
         public void Run()
         {
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("Que formas deseas elegir");
                    Console.WriteLine("1.  Circulo");
                    Console.WriteLine("2.  Rectangulo");
                    Console.WriteLine("3.  Triangulo");

                    switch (Console.ReadLine())
                    {
                        case "1": Circulo(); break;
                        case "2": Rectangulo(); break;
                        case "3": Triangulo(); break;
                        default : Console.WriteLine("No escogiste ninguna opcion");
                    }
                    Console.WriteLine("Quieres continuar? Si / No");
                    if (Console.ReadLine() == "no") break;
                }
            



         }

        private void Rectangulo()
        {
            Console.WriteLine("Pon la base del Rectangulo");
            float b = float.Parse(Console.ReadLine());
                Console.WriteLine("Pon la altura del Rectangulo");
            float h = float.Parse(Console.ReadLine());

            Rectangulo rectangulo = new Rectangulo(b, h);
            Console.WriteLine($"El Area es: " rectangulo.Area());
        }
        private void Circulo ()
        {
            Console.WriteLine("Pon el radio del Circulo");
            float r = float.Parse(Console.ReadLine());
           
        }
        private void Triangulo()
        {
            Console.WriteLine("Pon la base del triangulo");
            float b = float.Parse(Console.ReadLine());
            Console.WriteLine("Pon la altura del triangulo");
            float h = float.Parse(Console.ReadLine());
            Console.WriteLine($"El Area es: " triangulo.Area());

        }

    }

    

}
