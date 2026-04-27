using MovieLibrary.Models;

namespace MovieLibrary.DataStructures
{
    public class MovieHashtable
    {
        private Dictionary<string, Movie> table = new Dictionary<string, Movie>();

        public void Insert(Movie movie)
        {
            if (table.ContainsKey(movie.MovieID))
                throw new InvalidOperationException($"Movie ID '{movie.MovieID}' already exists.");
            table[movie.MovieID] = movie;
        }

        public Movie? GetByID(string movieID)
        {
            return table.TryGetValue(movieID, out Movie? movie) ? movie : null;
        }

        public bool Remove(string movieID) => table.Remove(movieID);
        public bool Contains(string movieID) => table.ContainsKey(movieID);
        public IEnumerable<Movie> GetAll() => table.Values;
        public int Count => table.Count;
    }
}
