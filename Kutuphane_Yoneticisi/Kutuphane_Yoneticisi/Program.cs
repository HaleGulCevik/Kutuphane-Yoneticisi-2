
using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.X86;
using System.Threading.Tasks;

namespace calistir
{
    public class Program
    {

        public static void Main(string[] args)
        {

            BookManager bmanager = new BookManager();
            MemberManager manager = new MemberManager();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Kütüphane sistemine hoş geldiniz");
            Console.ResetColor();
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Üye eklemek için : 1  Kitap eklemek için : 2  Kitap ödünç almak için : 3  Sistemden çıkış yapmak için : 0 ");

                Console.WriteLine("Mevcut üyeleri listelemek için : 4  Mevcut kitapları listelemek için : 5  Kitap iade için : 6");
                Console.ResetColor();
                int UserInput = Convert.ToInt32(Console.ReadLine());



                if (UserInput == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Sistemden çıkıldı");
                    Console.ResetColor();
                    break;
                }
                else if (UserInput == 1)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Yetişkin üye eklemek için : 1  Çocuk üye eklemek için : 2");
                    Console.ResetColor();
                    int UserInput2 = Convert.ToInt32(Console.ReadLine());
                    if (UserInput2 == 1)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write("Ad : ");
                        Console.ResetColor();
                        string name = Console.ReadLine();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write("Soyad : ");
                        Console.ResetColor();
                        string surname = Console.ReadLine();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write("Yaş: ");
                        Console.ResetColor();

                        int age = Convert.ToInt32(Console.ReadLine());
                        if (age < 18)
                        {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine("Bir çocuk yetişkin olarak kaydedilemez!");
                            Console.ResetColor();
                            break;
                        }

                        AdultMember Amember = new AdultMember();
                        Amember.Name = name;
                        Amember.Age = age;
                        Amember.Surname = surname;


                        manager.AddMember(Amember);
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("Üye başarıyla eklendi!");
                        Console.ResetColor();

                    }
                    else if (UserInput2 == 2)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write("Ad : ");
                        Console.ResetColor();
                        string name1 = Console.ReadLine();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write("Soyad : ");
                        Console.ResetColor();
                        string surname1 = Console.ReadLine();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write("Yaş: ");
                        Console.ResetColor();
                        int age1 = Convert.ToInt32(Console.ReadLine());
                        if (age1 >= 18)
                        {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine("Yetişkin biri çocuk olarak kaydedilemez!");
                            Console.ResetColor();
                            break;
                        }
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write("Veli Adı : ");
                        Console.ResetColor();
                        string Pname = Console.ReadLine();

                        ChildMember Cmember = new ChildMember();
                        Cmember.Name = name1;
                        Cmember.Age = age1;
                        Cmember.Surname = surname1;
                        Cmember.ParentName = Pname;

                        manager.AddMember(Cmember);

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("Üye başarıyla eklendi!");
                        Console.ResetColor();
                    }

                }
                else if (UserInput == 4)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\n--- Mevcut Üyeler ---");
                    foreach (var m in manager.GetMembers())
                    {
                        Console.WriteLine($"{m.Name} {m.Surname} - Yaş : {m.Age} ");
                        if (m is ChildMember ch)
                        {
                            Console.Write("Veli Adı : ");
                            Console.WriteLine(ch.ParentName);
                        }
                        Console.WriteLine($"Üye numarası: {m.Id}");

                        Console.WriteLine(" ");
                        
                    }
                    Console.ResetColor();
                }

                else if (UserInput == 2)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("Kitabın Adı : ");
                    Console.ResetColor();
                    string bookname = Console.ReadLine();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("Yazarının Adı : ");
                    Console.ResetColor();
                    string authorname = Console.ReadLine();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("Basın Yılı : ");
                    Console.ResetColor();
                    int year = Convert.ToInt32(Console.ReadLine());
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Kitap Çocuklara Uygun mu? e/h : ");
                    Console.ResetColor();
                    char isForEveryone = Console.ReadLine()[0];


                    Book B1 = new Book();
                    B1.IsBarrowed = false;
                    B1.BookName = bookname;
                    B1.AuthorName = authorname;
                    B1.YearPublished = year;
                    if (isForEveryone == 'e')
                    {
                        B1.IsForEveryone = true;
                    }
                    else if (isForEveryone == 'h')
                    {
                        B1.IsForEveryone = false;
                    }
                    bmanager.AddBook(B1);



                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("Kitap başarıyla eklendi!");
                    Console.ResetColor();
                }
                else if (UserInput == 5)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\n--- Mevcut Kitaplar ---");
                    foreach (var b in bmanager.GetBooks())
                    {
                        Console.WriteLine($"{b.BookName}  - Kitabın Yazarı : {b.AuthorName} - Basım Yılı : {b.YearPublished}");
                        Console.WriteLine($"Kitabın numarası : {b.Ide}");
                        if (b.IsBarrowed == true)
                        {
                            Console.WriteLine("Kitap Ödünç alınmış ");

                        }
                        else
                        {
                            Console.WriteLine("Kitap ödünç alınmamış ");
                        }
                        if (b.IsForEveryone == true)
                        {
                            Console.WriteLine("Kitap çocuklara uygun ");

                        }
                        else
                        {
                            Console.WriteLine("Kitap çocuklara uygun değil ");
                        }
                        Console.WriteLine(" ");

                    }
                }
                else if (UserInput == 3)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Kitap ödünç alabilmek için lütfen gerekli bilgileri giriniz: ");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("Üye ID: ");
                    Console.ResetColor();
                    int memberId = Convert.ToInt32(Console.ReadLine());
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("Kitap ID: ");
                    Console.ResetColor();
                    int bookId = Convert.ToInt32(Console.ReadLine());

                    LibraryManager libManager = new LibraryManager(manager, bmanager);
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    if (libManager.BorrowBook(memberId, bookId))
                        Console.WriteLine("Kitap ödünç verildi!");
                    else
                        Console.WriteLine("Kitap ödünç verilemedi!");

                    Console.ResetColor();
                }
                else if (UserInput == 6)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Kitap iade etmek için lütfen gerekli bilgileri giriniz:");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("Üye ID: ");
                    Console.ResetColor();
                    int memberId = Convert.ToInt32(Console.ReadLine());
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("Kitap ID: ");
                    Console.ResetColor();
                    int bookId = Convert.ToInt32(Console.ReadLine());

                    LibraryManager libManager = new LibraryManager(manager, bmanager);
                    Console.ForegroundColor = ConsoleColor.Green;
                    if (libManager.ReturnBook(memberId, bookId))
                        Console.WriteLine("Kitap başarıyla iade edildi!");
                    else
                        Console.WriteLine("Kitap iade edilemedi!");
                }
                Console.ResetColor();
            }

        }

        public class Book
        {
            public bool IsForEveryone;
            private static int NextIde = 1;
            public string BookName { get; set; }
            public string AuthorName { get; set; }
            public int YearPublished { get; set; }
            public bool IsBarrowed { get; set; }
            public int Ide { get; private set; }
            public Book()
            {
                Ide = NextIde;
                NextIde++;
            }

            public Book(string bookName, string authorName, int yearPublished, bool isBarrowed, bool ısForEveryone) : this()
            {
                BookName = bookName;
                AuthorName = authorName;
                YearPublished = yearPublished;
                IsBarrowed = isBarrowed;
                IsForEveryone = ısForEveryone;
            }
        }
        public class LibraryManager
        {
            private MemberManager memberManager;
            private BookManager bookManager;

            public LibraryManager(MemberManager mm, BookManager bm)
            {
                memberManager = mm;
                bookManager = bm;
            }

            public bool BorrowBook(int memberId, int bookId)
            {
                var member = memberManager.GetMemberById(memberId);
                var book = bookManager.GetBookById(bookId);

                if (member == null || book == null)
                    return false;

                if (book.IsBarrowed)
                    return false;
                if (member is ChildMember)
                {
                    if (book.IsForEveryone == false)
                        return false;
                }

                book.IsBarrowed = true;
                member.BorrowedBookIds.Add(bookId);

                return true;
            }
            public bool ReturnBook(int memberId, int bookId)
            {
                var member = memberManager.GetMemberById(memberId);
                var book = bookManager.GetBookById(bookId);


                if (member == null || book == null)
                    return false;

                if (!book.IsBarrowed)
                    return false;

                if (!member.BorrowedBookIds.Contains(bookId))
                    return false;

                book.IsBarrowed = false;
                member.BorrowedBookIds.Remove(bookId);

                return true;
            }
        }
        public class Member
        {
            public List<int> BorrowedBookIds { get; set; } = new List<int>();
            public static int NextId = 1;
            public int Id { get; private set; }
            public Member()
            {
                Id = NextId;
                NextId++;
            }

            public string Name { get; set; }
            public string Surname { get; set; }
            public int Age { get; set; }
            public Member(string name, string surname, int age)
            {
                Name = name;
                Surname = surname;
                Age = age;
            }


        }

        public class AdultMember : Member
        {
            public AdultMember() : base() { }
        }
        public class ChildMember : Member
        {
            public string ParentName { get; set; }

            public ChildMember() : base() { }
            public ChildMember(string parentName) : base()
            {
                ParentName = parentName;
            }
            /*public void DidParentAprove()
            {
                bool yesno = false;
            }
            */
        }

        public class MemberManager
        {
            private List<Member> members = new List<Member>();

            public void AddMember(Member member)
            {
                members.Add(member);
            }

            public void RemoveMember(Member member)
            {
                members.Remove(member);
            }

            public List<Member> GetMembers()
            {
                return members;
            }

            public Member GetMemberById(int id)
            {
                return members.Find(m => m.Id == id);
            }
        }
        public class BookManager
        {
            private List<Book> books = new List<Book>();

            public void AddBook(Book book)
            {
                books.Add(book);
            }
            public List<Book> GetBooks()
            {
                return books;
            }

            public Book GetBookById(int id)
            {
                return books.Find(b => b.Ide == id);
            }
        }
    }
}

