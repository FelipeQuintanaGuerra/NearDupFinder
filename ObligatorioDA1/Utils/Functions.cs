namespace Utils;

public static class Functions
{
    public static void ValidatePassword(string password)
    {
        if (password.Length < 8)
            throw new ArgumentException("La contraseña debe tener al menos 8 caracteres.");
        if (!password.Any(char.IsUpper))
            throw new ArgumentException("La contraseña debe tener al menos una mayúscula.");
        if (!password.Any(char.IsLower))
            throw new ArgumentException("La contraseña debe tener al menos una minuscula.");
        if (!password.Any(char.IsDigit))
            throw new ArgumentException("La contraseña debe contener al menos un número.");
        if (!password.Any(c => !char.IsLetterOrDigit(c)))
            throw new ArgumentException("La contraseña debe contener al menos un carácter especial.");
    }
    
}