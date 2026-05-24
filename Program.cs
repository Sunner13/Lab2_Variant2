using System;
using System.Collections;
using System.Collections.Generic;

namespace Lab2_Variant2
{
    // =========================================================
    // ENUM
    // =========================================================
    public enum Frequency
    {
        Weekly,
        Monthly,
        Yearly
    }

    // =========================================================
    // INTERFACE
    // =========================================================
    public interface IRateAndCopy
    {
        double Rating { get; }
        object DeepCopy();
    }

    // =========================================================
    // PERSON
    // =========================================================
    public class Person
    {
        private string firstName;
        private string lastName;
        private DateTime birthDate;

        public Person(string firstName, string lastName, DateTime birthDate)
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.birthDate = birthDate;
        }

        public Person()
        {
            firstName = "Default";
            lastName = "Person";
            birthDate = new DateTime(2000, 1, 1);
        }

        public string FirstName
        {
            get => firstName;
            init => firstName = value;
        }

        public string LastName
        {
            get => lastName;
            init => lastName = value;
        }

        public DateTime BirthDate
        {
            get => birthDate;
            init => birthDate = value;
        }

        public int BirthYear
        {
            get => birthDate.Year;
            set => birthDate = new DateTime(value, birthDate.Month, birthDate.Day);
        }

        public override string ToString()
        {
            return $"{firstName} {lastName}, {birthDate.ToShortDateString()}";
        }

        public virtual string ToShortString()
        {
            return $"{lastName} {firstName}";
        }

        public override bool Equals(object obj)
        {
            if (obj is Person p)
            {
                return firstName == p.firstName &&
                       lastName == p.lastName &&
                       birthDate == p.birthDate;
            }

            return false;
        }

        public static bool operator ==(Person p1, Person p2)
        {
            if (ReferenceEquals(p1, p2))
                return true;

            if (p1 is null || p2 is null)
                return false;

            return p1.Equals(p2);
        }

        public static bool operator !=(Person p1, Person p2)
        {
            return !(p1 == p2);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(firstName, lastName, birthDate);
        }

        public virtual object DeepCopy()
        {
            return new Person(firstName, lastName, birthDate);
        }
    }

    // =========================================================
    // ARTICLE
    // =========================================================
    public class Article : IRateAndCopy
    {
        public Person Author { get; set; }
        public string Title { get; set; }
        public double Rating { get; set; }

        public Article(Person author, string title, double rating)
        {
            Author = author;
            Title = title;
            Rating = rating;
        }

        public Article()
        {
            Author = new Person();
            Title = "Default";
            Rating = 0;
        }

        public override string ToString()
        {
            return $"Стаття: {Title}, Автор: {Author.ToShortString()}, Рейтинг: {Rating}";
        }

        public virtual object DeepCopy()
        {
            return new Article(
                (Person)Author.DeepCopy(),
                Title,
                Rating
            );
        }
    }

    // =========================================================
    // EDITION
    // =========================================================
    public class Edition
    {
        protected string title;
        protected DateTime releaseDate;
        protected int circulation;

        public Edition(string title, DateTime releaseDate, int circulation)
        {
            this.title = title;
            this.releaseDate = releaseDate;
            Circulation = circulation;
        }

        public Edition()
        {
            title = "Default Edition";
            releaseDate = DateTime.Now;
            circulation = 1;
        }

        public string Title
        {
            get => title;
            init => title = value;
        }

        public DateTime ReleaseDate
        {
            get => releaseDate;
            init => releaseDate = value;
        }

        public int Circulation
        {
            get => circulation;
            init
            {
                if (value < 0)
                    throw new ArgumentException("Тираж не може бути від'ємним!");

                circulation = value;
            }
        }

        public virtual object DeepCopy()
        {
            return new Edition(title, releaseDate, circulation);
        }

        public override bool Equals(object obj)
        {
            if (obj is Edition e)
            {
                return title == e.title &&
                       releaseDate == e.releaseDate &&
                       circulation == e.circulation;
            }

            return false;
        }

        public static bool operator ==(Edition e1, Edition e2)
        {
            if (ReferenceEquals(e1, e2))
                return true;

            if (e1 is null || e2 is null)
                return false;

            return e1.Equals(e2);
        }

        public static bool operator !=(Edition e1, Edition e2)
        {
            return !(e1 == e2);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(title, releaseDate, circulation);
        }

        public override string ToString()
        {
            return $"Назва: {title}, Дата: {releaseDate.ToShortDateString()}, Тираж: {circulation}";
        }
    }

    // =========================================================
    // MAGAZINE ENUMERATOR
    // =========================================================
    public class MagazineEnumerator : IEnumerator
    {
        private ArrayList articles;
        private ArrayList editors;

        private int position = -1;

        public MagazineEnumerator(ArrayList articles, ArrayList editors)
        {
            this.articles = articles;
            this.editors = editors;
        }

        public object Current
        {
            get
            {
                return articles[position];
            }
        }

        public bool MoveNext()
        {
            while (++position < articles.Count)
            {
                Article article = (Article)articles[position];

                bool isEditor = false;

                foreach (Person editor in editors)
                {
                    if (editor == article.Author)
                    {
                        isEditor = true;
                        break;
                    }
                }

                if (!isEditor)
                    return true;
            }

            return false;
        }

        public void Reset()
        {
            position = -1;
        }
    }

    // =========================================================
    // MAGAZINE
    // =========================================================
    public class Magazine : Edition, IRateAndCopy, IEnumerable
    {
        private Frequency frequency;
        private ArrayList editors;
        private ArrayList articles;

        public Magazine(
            string title,
            Frequency frequency,
            DateTime releaseDate,
            int circulation)
            : base(title, releaseDate, circulation)
        {
            this.frequency = frequency;
            editors = new ArrayList();
            articles = new ArrayList();
        }

        public Magazine() : base()
        {
            frequency = Frequency.Monthly;
            editors = new ArrayList();
            articles = new ArrayList();
        }

        public Frequency Frequency
        {
            get => frequency;
            init => frequency = value;
        }

        public ArrayList Articles
        {
            get => articles;
        }

        public ArrayList Editors
        {
            get => editors;
        }

        public double Rating
        {
            get
            {
                if (articles.Count == 0)
                    return 0;

                double sum = 0;

                foreach (Article a in articles)
                    sum += a.Rating;

                return sum / articles.Count;
            }
        }

        public Edition Edition
        {
            get
            {
                return new Edition(title, releaseDate, circulation);
            }

            init
            {
                title = value.Title;
                releaseDate = value.ReleaseDate;
                circulation = value.Circulation;
            }
        }

        public void AddArticles(params Article[] newArticles)
        {
            articles.AddRange(newArticles);
        }

        public void AddEditors(params Person[] newEditors)
        {
            editors.AddRange(newEditors);
        }

        public override string ToString()
        {
            string result =
                base.ToString() +
                $"\nПеріодичність: {frequency}\n";

            result += "\nРедактори:\n";

            foreach (Person p in editors)
                result += p + "\n";

            result += "\nСтатті:\n";

            foreach (Article a in articles)
                result += a + "\n";

            return result;
        }

        public virtual string ToShortString()
        {
            return base.ToString() +
                   $"\nПеріодичність: {frequency}" +
                   $"\nСередній рейтинг: {Rating:F2}";
        }

        public override object DeepCopy()
        {
            Magazine copy = new Magazine(
                title,
                frequency,
                releaseDate,
                circulation
            );

            foreach (Person p in editors)
                copy.editors.Add(p.DeepCopy());

            foreach (Article a in articles)
                copy.articles.Add(a.DeepCopy());

            return copy;
        }

        // IEnumerable
        public IEnumerator GetEnumerator()
        {
            return new MagazineEnumerator(articles, editors);
        }

        // yield articles where author is editor
        public IEnumerable GetArticlesWithEditors()
        {
            foreach (Article article in articles)
            {
                foreach (Person editor in editors)
                {
                    if (article.Author == editor)
                    {
                        yield return article;
                    }
                }
            }
        }

        // yield editors without articles
        public IEnumerable GetEditorsWithoutArticles()
        {
            foreach (Person editor in editors)
            {
                bool hasArticle = false;

                foreach (Article article in articles)
                {
                    if (article.Author == editor)
                    {
                        hasArticle = true;
                        break;
                    }
                }

                if (!hasArticle)
                    yield return editor;
            }
        }

        // rating filter
        public IEnumerable GetArticlesWithRating(double minRating)
        {
            foreach (Article article in articles)
            {
                if (article.Rating > minRating)
                    yield return article;
            }
        }

        // title filter
        public IEnumerable GetArticlesWithTitle(string text)
        {
            foreach (Article article in articles)
            {
                if (article.Title.Contains(text))
                    yield return article;
            }
        }
    }

    // =========================================================
    // PROGRAM
    // =========================================================
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // ==========================================
            // Equals + HashCode
            // ==========================================
            Edition e1 = new Edition(
                "Science",
                new DateTime(2025, 1, 1),
                1000);

            Edition e2 = new Edition(
                "Science",
                new DateTime(2025, 1, 1),
                1000);

            Console.WriteLine("Reference Equals:");
            Console.WriteLine(Object.ReferenceEquals(e1, e2));

            Console.WriteLine("Object Equals:");
            Console.WriteLine(e1.Equals(e2));

            Console.WriteLine("HashCodes:");
            Console.WriteLine(e1.GetHashCode());
            Console.WriteLine(e2.GetHashCode());

            // ==========================================
            // Exception
            // ==========================================
            try
            {
                Edition bad = new Edition(
                    "Bad",
                    DateTime.Now,
                    -100);
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nПомилка:");
                Console.WriteLine(ex.Message);
            }

            // ==========================================
            // Magazine
            // ==========================================
            Magazine mag = new Magazine(
                "IT Magazine",
                Frequency.Monthly,
                DateTime.Now,
                5000);

            Person p1 = new Person(
                "Іван",
                "Петренко",
                new DateTime(1990, 1, 1));

            Person p2 = new Person(
                "Олена",
                "Коваль",
                new DateTime(1995, 5, 5));

            Person p3 = new Person(
                "Назар",
                "Мельник",
                new DateTime(1988, 3, 10));

            mag.AddEditors(p1, p2, p3);

            Article a1 = new Article(
                p1,
                "C# Advanced",
                9.5);

            Article a2 = new Article(
                p2,
                "ASP.NET Core",
                8.7);

            Article a3 = new Article(
                new Person("Юрій", "Ткач", new DateTime(1999, 2, 2)),
                "AI in 2026",
                9.9);

            mag.AddArticles(a1, a2, a3);

            Console.WriteLine("\nMAGAZINE:");
            Console.WriteLine(mag);

            // ==========================================
            // Edition property
            // ==========================================
            Console.WriteLine("\nEdition property:");
            Console.WriteLine(mag.Edition);

            // ==========================================
            // Deep Copy
            // ==========================================
            Magazine copy = (Magazine)mag.DeepCopy();

            mag.AddArticles(
                new Article(
                    p1,
                    "NEW ARTICLE",
                    1.0));

            Console.WriteLine("\nORIGINAL:");
            Console.WriteLine(mag);

            Console.WriteLine("\nCOPY:");
            Console.WriteLine(copy);

            // ==========================================
            // Rating iterator
            // ==========================================
            Console.WriteLine("\nСтатті з рейтингом > 9:");

            foreach (Article a in mag.GetArticlesWithRating(9))
            {
                Console.WriteLine(a);
            }

            // ==========================================
            // Title iterator
            // ==========================================
            Console.WriteLine("\nСтатті з 'AI':");

            foreach (Article a in mag.GetArticlesWithTitle("AI"))
            {
                Console.WriteLine(a);
            }

            // ==========================================
            // IEnumerable
            // ==========================================
            Console.WriteLine("\nАвтори НЕ редактори:");

            foreach (Article a in mag)
            {
                Console.WriteLine(a);
            }

            // ==========================================
            // Authors are editors
            // ==========================================
            Console.WriteLine("\nАвтори є редакторами:");

            foreach (Article a in mag.GetArticlesWithEditors())
            {
                Console.WriteLine(a);
            }

            // ==========================================
            // Editors without articles
            // ==========================================
            Console.WriteLine("\nРедактори без статей:");

            foreach (Person p in mag.GetEditorsWithoutArticles())
            {
                Console.WriteLine(p);
            }
        }
    }
}