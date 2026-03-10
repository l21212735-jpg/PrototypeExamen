using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypeExamen
{
    class Program
    {
        static void Main(string[] args)
        {
            ExamenPrototype prototipoSistemasProg = new ExamSistemasProg();
            ExamenPrototype prototipoFormProf = new ExamFormProf();
            ExamenPrototype prototipoGestion = new ExamGestion();
            ExamenPrototype prototipoIA = new ExamIA();
            ExamenPrototype prototipoLengAut = new ExamLengAut();
            ExamenPrototype prototipoPatrones = new ExamPatrones();
            ExamenPrototype prototipoProgWeb = new ExamProgWeb();
            ExamenPrototype prototipoTemasAv = new ExamTemasAv();

            ExamenPrototype NewExamSistemasProg = prototipoSistemasProg.Clone();
            NewExamSistemasProg.Carrera = "Sistemas Computacionales";
            NewExamSistemasProg.Materia = "Sistemas Programables";
            NewExamSistemasProg.Unidad = "2";
            NewExamSistemasProg.Maestro = "Luis Alfonso Gaxiola Vega";
            NewExamSistemasProg.TipoExamen = "1ra Oportunidad";
            NewExamSistemasProg.Puntuacion = 88;

            Console.WriteLine(NewExamSistemasProg.AplicarExamen());
            Console.WriteLine("");

            ExamenPrototype NewExamFormProf = prototipoFormProf.Clone();
            NewExamFormProf.Carrera = "Sistemas Computacionales";
            NewExamFormProf.Materia = "Formación Profesional";
            NewExamFormProf.Unidad = "1";
            NewExamFormProf.Maestro = "Cristina Cervantes Vivaldo";
            NewExamFormProf.TipoExamen = "1ra Oportunidad";
            NewExamFormProf.Puntuacion = 95;

            Console.WriteLine(NewExamFormProf.AplicarExamen());
            Console.WriteLine("");

            ExamenPrototype NewExamGestion = prototipoGestion.Clone();
            NewExamGestion.Carrera = "Sistemas Computacionales";
            NewExamGestion.Materia = "Gestión de Proyectos de Software";
            NewExamGestion.Unidad = "3";
            NewExamGestion.Maestro = "Humberto Raiz Orozco";
            NewExamGestion.TipoExamen = "1ra Oportunidad";
            NewExamGestion.Puntuacion = 90;

            Console.WriteLine(NewExamGestion.AplicarExamen());
            Console.WriteLine("");

            ExamenPrototype NewExamIA = prototipoIA.Clone();
            NewExamIA.Carrera = "Sistemas Computacionales";
            NewExamIA.Materia = "Inteligencia Artificial";
            NewExamIA.Unidad = "2";
            NewExamIA.Maestro = "Arnulfo Alanis Garza";
            NewExamIA.TipoExamen = "2da Oportunidad";
            NewExamIA.Puntuacion = 75;

            Console.WriteLine(NewExamIA.AplicarExamen());
            Console.WriteLine("");

            ExamenPrototype NewExamLengAut = prototipoLengAut.Clone();
            NewExamLengAut.Carrera = "Sistemas Computacionales";
            NewExamLengAut.Materia = "Lenguajes y Autómatas";
            NewExamLengAut.Unidad = "3";
            NewExamLengAut.Maestro = "Luis Alfonso Gaxiola Vega";
            NewExamLengAut.TipoExamen = "1ra Oportunidad";
            NewExamLengAut.Puntuacion = 85;

            Console.WriteLine(NewExamLengAut.AplicarExamen());
            Console.WriteLine("");

            ExamenPrototype NewExamPatrones = prototipoPatrones.Clone();
            NewExamPatrones.Carrera = "Sistemas Computacionales";
            NewExamPatrones.Materia = "Patrones de Diseño";
            NewExamPatrones.Unidad = "1";
            NewExamPatrones.Maestro = "Maribel Guerrero Luis";
            NewExamPatrones.TipoExamen = "1ra Oportunidad";
            NewExamPatrones.Puntuacion = 85;

            Console.WriteLine(NewExamPatrones.AplicarExamen());
            Console.WriteLine("");

            ExamenPrototype NewExamProgWeb = prototipoProgWeb.Clone();
            NewExamProgWeb.Carrera = "Sistemas Computacionales";
            NewExamProgWeb.Materia = "Programación Web";
            NewExamProgWeb.Unidad = "1";
            NewExamProgWeb.Maestro = "Ray Brunett Parra Galaviz";
            NewExamProgWeb.TipoExamen = "2da Oportunidad";
            NewExamProgWeb.Puntuacion = 95;

            Console.WriteLine(NewExamProgWeb.AplicarExamen());
            Console.WriteLine("");

            ExamenPrototype NewExamTemasAv = prototipoTemasAv.Clone();
            NewExamTemasAv.Carrera = "Sistemas Computacionales";
            NewExamTemasAv.Materia = "Temas Avanzados de Desarrollo de Software";
            NewExamTemasAv.Unidad = "1";
            NewExamTemasAv.Maestro = "Humberto Raiz Orozco";
            NewExamTemasAv.TipoExamen = "1ra Oportunidad";
            NewExamTemasAv.Puntuacion = 78;

            Console.WriteLine(NewExamSistemasProg.AplicarExamen());
            Console.WriteLine("");

            Console.ReadKey();
        }
    }
}
