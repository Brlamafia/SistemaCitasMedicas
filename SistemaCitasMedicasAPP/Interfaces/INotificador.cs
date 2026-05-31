using SistemaCitasMedicasAPP.Models;

namespace SistemaCitasMedicasAPP.Interfaces
{
    public interface INotificador
    {
        void EnviarRecordatorio(Cita cita, Paciente paciente);
    }
}
