using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypeExamen
{
    public class ExamTemasAv : ExamenPrototype
    {
        public override ExamenPrototype Clone()
        {
            return (ExamTemasAv)this.MemberwiseClone();
        }
        public override string AplicarExamen()
        {
            return $"Examen de Temas Avanzados de Desarrollo de Software: Carrera {_carrera}, Materia {_materia}, Unidad {_unidad}, Maestro {_maestro}, " +
                $"Tipo de examen{_tipoExamen}, Puntuacion {_puntuacion}";
        }
    }
}
