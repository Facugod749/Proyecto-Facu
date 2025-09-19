using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Salon
    {
        
        private List<Alumno> alumnos;
        private string Promedio;
        public void RegistrarAlumno(Alumno alumno)
        {

        }
        
            
        
        public void RemoverAlumno(string nombre) { }
       
        public int CantidadAprobados()=>Aprobados.Count;
        public int CantidadDesaprobados()=>Desaprobados.Count;
        public List<Alumno> Aprobados => alumnos.FindAll(x => x.Promedio() >= 12.5f);
            public List<Alumno> Desaprobados=> alumnos.FindAll(x=> x.Promedio() < 12.5);
          public float PromedioGeneral()
        {
            return
        }

    }
    
}
