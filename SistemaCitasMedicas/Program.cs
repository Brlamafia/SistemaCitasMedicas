using System;
using System.Collections.Generic;
using SistemaCitasMedicas.Models;
using SistemaCitasMedicas.Interfaces;
using SistemaCitasMedicas.Services;
using SistemaCitasMedicas.Validators;

namespace SistemaCitasMedicas
{
    class Program
    {
        static void Main(string[] args)
        {
            // Instanciamos nuestros servicios
            INotificador notificadorEmail = new EmailNotificador();
            CitaService citaService = new CitaService(notificadorEmail);

            // Datos de prueba estáticos 
            Especialidad cardiologia = new Especialidad { Id = 1, Nombre = "Cardiología" };
            Medico doctorJuan = new Medico { Id = 101, Nombre = "Dr. Juan Pérez", EspecialidadId = cardiologia.Id };

            // Lista para guardar en memoria los pacientes que vayas creando
            List<Paciente> listaPacientes = new List<Paciente>();
            int contadorIdPaciente = 1;

            bool salir = false;

            while (!salir)
            {
                // Limpiamos la consola para que el menú se vea fresco en cada ciclo
                Console.Clear();
                Console.WriteLine("=== SISTEMA DE GESTIÓN DE CITAS MÉDICAS ===");
                Console.WriteLine("1. Registrar nuevo paciente");
                Console.WriteLine("2. Agendar una cita");
                Console.WriteLine("3. Consultar citas de un paciente");
                Console.WriteLine("4. Cancelar una cita");
                Console.WriteLine("5. Salir");
                Console.Write("\nSeleccione una opción: ");

                // Agregamos ?? "" para evitar el Warning de posible valor nulo
                string opcion = Console.ReadLine() ?? "";
                Console.WriteLine();

                try
                {
                    switch (opcion)
                    {
                        case "1":
                            Console.Write("Ingrese el nombre del paciente: ");
                            string nombre = Console.ReadLine() ?? "";
                            Console.Write("Ingrese el correo electrónico: ");
                            string correo = Console.ReadLine() ?? "";

                            ValidadorCompartido.ValidarTexto(nombre, "Nombre");
                            ValidadorCompartido.ValidarTexto(correo, "Correo");

                            Paciente nuevoPaciente = new Paciente
                            {
                                Id = contadorIdPaciente++,
                                Nombre = nombre,
                                Correo = correo
                            };

                            listaPacientes.Add(nuevoPaciente);
                            Console.WriteLine($"\n¡Paciente registrado exitosamente! Su ID es: {nuevoPaciente.Id}");
                            break;

                        case "2":
                            Console.Write("Ingrese el ID del paciente: ");
                            if (!int.TryParse(Console.ReadLine(), out int idAgendar)) throw new Exception("ID numérico inválido.");

                            // Agregamos el '?' indicando que el paciente podría no ser encontrado
                            Paciente? pacienteEncontrado = listaPacientes.Find(p => p.Id == idAgendar);
                            if (pacienteEncontrado == null)
                            {
                                Console.WriteLine("Error: No se encontró ningún paciente con ese ID.");
                                break;
                            }

                            Console.Write("¿En cuántos días a partir de hoy quiere la cita? (Ej. 2): ");
                            if (!int.TryParse(Console.ReadLine(), out int dias)) throw new Exception("Número de días inválido.");

                            DateTime fechaCita = DateTime.Now.AddDays(dias);

                            Console.WriteLine($"\nAgendando cita con {doctorJuan.Nombre}...");
                            citaService.AgendarCita(pacienteEncontrado, doctorJuan.Id, fechaCita);
                            break;

                        case "3":
                            Console.Write("Ingrese el ID del paciente para consultar sus citas: ");
                            if (!int.TryParse(Console.ReadLine(), out int idConsultar)) throw new Exception("ID numérico inválido.");

                            citaService.ConsultarCitasPorPaciente(idConsultar);
                            break;

                        case "4":
                            Console.Write("Ingrese el ID de la cita que desea cancelar: ");
                            if (!int.TryParse(Console.ReadLine(), out int idCitaCancelar)) throw new Exception("ID numérico inválido.");

                            citaService.CancelarCita(idCitaCancelar);
                            break;

                        case "5":
                            salir = true;
                            Console.WriteLine("Saliendo del sistema...");
                            break;

                        default:
                            Console.WriteLine("Opción no válida. Intente de nuevo.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    // Atrapa cualquier error de validación para que el programa no "explote"
                    Console.WriteLine($"\n[ERROR] {ex.Message}");
                }

                if (!salir)
                {
                    Console.WriteLine("\nPresione ENTER para continuar...");
                    Console.ReadLine();
                }
            }
        }
    }
}