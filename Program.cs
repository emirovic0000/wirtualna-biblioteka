using System;

public class Book
{
    public string Title { get; }
    public string Author { get; }
    public bool Available { get; set; } = true;

    public Book(string title, string author)
    {
        Title = title;
        Author = author;
    }

    public override string ToString()
    {
        string status = Available ? "Dostępna" : "Wypożyczona";
        return $"'{Title}' - {Author} [{status}]";
    }
}

public class Member
{
    public string Name { get; }
    public int MemberId { get; }

    public Member(string name, int memberId)
    {
        Name = name;
        MemberId = memberId;
    }
}

public class Loan
{
    public Book Book { get; }
    public Member Member { get; }
    public DateTime LoanDate { get; }
    public DateTime DueDate { get; }
    public bool Returned { get; private set; }

    public Loan(Book book, Member member, int days = 14)
    {
        Book = book;
        Member = member;
        LoanDate = DateTime.Today;
        DueDate = LoanDate.AddDays(days);
        Returned = false;
    }

    public bool Borrow()
    {
        if (!Book.Available)
        {
            Console.WriteLine($"Błąd: Książka '{Book.Title}' jest już wypożyczona.");
            return false;
        }
        Book.Available = false;
        Console.WriteLine($"Wypożyczono '{Book.Title}' dla {Member.Name} (termin zwrotu: {DueDate:yyyy-MM-dd}).");
        return true;
    }

    public void ReturnBook()
    {
        if (!Returned)
        {
            Returned = true;
            Book.Available = true;
            Console.WriteLine($"Zwrócono książkę '{Book.Title}' przez {Member.Name}.");
        }
    }
}

class Program
{
    static void Main()
    {
        Book book1 = new Book("Wiedźmin: Ostatnie życzenie", "Andrzej Sapkowski");
        Book book2 = new Book("Czysty kod", "Robert C. Martin");
        Member member1 = new Member("Jan Kowalski", 1);

        Console.WriteLine("Stan początkowy:");
        Console.WriteLine(book1);
        Console.WriteLine(book2);

        Loan loan1 = new Loan(book1, member1, 14);
        loan1.Borrow();

        Console.WriteLine("\nPo wypożyczeniu:");
        Console.WriteLine(book1);

        Loan loan2 = new Loan(book1, member1, 7);
        loan2.Borrow();

        loan1.ReturnBook();

        Console.WriteLine("\nPo zwrocie:");
        Console.WriteLine(book1);
    }
}
