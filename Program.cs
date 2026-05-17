using System;
using System.Text.RegularExpressions;

public interface IValidator
{
    void Validate(object value);
}
public class PasswordValidator : IValidator
{
    public void Validate(object value)
    {
        if (value == null) throw new ArgumentNullException(nameof(value));

        string password = value.ToString();
        if (password.Length < 6)
        {
            throw new FormatException("Password is too short. Try again!");
        }
    }
}
public class EmailValidator : IValidator
{
    public void Validate(object value)
    {
        if (value == null) throw new ArgumentNullException(nameof(value));

        string email = value.ToString();
        if (!email.Contains("@") || !email.Contains("."))
        {
            throw new FormatException("Incorrect email format. Try again!");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        IValidator passwordValidator = new PasswordValidator();
        IValidator emailValidator = new EmailValidator();
        Console.Write("Enter your password for registration: ");
        string password = Console.ReadLine();

        try
        {
            passwordValidator.Validate(password);
            Console.WriteLine("Password is succesfully validated.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error password validation: {ex.Message}");
        }

        Console.WriteLine(new string('-', 30));
        Console.Write("Enter your email: ");
        string email = Console.ReadLine();

        try
        {
            emailValidator.Validate(email);
            Console.WriteLine("Email's validation succesful.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"The validation of email was failed. Error code: {ex.Message}");
        }
    }
}