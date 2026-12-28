#nullable enable

using System;

class Program
{
    static void Main()
    {
        // Create a Book class with a Title (string) and Pages (int). Create a Book object
        // and store it in a variable of type object. Print it.
        Book book = new Book("Clean Code", 464);
        object stored = book;

        Console.WriteLine("book.Title = " + book.Title + ", book.Pages = " + book.Pages);
        Console.WriteLine("stored in an object and printed: " + stored);
        Console.WriteLine("same object? " + ReferenceEquals(book, stored));
        Console.WriteLine();

        // Using the Book class above, print the result of calling ToString(), Equals()
        // (compare book with itself), GetHashCode(), and GetType() on book.
        Console.WriteLine("book.ToString()    = " + book.ToString());
        Console.WriteLine("book.Equals(book)  = " + book.Equals(book));
        Console.WriteLine("book.GetHashCode() = " + book.GetHashCode());
        Console.WriteLine("book.GetType()     = " + book.GetType());
        Console.WriteLine();

        // Look at the line below. Is it a compile-time error, a runtime error, or a
        // logical error? Fix it.
        // int pages = "464";
        int pages = 464;

        Console.WriteLine("int pages = 464;  ->  pages = " + pages);
        Console.WriteLine();

        // Write code that divides 10 by 0 inside a try block, catches the exception,
        // prints "Cannot divide by zero", and then prints "Done" in a finally block.
        try
        {
            int zero = 0;
            int result = 10 / zero;
            Console.WriteLine("Result = " + result);
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Cannot divide by zero");
        }
        finally
        {
            Console.WriteLine("Done");
        }

        Console.WriteLine();

        // Declare an int pages = 300; then store it in a double variable without using a cast.
        int bookPages = 300;
        double pagesAsDouble = bookPages;

        Console.WriteLine("int pages = " + bookPages);
        Console.WriteLine("double pagesAsDouble = " + pagesAsDouble);
        Console.WriteLine();

        // Declare a double price = 49.99; then convert it into an int using a cast.
        double price = 49.99;
        int wholePrice = (int)price;

        Console.WriteLine("double price = " + price);
        Console.WriteLine("int wholePrice = " + wholePrice + "   (49.99 becomes 49, not 50)");
        Console.WriteLine();

        // Given string pagesText = "464";, convert it into an int using the Convert class.
        string pagesText = "464";
        int convertedPages = Convert.ToInt32(pagesText);

        Console.WriteLine("string pagesText = \"" + pagesText + "\"");
        Console.WriteLine("int pages = Convert.ToInt32(pagesText) = " + convertedPages);
        Console.WriteLine();

        // Given string yearText = "2023";, convert it using int.Parse(). Then given
        // string badText = "abc";, use int.TryParse() to safely try converting it, and
        // print "Invalid number" if it fails.
        string yearText = "2023";
        int parsedYear = int.Parse(yearText);
        Console.WriteLine("int.Parse(\"" + yearText + "\") = " + parsedYear);

        string badText = "abc";
        int number;
        bool worked = int.TryParse(badText, out number);

        if (worked)
        {
            Console.WriteLine("int.TryParse(\"" + badText + "\") worked, value = " + number);
        }
        else
        {
            Console.WriteLine("Invalid number");
        }

        Console.WriteLine();

        // Given int pages = 464;, convert it into a string using ToString() and print its
        // type using GetType() to prove it's now a string.
        string pagesString = pages.ToString();

        Console.WriteLine("pagesText = \"" + pagesString + "\"");
        Console.WriteLine("pagesText.GetType() = " + pagesString.GetType());
        Console.WriteLine();

        // Declare int copies = 100;. Box it into an object variable, then unbox it back
        // into a new int variable, and print both.
        int copies = 100;
        object boxed = copies;
        int unboxed = (int)boxed;

        Console.WriteLine("int copies   = " + copies);
        Console.WriteLine("object boxed = " + boxed + "   (the boxed int)");
        Console.WriteLine("int unboxed  = " + unboxed);
        Console.WriteLine();

        // Declare an int? year = null;. Print whether it has a value, then assign it 2023
        // and print its value.
        int? year = null;

        Console.WriteLine("year = null  ->  year.HasValue = " + year.HasValue);

        year = 2023;

        Console.WriteLine("year = 2023  ->  year.HasValue = " + year.HasValue);
        Console.WriteLine("year.Value = " + year.Value);
        Console.WriteLine();

        // Declare a string? reviewer = null;. Print whether it is null.
        string? reviewer = null;
        bool isNull = reviewer == null;

        Console.WriteLine("reviewer == null -> " + isNull);
        Console.WriteLine();

        // Declare a Book? book = null;. Use ?. to safely read book.Title without
        // crashing the program, and print the result.
        Book? emptyBook = null;
        string? title = emptyBook?.Title;

        if (title == null)
        {
            Console.WriteLine("book is null, so book?.Title gave null and nothing crashed");
        }
        else
        {
            Console.WriteLine("Title = " + title);
        }

        Console.WriteLine();

        // Using title from the previous question, use ?? to print "Untitled" if title is
        // null. Then use ??= to assign title the value "Untitled" only if it's still null.
        string shownTitle = title ?? "Untitled";
        Console.WriteLine("title ?? \"Untitled\" -> " + shownTitle);

        if (title == null)
        {
            Console.WriteLine("title is still      -> null");
        }
        else
        {
            Console.WriteLine("title is still      -> " + title);
        }

        title ??= "Untitled";
        Console.WriteLine("after title ??= \"Untitled\" -> title = " + title);
        Console.WriteLine();

        // Given string? name = "Ahmed"; (you are sure it's not null here), assign it to a
        // non-nullable string confirmedName using the ! operator.
        string? name = "Ahmed";
        string confirmedName = name!;

        Console.WriteLine("confirmedName = " + confirmedName);
        Console.WriteLine("confirmedName.GetType() = " + confirmedName.GetType());
    }
}

class Book
{
    public string Title;
    public int Pages;

    public Book(string title, int pages)
    {
        Title = title;
        Pages = pages;
    }
}
