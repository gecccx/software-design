namespace lab3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public class Book
        {
            public string Title { get; set; }
            public string Author { get; set; }


            public virtual string GetInfo()
            {
                return $"[Book] {Title} by {Author}";
            }
        }

        public class AudioBook : Book
        {
            public double Duration { get; set; }
            public string Narrator { get; set; }

            public override string GetInfo()
            {
                return $"[AudioBook] {Title} - Narrated by {Narrator} ({Duration} hrs)";
            }
        }

        private void DisplayBooks(Book[] books)
        {

            BookListBox.Items.Clear();

            foreach (Book b in books)
            {

                BookListBox.Items.Add(b.GetInfo());
            }
        }

        public class Magazine : Book
        {
            public int IssueNumber { get; set; }

            public override string GetInfo()
            {
                return $"[Magazine] {Title} - Issue #{IssueNumber}";
            }
        }


        public class Ebook : Book
        {
            public string FileFormat { get; set; }

            public override string GetInfo()
            {
                return $"[Ebook] {Title} by {Author} ({FileFormat})";
            }
        }

        public class Textbook : Book
        {
            public string Subject { get; set; }

            public override string GetInfo()
            {
                return $"[Textbook] {Title} - Subject: {Subject}";
            }
        }

        private void BookListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnShowInfo_Click_1(object sender, EventArgs e)
        {
            Book[] library = new Book[]
          {
                new Book
                {
                    Title = "To Kill a Mockingbird",
                    Author = "Harper Lee"
                },
                new Magazine
                {
                    Title = "The Storm",
                    Author = "Luke Mogelson",
                    IssueNumber = 45
                },
                new Ebook
                {
                    Title = "The Alchemist",
                    Author = "Paulo Coelho",
                    FileFormat = "PDF"
                },
                new Textbook
                {
                    Title = "\nPhysics for Scientists and Engineers",
                    Author = "Raymond A. Serway and John W. Jewett",
                    Subject = "Physics"
                },
                new AudioBook
                {
                    Title = "Yes Please",
                    Author = "Amy Poehler",
                    Narrator = "Amy Poehler",
                    Duration = 7.10
                },
          };

            DisplayBooks(library);
        }
    }
    
}
