using System.Runtime.InteropServices;

public class Book
{
    public int Id {get;set;}
    public string Title{get;set;}=string.Empty;
    public string Author{get;set;}=string.Empty;
    public Book(int id,string title, string author)
    {
        this.Id=id;
        this.Title=title;
        this.Author=author;
    }

}