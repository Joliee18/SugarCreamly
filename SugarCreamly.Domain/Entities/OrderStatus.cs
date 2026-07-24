using System.Collections.Generic;

namespace SugarCreamly.Domain.Entities
{
    public static class OrderStatus
    {
        public const string Recibido = "Recibido";
        public const string EnPreparacion = "EnPreparacion";
        public const string Listo = "Listo";
        public const string Entregado = "Entregado";
        public const string Cancelado = "Cancelado";

        private static readonly Dictionary<string, List<string>> ValidTransitions = new()
        {
            [Recibido] = new List<string> { EnPreparacion, Cancelado },
            [EnPreparacion] = new List<string> { Listo, Cancelado },
            [Listo] = new List<string> { Entregado },
            [Entregado] = new List<string>(),
            [Cancelado] = new List<string>()
        };

        public static bool IsValid(string status)
        {
            return ValidTransitions.ContainsKey(status);
        }

        public static bool CanTransition(string currentStatus, string newStatus)
        {
            if (!ValidTransitions.ContainsKey(currentStatus)) return false;
            return ValidTransitions[currentStatus].Contains(newStatus);
        }

        public static List<string> GetAllowedTransitions(string currentStatus)
        {
            return ValidTransitions.ContainsKey(currentStatus)
                ? ValidTransitions[currentStatus]
                : new List<string>();
        }
    }
}
