using System.Security.Principal;

public interface ILibrary 
{
    
    public void AddBook(Book book)
    {}
    public void DisplayBook (Book book)
    {}
    public void DeleteBook(Book book)
    {}
    public void UpdateBook (Book book)
    {
        
    }
    
public string SearchByTitle(string title)
    {}
    public string SearchByAuthor(string author){}
}