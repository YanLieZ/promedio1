using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Salon
    {
        private List<Alumno> alumnos;

        public void RegistrarAlumno(Alumno alumno)
        {
            if (alumnos != null) return;
            alumnos.Add(alumno);
        }
        public void RemoverAlumno(string nombre)
        {
            Alumno encontrado = alumnos.Find(x => x.Nombre == nombre);
            if (encontrado != null) return ;

            alumnos.Remove(encontrado);
        }
        public int CantidadAprobados()
        {
            List<Alumno> aprobados = alumnos.FindAll(x => x.Promedio() >= 12.5f);
            return aprobados.Count;
        }
        public int CantidadDesaprobados()
        {
            List<Alumno> desaprobados = alumnos.FindAll(x => x.Promedio() <= 12.5f);
            return desaprobados.Count;
        }
        public List<Alumno> Aprobados() => alumnos.FindAll(x => x.Promedio() >= 12.5f);
        public List<Alumno> Desaprobados() => alumnos.FindAll(x =>x.Promedio() <= 12.5f);

        public float PromedioGeneral()
        {
            float promedioFinal = 0;
            foreach (var alumno in alumnos)
            {
                promedioFinal += alumno.Promedio();
            }
            return promedioFinal / alumnos.Count;
        }
    }
}
