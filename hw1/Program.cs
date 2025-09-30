using System;
using System.Collections.Generic;

class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public string ISBN { get; set; }
    public int Copies { get; set; }

    public Book(string title, string author, string isbn, int copies)
    {
        Title = title;
        Author = author;
        ISBN = isbn;
        Copies = copies;
    }
}

class Reader
{
    public string Name { get; set; }
    public int Id { get; set; }

    public Reader(string name, int id)
    {
        Name = name;
        Id = id;
    }
}

class Library
{
    private List<Book> books = new List<Book>();
    private List<Reader> readers = new List<Reader>();

    public void AddBook(Book book)
    {
        books.Add(book);
        Console.WriteLine("Book added: " + book.Title);
    }

    public void RemoveBook(string isbn)
    {
        Book book = books.Find(b => b.ISBN == isbn);
        if (book != null)
        {
            books.Remove(book);
            Console.WriteLine("Book removed: " + book.Title);
        }
        else
        {
            Console.WriteLine("Book not found");
        }
    }

    public void RegisterReader(Reader reader)
    {
        readers.Add(reader);
        Console.WriteLine("Reader registered: " + reader.Name);
    }

    public void RemoveReader(int id)
    {
        Reader reader = readers.Find(r => r.Id == id);
        if (reader != null)
        {
            readers.Remove(reader);
            Console.WriteLine("Reader removed: " + reader.Name);
        }
        else
        {
            Console.WriteLine("Reader not found");
        }
    }

    public void BorrowBook(string isbn, int readerId)
    {
        Book book = books.Find(b => b.ISBN == isbn);
        Reader reader = readers.Find(r => r.Id == readerId);

        if (book == null || reader == null)
        {
            Console.WriteLine("Book or reader not found");
            return;
        }
        if (book.Copies > 0)
        {
            book.Copies--;
            Console.WriteLine(reader.Name + " borrowed " + book.Title);
        }
        else
        {
            Console.WriteLine("No copies available");
        }
    }

    public void ReturnBook(string isbn, int readerId)
    {
        Book book = books.Find(b => b.ISBN == isbn);
        Reader reader = readers.Find(r => r.Id == readerId);

        if (book == null || reader == null)
        {
            Console.WriteLine("Book or reader not found");
            return;
        }

        book.Copies++;
        Console.WriteLine(reader.Name + " returned " + book.Title);
    }

    public void ShowBooks()
    {
        Console.WriteLine("\nBooks in library:");
        foreach (var b in books)
            Console.WriteLine(b.Title + " (" + b.Author + ") - ISBN: " + b.ISBN + ", Copies: " + b.Copies);
    }
}

class Program
{
    static void Main()
    {
        Library library = new Library();

        Book book1 = new Book("Crime and Punishment", "Dostoevsky", "12345", 3);
        Book book2 = new Book("War and Peace", "Tolstoy", "67890", 2);

        library.AddBook(book1);
        library.AddBook(book2);
        library.ShowBooks();

        Reader reader1 = new Reader("John", 1);
        Reader reader2 = new Reader("Anna", 2);

        library.RegisterReader(reader1);
        library.RegisterReader(reader2);

        library.BorrowBook("12345", 1);
        library.BorrowBook("12345", 2);
        library.ShowBooks();

        library.ReturnBook("12345", 1);
        library.ShowBooks();

        library.RemoveBook("67890");
        library.RemoveReader(2);
        library.ShowBooks();
    }
}
