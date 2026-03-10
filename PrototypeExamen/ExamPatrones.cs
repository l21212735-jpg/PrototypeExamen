using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypeExamen
{
    public class ExamPatrones : ExamenPrototype
    {
        public override ExamenPrototype Clone()
        {
            return (ExamPatrones)this.MemberwiseClone();
        }
        public override string AplicarExamen()
        {
            return $"Examen de Patrones de diseño: Carrera {_carrera}, Materia {_materia}, Unidad {_unidad}, Maestro {_maestro}, " +
                $"Tipo de examen{_tipoExamen}, Puntuacion {_puntuacion}";
        }
    }
}
