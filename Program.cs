using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace LibraryManagementSystem
{
    class Program
    {
        static List<Books> books = new List<Books>();
        static int nextId = 1;
        static string filePath = "books.json";

        static void SaveAll()
        {
            string json = JsonSerializer.Serialize(books, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        static void LoadAll()
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                books = JsonSerializer.Deserialize<List<Books>>(json) ?? new List<Books>();
                if (books.Count > 0)
                {
                    nextId = books.Max(b => b.Id) + 1;
                }
            }
        }

        static void AddBook()
        {
            Console.WriteLine("Enter book title:");
            string title = Console.ReadLine();

            Console.WriteLine("Enter book author:");
            string author = Console.ReadLine();

            Console.WriteLine("Enter year published:");
            if (!int.TryParse(Console.ReadLine(), out int yearPublished))
            {
                Console.WriteLine("Invalid input. Year must be a number.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Enter number of copies:");
            if (!int.TryParse(Console.ReadLine(), out int copies))
            {
                Console.WriteLine("Invalid input. Copies must be a number.");
                Console.ReadKey();
                return;
            }

            Books book = new Books
            {
                Id = nextId++,
                Title = title,
                Author = author,
                YearPublished = yearPublished,
                Copies = copies
            };

            books.Add(book);
            SaveAll();

            Console.WriteLine("......Book Added Successfully.......");
            Console.ReadKey();
        }

        static void ViewBooks()
        {
            if (books.Count == 0)
            {
                Console.WriteLine("No books available.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Available Books:");
            foreach (var book in books)
            {
                Console.WriteLine($"Id: {book.Id}, Title: {book.Title}, Author: {book.Author}, Year Published: {book.YearPublished}, Copies: {book.Copies}");
            }
            Console.ReadKey();
        }

        static void UpdateBook()
        {
            if (books.Count == 0)
            {
                Console.WriteLine("No books available to update.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Enter Book Id which you want to Update:");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid input. ID must be a number.");
                Console.ReadKey();
                return;
            }

            var book = books.Find(b => b.Id == id);
            if (book != null)
            {
                Console.WriteLine("Enter new book title:");
                book.Title = Console.ReadLine();
                Console.WriteLine("Enter new book author:");
                book.Author = Console.ReadLine();

                Console.WriteLine("Enter new year published:");
                if (int.TryParse(Console.ReadLine(), out int year))
                {
                    book.YearPublished = year;
                }
                else
                {
                    Console.WriteLine("Invalid input. Year not updated.");
                }

                Console.WriteLine("Enter new number of copies:");
                if (int.TryParse(Console.ReadLine(), out int copies))
                {
                    book.Copies = copies;
                }
                else
                {
                    Console.WriteLine("Invalid input. Copies not updated.");
                }

                SaveAll();
                Console.WriteLine("Book Updated Successfully....");
            }
            else
            {
                Console.WriteLine("Book Not Found in the list..");
            }
            Console.ReadKey();
        }

        static void DeleteBook()
        {
            if (books.Count == 0)
            {
                Console.WriteLine("No books available to delete.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Enter Book ID which you want to Delete:");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid input. ID must be a number.");
                Console.ReadKey();
                return;
            }

            var book = books.Find(b => b.Id == id);
            if (book != null)
            {
                books.Remove(book);
                SaveAll();
                Console.WriteLine("Book Deleted Successfully....");
            }
            else
            {
                Console.WriteLine("Book Not Found in the list..");
            }
            Console.ReadKey();
        }

        static void Main(string[] args)
        {
            LoadAll();
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("Library Management System........");
                Console.WriteLine("1. Add Book to List");
                Console.WriteLine("2. View All Books in List");
                Console.WriteLine("3. Update Book in list");
                Console.WriteLine("4. Delete Book from List");
                Console.WriteLine("5. Exit");
                Console.WriteLine("Select Any Operation from 1-5");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddBook();
                        break;
                    case "2":
                        ViewBooks();
                        break;
                    case "3":
                        UpdateBook();
                        break;
                    case "4":
                        DeleteBook();
                        break;
                    case "5":
                        running = false;
                        Console.WriteLine("Exiting the program...");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }

   
}
