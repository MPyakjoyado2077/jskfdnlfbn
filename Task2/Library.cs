using System;

public class Library:ILibrary
{
    List<Book>_books=new List<Book>(){};
    public void AddBook(Book book)
    {
        _books.Add(book);
    }
    public void DisplayBook (Book book)

    {System.Console.WriteLine("====================================================================================");
        foreach (var item in _books)
    {
     System.Console.WriteLine(item);   
    }System.Console.WriteLine("====================================================================================");
    
    }
    public void UpdateBook( string Title, string Author)
    {
    var a= Console.ReadLine();
    var b= Console.ReadLine();
         string title= a;
         string author=b;
    
    }
    public void DeleteBook(Book book)
    {
        _books.Remove(book);
    }
    public void SearchByTitle(Book book)
    
    {foreach (var item in _books)
    {
    _books.FindAll(x => item.Title==item.Title );
    System.Console.WriteLine(_books);}  

    }
    public void  SearchByAuthor(Book book)
    
    {foreach (var item in _books)
    {
    _books.FindAll(x => item.Title== item.Title );
    System.Console.WriteLine(_books);}    }
}