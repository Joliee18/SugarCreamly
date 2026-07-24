using System.Text.RegularExpressions;

namespace SugarCreamly_PasteleriaDigital_MVC.Validation
{
    public static class FormValidator
    {
        private static readonly Regex EmailRegex = new(
            @"^[a-zA-Z0-9._%+\-]+@[a-zA-Z0-9.\-]+\.[a-zA-Z]{2,}$",
            RegexOptions.Compiled);

        private static readonly Regex PhoneRegex = new(
            @"^\d{10}$",
            RegexOptions.Compiled);

        private static readonly Regex PasswordStrengthRegex = new(
            @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$",
            RegexOptions.Compiled);

        private static readonly Regex NameRegex = new(
            @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s\.\-]+$",
            RegexOptions.Compiled);

        private static readonly Regex SqlPatternRegex = new(
            @"(\b(SELECT|INSERT|UPDATE|DELETE|DROP|UNION|EXEC|EXECUTE|ALTER|CREATE|TRUNCATE|DECLARE|CAST|CONVERT|CHAR|NCHAR|VARCHAR|NVARCHAR|SYSOBJECTS|SYSOBJECTS|XPROCTMP)\b|--|;|'|\bOR\b\s+\d+\s*=\s*\d+|\bAND\b\s+\d+\s*=\s*\d+)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public static bool IsValidEmail(string? email)
        {
            return !string.IsNullOrWhiteSpace(email) && EmailRegex.IsMatch(email);
        }

        public static bool IsValidPhone(string? phone)
        {
            return !string.IsNullOrWhiteSpace(phone) && PhoneRegex.IsMatch(phone);
        }

        public static bool IsValidPassword(string? password)
        {
            return !string.IsNullOrWhiteSpace(password) && PasswordStrengthRegex.IsMatch(password);
        }

        public static bool IsValidName(string? name)
        {
            return !string.IsNullOrWhiteSpace(name) && name.Length >= 2 && NameRegex.IsMatch(name);
        }

        public static bool IsValidAddress(string? address)
        {
            return !string.IsNullOrWhiteSpace(address) && address.Length >= 5;
        }

        public static string SanitizeInput(string? input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;

            string sanitized = input
                .Replace("<", "&lt;")
                .Replace(">", "&gt;")
                .Replace("\"", "&quot;")
                .Replace("'", "&#x27;")
                .Replace("/", "&#x2F;")
                .Replace("\\", "&#x5C;");

            return sanitized.Trim();
        }

        public static bool ContainsSqlInjectionPattern(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return false;
            return SqlPatternRegex.IsMatch(input);
        }

        public static List<string> ValidateRegister(string? username, string? email, string? password)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(username))
                errors.Add("El nombre de usuario es obligatorio.");
            else if (username.Length < 2)
                errors.Add("El nombre de usuario debe tener al menos 2 caracteres.");
            else if (!NameRegex.IsMatch(username))
                errors.Add("El nombre de usuario solo puede contener letras, espacios, guiones y puntos.");

            if (string.IsNullOrWhiteSpace(email))
                errors.Add("El correo electrónico es obligatorio.");
            else if (!EmailRegex.IsMatch(email))
                errors.Add("El correo electrónico debe contener @ y un dominio válido (ej: @gmail.com, @uttt.edu.mx).");

            if (string.IsNullOrWhiteSpace(password))
                errors.Add("La contraseña es obligatoria.");
            else if (password.Length < 8)
                errors.Add("La contraseña debe tener al menos 8 caracteres.");
            else if (!PasswordStrengthRegex.IsMatch(password))
                errors.Add("La contraseña debe contener al menos una mayúscula, una minúscula, un número y un carácter especial.");

            return errors;
        }

        public static List<string> ValidateLogin(string? email, string? password)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(email))
                errors.Add("El correo electrónico es obligatorio.");
            else if (!EmailRegex.IsMatch(email))
                errors.Add("El correo electrónico no tiene un formato válido.");

            if (string.IsNullOrWhiteSpace(password))
                errors.Add("La contraseña es obligatoria.");

            return errors;
        }

        public static List<string> ValidateTicket(string? name, string? email, string? phone, string? address)
        {
            var errors = new List<string>();

            if (!IsValidName(name))
                errors.Add("El nombre es obligatorio y debe contener solo letras (mínimo 2 caracteres).");

            if (!IsValidEmail(email))
                errors.Add("El correo electrónico debe contener @ y un dominio válido.");

            if (!IsValidPhone(phone))
                errors.Add("El teléfono debe contener exactamente 10 dígitos numéricos.");

            if (!IsValidAddress(address))
                errors.Add("La dirección de entrega es obligatoria (mínimo 5 caracteres).");

            return errors;
        }
    }
}
