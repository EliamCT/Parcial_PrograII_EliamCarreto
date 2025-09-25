using System;
using System.Collections.Generic;
using System.Linq;

namespace ParcialEliam
{
    // =========================
    // Clase base: Persona
    // =========================
    public class Persona
    {
        public string Nombre { get; set; }
        public string Dpi { get; set; }
        public string Correo { get; set; }

        public Persona(string nombre, string dpi, string correo)
        {
            Nombre = nombre;
            Dpi = dpi;
            Correo = correo;
        }

        public virtual void MostrarInformacion()
        {
            Console.WriteLine($"Nombre: {Nombre}, DPI: {Dpi}, Correo: {Correo}");
        }
    }

    // =========================
    // Subclase: Estudiante
    // =========================
    public class Estudiante : Persona
    {
        public string Carnet { get; set; }
        public Dictionary<string, float> Notas { get; set; }

        public Estudiante(string nombre, string dpi, string correo, string carnet)
            : base(nombre, dpi, correo)
        {
            Carnet = carnet;
            Notas = new Dictionary<string, float>();
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine($"Estudiante: {Nombre} (Carnet: {Carnet}) - Correo: {Correo}");
        }
    }

    // =========================
    // Subclase: Profesor
    // =========================
    public class Profesor : Persona
    {
        public string Especialidad { get; set; }
        public List<Curso> CursosAsignados { get; set; }

        public Profesor(string nombre, string dpi, string correo, string especialidad)
            : base(nombre, dpi, correo)
        {
            Especialidad = especialidad;
            CursosAsignados = new List<Curso>();
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine($"Profesor: {Nombre} - Especialidad: {Especialidad} - Correo: {Correo}");
        }
    }

    // =========================
    // Clase: Curso
    // =========================
    public class Curso
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public Profesor Profesor { get; set; }
        public List<Estudiante> Estudiantes { get; set; }
        public Dictionary<string, float> Notas { get; set; }

        public Curso(string codigo, string nombre)
        {
            Codigo = codigo;
            Nombre = nombre;
            Estudiantes = new List<Estudiante>();
            Notas = new Dictionary<string, float>();
        }

        public void AsignarProfesor(Profesor profesor)
        {
            Profesor = profesor;
            profesor.CursosAsignados.Add(this);
        }

        public void AgregarEstudiante(Estudiante estudiante)
        {
            Estudiantes.Add(estudiante);
        }

        public void RegistrarNota(Estudiante estudiante, float nota)
        {
            if (Estudiantes.Contains(estudiante))
            {
                Notas[estudiante.Carnet] = nota;
                estudiante.Notas[Nombre] = nota;
            }
        }

        public double CalcularPromedio()
        {
            if (Notas.Count == 0) return 0;
            return Notas.Values.Average();
        }

        public void MostrarInformacion()
        {
            Console.WriteLine($"\nCurso: {Nombre} ({Codigo})");
            Console.WriteLine($"Profesor: {(Profesor != null ? Profesor.Nombre : "No asignado")}");
            Console.WriteLine($"Estudiantes inscritos: {Estudiantes.Count}");
            foreach (var estudiante in Estudiantes)
            {
                string carnet = estudiante.Carnet;
                float nota = Notas.ContainsKey(carnet) ? Notas[carnet] : 0;
                Console.WriteLine($" - {estudiante.Nombre} (Carnet: {carnet}) - Nota: {nota}");
            }
            Console.WriteLine($"Promedio del curso: {CalcularPromedio():F2}\n");
        }
    }

    // =========================
    // Programa principal
    // =========================
    class Program
    {
        static List<Profesor> profesores = new List<Profesor>();
        static List<Estudiante> estudiantes = new List<Estudiante>();
        static List<Curso> cursos = new List<Curso>();

        static void Main(string[] args)
        {
            // Precargar datos iniciales
            PrecargarDatos();

            int opcion;
            do
            {
                Console.WriteLine("\n===== MENU PRINCIPAL =====");
                Console.WriteLine("1. Crear profesor");
                Console.WriteLine("2. Crear estudiante");
                Console.WriteLine("3. Crear curso");
                Console.WriteLine("4. Asignar profesor a curso");
                Console.WriteLine("5. Agregar estudiante a curso");
                Console.WriteLine("6. Registrar nota");
                Console.WriteLine("7. Mostrar información de curso");
                Console.WriteLine("8. Listar profesores");
                Console.WriteLine("9. Listar estudiantes");
                Console.WriteLine("10. Listar cursos");
                Console.WriteLine("11. Eliminar profesor");
                Console.WriteLine("12. Eliminar estudiante");
                Console.WriteLine("13. Eliminar curso");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Opción inválida, intente de nuevo.");
                    opcion = -1;
                }

                switch (opcion)
                {
                    case 1: CrearProfesor(); break;
                    case 2: CrearEstudiante(); break;
                    case 3: CrearCurso(); break;
                    case 4: AsignarProfesorACurso(); break;
                    case 5: AgregarEstudianteACurso(); break;
                    case 6: RegistrarNota(); break;
                    case 7: MostrarCurso(); break;
                    case 8: ListarProfesores(); break;
                    case 9: ListarEstudiantes(); break;
                    case 10: ListarCursos(); break;
                    case 11: EliminarProfesor(); break;
                    case 12: EliminarEstudiante(); break;
                    case 13: EliminarCurso(); break;
                    case 0: Console.WriteLine("Saliendo del sistema..."); break;
                    default: Console.WriteLine("Opción inválida, intente de nuevo."); break;
                }

            } while (opcion != 0);
        }

        // =========================
        // Métodos de precarga
        // =========================
        static void PrecargarDatos()
        {
            // Profesores
            Profesor p1 = new Profesor("Ana López", "101", "ana@uni.com", "Ingeniería de Software");
            Profesor p2 = new Profesor("Carlos Gómez", "102", "carlos@uni.com", "Bases de Datos");
            profesores.Add(p1);
            profesores.Add(p2);

            // Estudiantes
            Estudiante e1 = new Estudiante("Juan Pérez", "201", "juan@uni.com", "2021001");
            Estudiante e2 = new Estudiante("María Gómez", "202", "maria@uni.com", "2021002");
            Estudiante e3 = new Estudiante("Luis Ramírez", "203", "luis@uni.com", "2021003");
            Estudiante e4 = new Estudiante("Sofía Torres", "204", "sofia@uni.com", "2021004");
            estudiantes.AddRange(new[] { e1, e2, e3, e4 });

            // Cursos
            Curso c1 = new Curso("C001", "Programación 2");
            Curso c2 = new Curso("C002", "Base de Datos");
            Curso c3 = new Curso("C003", "Redes de Computadoras");

            cursos.AddRange(new[] { c1, c2, c3 });

            // Relaciones iniciales
            c1.AsignarProfesor(p1);
            c2.AsignarProfesor(p2);

            c1.AgregarEstudiante(e1);
            c1.AgregarEstudiante(e2);
            c1.RegistrarNota(e1, 85);
            c1.RegistrarNota(e2, 90);

            c2.AgregarEstudiante(e3);
            c2.RegistrarNota(e3, 75);

            c3.AgregarEstudiante(e4);
        }

        // =========================
        // Métodos CRUD
        // =========================
        static void CrearProfesor()
        {
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();
            Console.Write("DPI: ");
            string dpi = Console.ReadLine();
            Console.Write("Correo: ");
            string correo = Console.ReadLine();
            Console.Write("Especialidad: ");
            string especialidad = Console.ReadLine();

            Profesor p = new Profesor(nombre, dpi, correo, especialidad);
            profesores.Add(p);
            Console.WriteLine("Profesor creado con éxito!");
        }

        static void CrearEstudiante()
        {
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();
            Console.Write("DPI: ");
            string dpi = Console.ReadLine();
            Console.Write("Correo: ");
            string correo = Console.ReadLine();
            Console.Write("Carnet: ");
            string carnet = Console.ReadLine();

            Estudiante e = new Estudiante(nombre, dpi, correo, carnet);
            estudiantes.Add(e);
            Console.WriteLine("Estudiante creado con éxito!");
        }

        static void CrearCurso()
        {
            Console.Write("Código del curso: ");
            string codigo = Console.ReadLine();
            Console.Write("Nombre del curso: ");
            string nombre = Console.ReadLine();

            Curso c = new Curso(codigo, nombre);
            cursos.Add(c);
            Console.WriteLine("Curso creado con éxito!");
        }

        static void AsignarProfesorACurso()
        {
            if (profesores.Count == 0 || cursos.Count == 0)
            {
                Console.WriteLine("Debe haber profesores y cursos creados primero.");
                return;
            }

            Console.WriteLine("Seleccione un curso:");
            for (int i = 0; i < cursos.Count; i++)
                Console.WriteLine($"{i}. {cursos[i].Nombre}");
            if (!int.TryParse(Console.ReadLine(), out int idxCurso) || idxCurso < 0 || idxCurso >= cursos.Count)
            {
                Console.WriteLine("Opción inválida.");
                return;
            }

            Console.WriteLine("Seleccione un profesor:");
            for (int i = 0; i < profesores.Count; i++)
                Console.WriteLine($"{i}. {profesores[i].Nombre}");
            if (!int.TryParse(Console.ReadLine(), out int idxProf) || idxProf < 0 || idxProf >= profesores.Count)
            {
                Console.WriteLine("Opción inválida.");
                return;
            }

            cursos[idxCurso].AsignarProfesor(profesores[idxProf]);
            Console.WriteLine("Profesor asignado con éxito!");
        }

        static void AgregarEstudianteACurso()
        {
            if (estudiantes.Count == 0 || cursos.Count == 0)
            {
                Console.WriteLine("Debe haber estudiantes y cursos creados primero.");
                return;
            }

            Console.WriteLine("Seleccione un curso:");
            for (int i = 0; i < cursos.Count; i++)
                Console.WriteLine($"{i}. {cursos[i].Nombre}");
            if (!int.TryParse(Console.ReadLine(), out int idxCurso) || idxCurso < 0 || idxCurso >= cursos.Count)
            {
                Console.WriteLine("Opción inválida.");
                return;
            }

            Console.WriteLine("Seleccione un estudiante:");
            for (int i = 0; i < estudiantes.Count; i++)
                Console.WriteLine($"{i}. {estudiantes[i].Nombre}");
            if (!int.TryParse(Console.ReadLine(), out int idxEst) || idxEst < 0 || idxEst >= estudiantes.Count)
            {
                Console.WriteLine("Opción inválida.");
                return;
            }

            cursos[idxCurso].AgregarEstudiante(estudiantes[idxEst]);
            Console.WriteLine("Estudiante agregado con éxito!");
        }

        static void RegistrarNota()
        {
            if (cursos.Count == 0)
            {
                Console.WriteLine("Debe haber cursos creados primero.");
                return;
            }

            Console.WriteLine("Seleccione un curso:");
            for (int i = 0; i < cursos.Count; i++)
                Console.WriteLine($"{i}. {cursos[i].Nombre}");
            if (!int.TryParse(Console.ReadLine(), out int idxCurso) || idxCurso < 0 || idxCurso >= cursos.Count)
            {
                Console.WriteLine("Opción inválida.");
                return;
            }

            Curso curso = cursos[idxCurso];

            if (curso.Estudiantes.Count == 0)
            {
                Console.WriteLine("Este curso no tiene estudiantes inscritos.");
                return;
            }

            Console.WriteLine("Seleccione un estudiante:");
            for (int i = 0; i < curso.Estudiantes.Count; i++)
                Console.WriteLine($"{i}. {curso.Estudiantes[i].Nombre}");
            if (!int.TryParse(Console.ReadLine(), out int idxEst) || idxEst < 0 || idxEst >= curso.Estudiantes.Count)
            {
                Console.WriteLine("Opción inválida.");
                return;
            }

            Console.Write("Ingrese la nota: ");
            if (!float.TryParse(Console.ReadLine(), out float nota))
            {
                Console.WriteLine("Nota inválida.");
                return;
            }

            curso.RegistrarNota(curso.Estudiantes[idxEst], nota);
            Console.WriteLine("Nota registrada con éxito!");
        }

        static void MostrarCurso()
        {
            if (cursos.Count == 0)
            {
                Console.WriteLine("No hay cursos creados.");
                return;
            }

            Console.WriteLine("Seleccione un curso:");
            for (int i = 0; i < cursos.Count; i++)
                Console.WriteLine($"{i}. {cursos[i].Nombre}");
            if (!int.TryParse(Console.ReadLine(), out int idx) || idx < 0 || idx >= cursos.Count)
            {
                Console.WriteLine("Opción inválida.");
                return;
            }

            cursos[idx].MostrarInformacion();
        }

        static void ListarProfesores()
        {
            Console.WriteLine("\n--- Profesores ---");
            foreach (var p in profesores)
                p.MostrarInformacion();
        }

        static void ListarEstudiantes()
        {
            Console.WriteLine("\n--- Estudiantes ---");
            foreach (var e in estudiantes)
                e.MostrarInformacion();
        }

        static void ListarCursos()
        {
            Console.WriteLine("\n--- Cursos ---");
            foreach (var c in cursos)
                c.MostrarInformacion();
        }

        // =========================
        // Métodos de eliminación
        // =========================
        static void EliminarProfesor()
        {
            if (profesores.Count == 0) { Console.WriteLine("No hay profesores."); return; }
            Console.WriteLine("Seleccione un profesor para eliminar:");
            for (int i = 0; i < profesores.Count; i++)
                Console.WriteLine($"{i}. {profesores[i].Nombre}");
            if (!int.TryParse(Console.ReadLine(), out int idx) || idx < 0 || idx >= profesores.Count)
            {
                Console.WriteLine("Opción inválida.");
                return;
            }
            profesores.RemoveAt(idx);
            Console.WriteLine("Profesor eliminado!");
        }

        static void EliminarEstudiante()
        {
            if (estudiantes.Count == 0) { Console.WriteLine("No hay estudiantes."); return; }
            Console.WriteLine("Seleccione un estudiante para eliminar:");
            for (int i = 0; i < estudiantes.Count; i++)
                Console.WriteLine($"{i}. {estudiantes[i].Nombre}");
            if (!int.TryParse(Console.ReadLine(), out int idx) || idx < 0 || idx >= estudiantes.Count)
            {
                Console.WriteLine("Opción inválida.");
                return;
            }
            estudiantes.RemoveAt(idx);
            Console.WriteLine("Estudiante eliminado!");
        }

        static void EliminarCurso()
        {
            if (cursos.Count == 0) { Console.WriteLine("No hay cursos."); return; }
            Console.WriteLine("Seleccione un curso para eliminar:");
            for (int i = 0; i < cursos.Count; i++)
                Console.WriteLine($"{i}. {cursos[i].Nombre}");
            if (!int.TryParse(Console.ReadLine(), out int idx) || idx < 0 || idx >= cursos.Count)
            {
                Console.WriteLine("Opción inválida.");
                return;
            }
            cursos.RemoveAt(idx);
            Console.WriteLine("Curso eliminado!");
        }
    }
}
