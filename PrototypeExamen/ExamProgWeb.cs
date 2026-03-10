using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypeExamen
{
    public class ExamProgWeb : ExamenPrototype
    {
        public override ExamenPrototype Clone()
        {
            return (ExamProgWeb)this.MemberwiseClone();
        }
        public override string AplicarExamen()
        {
            return $"Examen de Programación Web: Carrera {_carrera}, Materia {_materia}, Unidad {_unidad}, Maestro {_maestro}, " +
                $"Tipo de examen{_tipoExamen}, Puntuacion {_puntuacion}";
        }
    }
}
