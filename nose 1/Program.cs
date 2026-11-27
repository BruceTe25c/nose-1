//uppg 1
// if (6 >= 3)
// {
//     Console.WriteLine("Hello, World!");
// }


//uppg 2 and 3
// Console.WriteLine("Enter username:");
// string username = Console.ReadLine();

// Console.WriteLine("Enter Password");
// string password = Console.ReadLine();

// if (username == "kalleanka" && password == "12345")
// {
//     Console.WriteLine("Welcome!");
// }
// else
// {
//     Console.WriteLine("Wrong password or username!!!!!!!!");
// }

// uppg 4
// for (int i = 0; i < 32; i++)
// {
//     Console.WriteLine("Hello, World");
// }
// uppg 5

// string password = "";

// while (password != "12345")
// {
//     Console.WriteLine("Enter password:");
//     password = Console.ReadLine();

//     if (password != "12345")
//     {
//         Console.WriteLine("Wrong password!");
//     }
// }

// Console.WriteLine("Welcome!");

// uppg 6

// Console.WriteLine("Skriv in ett tal:");
// string text = Console.ReadLine();

// bool lyckades = int.TryParse(text, out int tal);

// if (lyckades)
// {
//     Console.WriteLine(tal * 2);
// }

//uppg 7

// bool lyckades = false;

// while (!lyckades)
// {
//     Console.WriteLine("Skriv in ett tal:");
//     string text = Console.ReadLine();

//     lyckades = int.TryParse(text, out int tal);

//     if (lyckades)
//     {
//         Console.WriteLine(tal * 2);
//     }
//     else
//     {
//         Console.WriteLine("Det där är inte en siffra!");
//     }
// }

//uppg 8

// for (int i = 0; i < 5; i++)
// {
//     Console.WriteLine("Skriv in ett tal:");
//     string text = Console.ReadLine();

//     int.TryParse(text, out int tal);

//     if (tal > 5)
//     {
//         Console.WriteLine("Högre än 5!");
//     }
// }

//uppg 9

// bool lyckades = false;

// while (!lyckades)
// {
//     Console.WriteLine("Skriv in ett tal:");
//     string text = Console.ReadLine();

//     lyckades = int.TryParse(text, out int tal);
// }

// Console.WriteLine("Du skrev in ett giltigt tal!");

Console.ReadLine();