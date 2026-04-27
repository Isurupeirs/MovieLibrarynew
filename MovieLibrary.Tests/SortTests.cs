using MovieLibrary.Models;
using MovieLibrary.Services;
using Xunit;

namespace MovieLibrary.Tests
{
    public class SortTests
    {
        private MovieService CreateUnsortedService()
        {
            var service = new MovieService();
            service.AddMovie(new Movie("M003", "The Matrix",   "Wachowski", "Action", 1999));
            service.AddMovie(new Movie("M001", "Interstellar", "Nolan",     "Sci-Fi", 2014));
            service.AddMovie(new Movie("M002", "Inception",    "Nolan",     "Sci-Fi", 2010));
            return service;
        }

        [Fact]
        public void BubbleSort_MultipleMovies_SortedAlphabeticallyByTitle()
        {
            var sorted = CreateUnsortedService().BubbleSortByTitle();
            Assert.Equal("Inception",    sorted[0].Title);
            Assert.Equal("Interstellar", sorted[1].Title);
            Assert.Equal("The Matrix",   sorted[2].Title);
        }

        [Fact]
        public void BubbleSort_SingleMovie_ReturnsSameMovie()
        {
            var service = new MovieService();
            service.AddMovie(new Movie("M001", "Inception", "Nolan", "Sci-Fi", 2010));
            var sorted = service.BubbleSortByTitle();
            Assert.Single(sorted);
            Assert.Equal("Inception", sorted[0].Title);
        }

        [Fact]
        public void BubbleSort_AlreadySorted_RemainsInOrder()
        {
            var service = new MovieService();
            service.AddMovie(new Movie("M001", "Alien",    "Scott",  "Sci-Fi", 1979));
            service.AddMovie(new Movie("M002", "Batman",   "Nolan",  "Action", 2005));
            service.AddMovie(new Movie("M003", "Casanova", "Hallam", "Drama",  2005));
            var sorted = service.BubbleSortByTitle();
            Assert.Equal("Alien",    sorted[0].Title);
            Assert.Equal("Batman",   sorted[1].Title);
            Assert.Equal("Casanova", sorted[2].Title);
        }

        [Fact]
        public void BubbleSort_ReverseSorted_CorrectlyReverses()
        {
            var service = new MovieService();
            service.AddMovie(new Movie("M001", "Zorro",    "Z", "Action", 2000));
            service.AddMovie(new Movie("M002", "Matrix",   "M", "Action", 2000));
            service.AddMovie(new Movie("M003", "Avengers", "A", "Action", 2000));
            var sorted = service.BubbleSortByTitle();
            Assert.Equal("Avengers", sorted[0].Title);
            Assert.Equal("Matrix",   sorted[1].Title);
            Assert.Equal("Zorro",    sorted[2].Title);
        }

        [Fact]
        public void MergeSort_MultipleMovies_SortedByYearAscending()
        {
            var sorted = CreateUnsortedService().MergeSortByYear();
            Assert.Equal(1999, sorted[0].ReleaseYear);
            Assert.Equal(2010, sorted[1].ReleaseYear);
            Assert.Equal(2014, sorted[2].ReleaseYear);
        }

        [Fact]
        public void MergeSort_SingleMovie_ReturnsSameMovie()
        {
            var service = new MovieService();
            service.AddMovie(new Movie("M001", "Inception", "Nolan", "Sci-Fi", 2010));
            var sorted = service.MergeSortByYear();
            Assert.Single(sorted);
            Assert.Equal(2010, sorted[0].ReleaseYear);
        }

        [Fact]
        public void MergeSort_DuplicateYears_StableAndComplete()
        {
            var service = new MovieService();
            service.AddMovie(new Movie("M001", "Inception",   "Nolan",   "Sci-Fi", 2010));
            service.AddMovie(new Movie("M002", "Toy Story 3", "Unkrich", "Family", 2010));
            service.AddMovie(new Movie("M003", "Black Swan",  "Aronof",  "Drama",  2010));
            var sorted = service.MergeSortByYear();
            Assert.Equal(3, sorted.Count);
            Assert.All(sorted, m => Assert.Equal(2010, m.ReleaseYear));
        }

        [Theory]
        [InlineData("Zorro",    "Avengers", "Avengers")]
        [InlineData("Batman",   "Alien",    "Alien")]
        [InlineData("Superman", "Spider",   "Spider")]
        public void BubbleSort_TwoMovies_SmallerTitleComesFirst(
            string titleA, string titleB, string expectedFirst)
        {
            var service = new MovieService();
            service.AddMovie(new Movie("M001", titleA, "Dir", "Genre", 2000));
            service.AddMovie(new Movie("M002", titleB, "Dir", "Genre", 2000));
            var sorted = service.BubbleSortByTitle();
            Assert.Equal(expectedFirst, sorted[0].Title);
        }
    }
}
