using System;
using System.Security.Cryptography;
using System.Text;

namespace BimNinja.Licensing.KeyGen
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("BIM Ninja - License Key Generator");
            Console.WriteLine();
            Console.WriteLine("Enter Hardware ID (or press Enter for demo):");
            string hardwareId = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(hardwareId))
            {
                hardwareId = "DEMO1234567890";
                Console.WriteLine("Using demo: " + hardwareId);
            }

            string key = GenerateLicenseKey(hardwareId);
            Console.WriteLine();
            Console.WriteLine("License Key: " + key);
            Console.WriteLine();
            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }

        static string GenerateLicenseKey(string hardwareId)
        {
            string prefix = "BIMN";
            using (var sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(hardwareId + "SecretSalt"));
                string hashStr = BitConverter.ToString(hash).Replace("-", "").Substring(0, 8);
                string raw = prefix + "-" + hashStr;
                int check = 0;
                foreach (char c in raw.Replace("-", "")) check += c;
                int checkDigit = (97 - (check % 97)) + 1;
                string checkStr = checkDigit.ToString("X2");
                return raw + "-" + checkStr;
            }
        }
    }
}
