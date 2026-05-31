using System;

namespace SistemaCitasMedicasAPP.Validators
{
    public static class ValidadorCompartido
    {
        public static void ValidarTexto(string? texto, string campo)
        {
            if (string.IsNullOrWhiteSpace(texto))
                throw new ArgumentException($"El campo {campo} no puede estar vacío.");
        }

        public static void ValidarFechaFutura(DateTime fecha)
        {
            if (fecha <= DateTime.Now)
                throw new ArgumentException("La fecha de la cita debe ser en el futuro.");
        }
    }
}
