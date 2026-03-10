using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypeExamen
{
    public abstract class ExamenPrototype
    {
        protected string _carrera;
        protected string _materia;
        protected string _unidad;
        protected string _maestro;
        protected string _tipoExamen;
        protected int _puntuacion;

        public string Carrera { set => _carrera = value; }
        public string Materia { set => _materia = value; }
        public string Unidad { set => _unidad = value; }
        public string Maestro { set => _maestro = value; }
        public string TipoExamen { set => _tipoExamen = value; }
        public int Puntuacion { set => _puntuacion = value; }

        public abstract ExamenPrototype Clone();
        public abstract string AplicarExamen();

    }
}
