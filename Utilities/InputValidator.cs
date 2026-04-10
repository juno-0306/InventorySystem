using System;
using System.Linq;

namespace InventorySystem.Helpers
{
    public static class InputValidator
    {

        public static int GetInt(string prompt)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    string input = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(input))
                        throw new Exception("Input cannot be empty or spaces only.");

                    int value = Convert.ToInt32(input);
                    return value;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input. Please enter a valid Integer.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        public static double GetDouble(string prompt)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    string input = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(input))
                        throw new Exception("Input cannot be empty or spaces only.");

                    double value = Convert.ToDouble(input);
                    return value;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input. Please enter a valid Number.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
        public static string GetName(string prompt)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    string input = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(input))
                        throw new Exception("Name cannot be empty.");

                    input = input.Trim();

                    if (!input.All(c => char.IsLetter(c) || c == ' '))
                        throw new Exception("Name must contain letters only.");

                    return input;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("ERROR: " + ex.Message);
                }
            }
        }
        public static string GetContact(string prompt)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    string input = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(input))
                        throw new Exception("Contact cannot be empty.");

                    input = input.Trim();

                    if (!input.All(char.IsDigit))
                        throw new Exception("Contact must contain numbers only.");

                    if (input.Length != 11)
                        throw new Exception("Contact must be exactly 11 digits.");

                    if (!input.StartsWith("09"))
                        throw new Exception("Contact must start with 09.");

                    return input;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("ERROR: " + ex.Message);
                }
            }
        }
        public static string GetText(string prompt)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    string input = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(input))
                        throw new Exception("Input cannot be empty or spaces only.");

                    input = input.Trim();

                    if (int.TryParse(input, out _))
                        throw new Exception("Invalid input. Please enter letters only.");

                    if (input.All(char.IsDigit))
                        throw new Exception("Invalid input. Letters required.");

                    return input;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("ERROR: " + ex.Message);
                }
            }
        }
    }
}