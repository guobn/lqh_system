using System;
using System.Security.Cryptography;
using System.Text;

class Program
{
    static void Main()
    {
        string[] passwords = { "admin123", "engineer123", "maintain123", "operator123" };
        
        foreach (var password in passwords)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                var hashString = Convert.ToBase64String(hashedBytes);
                Console.WriteLine($"{password} -> {hashString}");
            }
        }
    }
}
