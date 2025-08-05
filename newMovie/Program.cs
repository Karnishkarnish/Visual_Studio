using System.Diagnostics;

namespace day1w
{
    public enum Type
    {
        Action,
        Comedy,
        Drama,
        Thriller
    }


    struct Movie
    {
        public string movieName;
        public int ticketPrice;
        public Type genre;

        public Movie(string _movieName, int _ticketPrice, Type _genre)
        {
            movieName = _movieName;
            ticketPrice = _ticketPrice;
            genre = _genre;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Movie m1 = new Movie();
            m1.movieName = "Avengers";
            m1.ticketPrice = 120;
            m1.genre = Type.Action;

            m1.movieName = "Jumanji";
            m1.ticketPrice = 200;
            m1.genre = Type.Comedy;

            Console.WriteLine("Movie: " + m1.movieName + ", Price: " + m1.ticketPrice + ", Genre: " + m1.genre);
            Console.WriteLine("Movie: " + m1.movieName + ", Price: " + m1.ticketPrice + ", Genre: " + m1.genre);

            Movie m2 = new Movie("Inception", 200, Type.Thriller);
            Console.WriteLine("Movie: " + m2.movieName + ", Price: " + m2.ticketPrice + ", Genre: " + m2.genre);

            Movie m3 = new Movie()
            {
                movieName = "Titanic",
                ticketPrice = 150,
                genre = Type.Drama
            };

            List<Movie> movieList = new List<Movie> { m1, m2, m3 };
            Func<List<Movie>, int> totalMovies = list => list.Count;
            Console.Write("Anonymous out - Total movies: " + totalMovies(movieList));

            Func<List<Movie>, int> totalPrice = list => list.Sum(m => m.ticketPrice);
            Console.Write("\nAnonymous out - Total price: " + totalPrice(movieList));

       
            Func<List<Movie>, int> maxPrice = list => list.Max(m => m.ticketPrice);
            Console.Write("\nAnonymous out - Max price: " + maxPrice(movieList));


            Func<List<Movie>, int> minPrice = list => list.Min(m => m.ticketPrice);
            Console.Write("\nAnonymous out - Min price: " + minPrice(movieList));

            var moviesUnder200 = movieList.Where(m => m.ticketPrice < 200);

            Console.WriteLine("\n\nMovies with ticket price less than 200:");
            foreach (var movie in moviesUnder200)
            {
                Console.WriteLine($"Movie: {movie.movieName}, Price: {movie.ticketPrice}, Genre: {movie.genre}");
            }

        }
    }
}
