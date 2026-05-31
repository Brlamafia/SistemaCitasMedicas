using System;
using System.Collections.Generic;
using System.Linq;
using SistemaCitasMedicasAPP.Interfaces;
using SistemaCitasMedicasAPP.Models;
using SistemaCitasMedicasAPP.Validators;

namespace SistemaCitasMedicasAPP.Services
{
    public class CitaService
    {
        private readonly List<Cita> _citas = new List<Cita>();
        private readonly INotificador _notificador;
        private int _contadorId = 1;

        public CitaService(INotificador notificador)
        {
            _notificador = notificador;
        }

        public void AgendarCita(Paciente paciente, int medicoId, DateTime fechaHora)
        {
            ValidadorCompartido.ValidarFechaFutura(fechaHora);

            bool ocupado = _citas.Any(c => c.MedicoId == medicoId && c.FechaHora == fechaHora && c.Estado == "Agendada");
            if (ocupado)
            {
                Console.WriteLine("Error: El médico ya tiene una cita en ese horario.");
                return;
            }

            var nuevaCita = new Cita
            {
                Id = _contadorId++,
                PacienteId = paciente.Id,
                MedicoId = medicoId,
                FechaHora = fechaHora,
                Estado = "Agendada"
            };

            _citas.Add(nuevaCita);
            Console.WriteLine($"Cita agendada con éxito para el paciente {paciente.Nombre}.");

            _notificador.EnviarRecordatorio(nuevaCita, paciente);
        }

        public void CancelarCita(int citaId)
        {
            var cita = _citas.FirstOrDefault(c => c.Id == citaId);
            if (cita != null)
            {
                cita.Estado = "Cancelada";
                Console.WriteLine($"Cita {citaId} cancelada exitosamente.");
            }
            else 
            {
                Console.WriteLine("Cita no encontrada.");
            }
        }

        public void ConsultarCitasPorPaciente(int pacienteId)
        {
            var citasPaciente = _citas.Where(c => c.PacienteId == pacienteId).ToList();
            if(!citasPaciente.Any())
            {
                 Console.WriteLine("No se encontraron citas para este paciente.");
                 return;
            }

            Console.WriteLine($"\n--- Citas del Paciente ID: {pacienteId} ---");
            foreach (var cita in citasPaciente)
            {
                Console.WriteLine($"Cita ID: {cita.Id} | Fecha: {cita.FechaHora} | Estado: {cita.Estado}");
            }
        }
    }
}
