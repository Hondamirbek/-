using System;
using BCrypt.Net;

class Program
{
    static void Main()
    {
        string adminHash = BCrypt.Net.BCrypt.HashPassword("admin123");
        string userHash = BCrypt.Net.BCrypt.HashPassword("user123");

        Console.WriteLine("adminHash: " + adminHash);
        Console.WriteLine("userHash: " + userHash);
    }
}
