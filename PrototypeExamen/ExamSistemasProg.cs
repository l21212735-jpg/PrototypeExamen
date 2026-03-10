using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypeExamen
{
    public class ExamSistemasProg : ExamenPrototype
    {
        public override ExamenPrototype Clone()
        {
            return (ExamSistemasProg)this.MemberwiseClone();
        }
        public override string AplicarExamen()
        {
            return $"Examen de Sistemas Programables: Carrera {_carrera}, Materia {_materia}, Unidad {_unidad}, Maestro {_maestro}, " +
                $"Tipo de examen{_tipoExamen}, Puntuacion {_puntuacion}";
        }
    }
}
