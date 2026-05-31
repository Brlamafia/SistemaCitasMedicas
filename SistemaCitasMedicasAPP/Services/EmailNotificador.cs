using System;
using SistemaCitasMedicasAPP.Interfaces;
using SistemaCitasMedicasAPP.Models;

namespace SistemaCitasMedicasAPP.Services
{
    public class EmailNotificador : INotificador
    {
        public void EnviarRecordatorio(Cita cita, Paciente paciente)
        {
            Console.WriteLine($"[EMAIL ENVIADO] A: {paciente.Correo} | Recordatorio de cita el {cita.FechaHora}");
        }
    }
}
