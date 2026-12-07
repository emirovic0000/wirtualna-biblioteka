from datetime import date, timedelta


class Book:
    def __init__(self, title: str, author: str):
        self.title = title
        self.author = author
        self.available = True

    def __str__(self):
        status = "Dostępna" if self.available else "Wypożyczona"
        return f"'{self.title}' - {self.author} [{status}]"


class Member:
    def __init__(self, name: str, member_id: int):
        self.name = name
        self.member_id = member_id


class Loan:
    def __init__(self, book: Book, member: Member, days: int = 14):
        self.book = book
        self.member = member
        self.loan_date = date.today()
        self.due_date = self.loan_date + timedelta(days=days)
        self.returned = False

    def borrow(self) -> bool:
        if not self.book.available:
            print(f"Błąd: Książka '{self.book.title}' jest już wypożyczona.")
            return False
        self.book.available = False
        print(f"Wypożyczono '{self.book.title}' dla {self.member.name} (termin zwrotu: {self.due_date}).")
        return True

    def return_book(self):
        if not self.returned:
            self.returned = True
            self.book.available = True
            print(f"Zwrócono książkę '{self.book.title}' przez {self.member.name}.")


def main():
    book1 = Book("Wiedźmin: Ostatnie życzenie", "Andrzej Sapkowski")
    book2 = Book("Czysty kod", "Robert C. Martin")
    member1 = Member("Jan Kowalski", 1)

    print("Stan początkowy:")
    print(book1)
    print(book2)

    loan1 = Loan(book1, member1, days=14)
    loan1.borrow()

    print("\nPo wypożyczeniu:")
    print(book1)

    # Próba ponownego wypożyczenia tej samej książki
    loan2 = Loan(book1, member1, days=7)
    loan2.borrow()

    loan1.return_book()

    print("\nPo zwrocie:")
    print(book1)


if __name__ == "__main__":
    main()
