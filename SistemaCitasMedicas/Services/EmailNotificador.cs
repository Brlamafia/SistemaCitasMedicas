using System;
using SistemaCitasMedicas.Interfaces;
using SistemaCitasMedicas.Models;

namespace SistemaCitasMedicas.Services
{
    public class EmailNotificador : INotificador
    {
        public void EnviarRecordatorio(Cita cita, Paciente paciente)
        {
            Console.WriteLine($"[EMAIL ENVIADO] A: {paciente.Correo} | Recordatorio de cita el {cita.FechaHora}");
        }
    }
}
