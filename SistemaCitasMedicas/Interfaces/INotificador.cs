using SistemaCitasMedicas.Models;

namespace SistemaCitasMedicas.Interfaces
{
    public interface INotificador
    {
        void EnviarRecordatorio(Cita cita, Paciente paciente);
    }
}
