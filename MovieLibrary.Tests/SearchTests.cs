using MovieLibrary.Models;
using MovieLibrary.Services;
using Xunit;

namespace MovieLibrary.Tests
{
    public class SearchTests
    {
        private MovieService CreateServiceWithMovies()
        {
            var service = new MovieService();
            service.AddMovie(new Movie("M001", "Inception",    "Nolan",             "Sci-Fi", 2010));
            service.AddMovie(new Movie("M002", "The Matrix",   "Wachowski Sisters", "Action", 1999));
            service.AddMovie(new Movie("M003", "Interstellar", "Nolan",             "Sci-Fi", 2014));
            return service;
        }

        [Fact]
        public void LinearSearch_ExactTitle_ReturnsCorrectMovie()
        {
            var results = CreateServiceWithMovies().LinearSearchByTitle("Inception");
            Assert.Single(results);
            Assert.Equal("M001", results[0].MovieID);
        }

        [Fact]
        public void LinearSearch_PartialTitle_ReturnsAllMatches()
        {
            var results = CreateServiceWithMovies().LinearSearchByTitle("inter");
            Assert.Single(results);
            Assert.Equal("Interstellar", results[0].Title);
        }

        [Fact]
        public void LinearSearch_CaseInsensitive_StillFindsMovie()
        {
            var results = CreateServiceWithMovies().LinearSearchByTitle("inception");
            Assert.Single(results);
            Assert.Equal("Inception", results[0].Title);
        }

        [Fact]
        public void LinearSearch_NoMatch_ReturnsEmptyList()
        {
            var results = CreateServiceWithMovies().LinearSearchByTitle("Avengers");
            Assert.NotNull(results);
            Assert.Empty(results);
        }

        [Fact]
        public void LinearSearch_EmptyCollection_ReturnsEmptyList()
        {
            var results = new MovieService().LinearSearchByTitle("Inception");
            Assert.Empty(results);
        }

        [Fact]
        public void BinarySearch_ExistingID_ReturnsCorrectMovie()
        {
            var result = CreateServiceWithMovies().BinarySearchByID("M002");
            Assert.NotNull(result);
            Assert.Equal("The Matrix", result!.Title);
        }

        [Fact]
        public void BinarySearch_NonExistentID_ReturnsNull()
        {
            var result = CreateServiceWithMovies().BinarySearchByID("M999");
            Assert.Null(result);
        }

        [Fact]
        public void FindByID_ExistingID_ReturnsMovie()
        {
            var result = CreateServiceWithMovies().FindByID("M003");
            Assert.NotNull(result);
            Assert.Equal("Interstellar", result!.Title);
        }

        [Fact]
        public void FindByID_MissingID_ReturnsNull()
        {
            var result = CreateServiceWithMovies().FindByID("M999");
            Assert.Null(result);
        }
    }
}
