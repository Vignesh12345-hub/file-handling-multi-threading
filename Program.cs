using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static List<string> notes = new List<string>();
    static string folderPath = "C:\\Gss Projects\\File Handling\\BasicFileHandling\\BasicFileHandling\\data";
    static string filePath = Path.Combine(folderPath, "notes.txt");

    static void Main()
    {
        Directory.CreateDirectory(folderPath);

        while (true)
        {
            Console.WriteLine("1 Add Note");
            Console.WriteLine("2 View Notes");
            Console.WriteLine("3 Search Notes");
            Console.WriteLine("4 Save Notes to File");
            Console.WriteLine("5 Exit");

            Console.Write("Enter your choice: ");
            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid input. Please enter a number between 1 and 5.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    AddNote();
                    break;

                case 2:
                    ViewNotes();
                    break;

                case 3:
                    SearchNotes();
                    break;

                case 4:
                    SaveNotes();
                    break;

                case 5:
                    return;

                default:
                    Console.WriteLine("Invalid choice. Please select a valid option.");
                    break;
            }
        }
    }

    static void AddNote()
    {
        Console.Write("Enter note: ");
        string note = Console.ReadLine();

        notes.Add(note);
    }

    static void ViewNotes()
    {
        if (notes.Count == 0)
        {
            Console.WriteLine("No notes available.");
            return;
        }

        foreach (string note in notes)
        {
            Console.WriteLine(note);
        }
    }

    static void SearchNotes()
    {
        Console.Write("Enter keyword: ");
        string keyword = Console.ReadLine();

        bool found = false;
        foreach (string note in notes)
        {
            if (note.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(note);
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("No matching notes found.");
        }
    }

    static void SaveNotes()
    {
        File.WriteAllLines(filePath, notes);
        Console.WriteLine("Notes saved to file.");
    }
}
