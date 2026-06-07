namespace Library
{
    public class Book
    {
        public int Id { get; private set; }
        public string Name; 
        public string Author;
        public string Title;

        public Book(int Id, string Name, string Author, string Title)
        {
            this.Id = Id;
            this.Name = Name;
            this.Author = Author;
            this.Title = Title;
        }
    }

    public class Author
    {
        public int Id;
        public string Name;
    }

    class Member
    {
        private int Id;
        public string Name;
    }
    class Borrowing
    {
        public int Id;
        public string BookName { get; set; }
        public  string dateBorrowed { get; set; }
        public string MemberName { get; set; }
    }
}