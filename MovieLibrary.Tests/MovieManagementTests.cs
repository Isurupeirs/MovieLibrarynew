using MovieLibrary.Models;
using MovieLibrary.Services;
using Xunit;

namespace MovieLibrary.Tests
{
    public class MovieManagementTests
    {
        private MovieService CreateService() => new MovieService();
        private Movie SampleMovie(string id = "M001", string title = "Inception") =>
            new Movie(id, title, "Nolan", "Sci-Fi", 2010);

        [Fact]
        public void AddMovie_ValidMovie_IsStoredAndRetrievable()
        {
            var service = CreateService();
            service.AddMovie(SampleMovie());
            var all = service.GetAllMovies();
            Assert.Single(all);
            Assert.Equal("M001", all[0].MovieID);
        }

        [Fact]
        public void AddMovie_DuplicateID_ThrowsInvalidOperationException()
        {
            var service = CreateService();
            service.AddMovie(SampleMovie("M001", "Inception"));
            Assert.Throws<InvalidOperationException>(() =>
                service.AddMovie(SampleMovie("M001", "Interstellar")));
        }

        [Fact]
        public void AddMovie_MultipleMovies_AllStored()
        {
            var service = CreateService();
            service.AddMovie(SampleMovie("M001", "Inception"));
            service.AddMovie(SampleMovie("M002", "The Matrix"));
            service.AddMovie(SampleMovie("M003", "Interstellar"));
            Assert.Equal(3, service.GetAllMovies().Count);
        }

        [Fact]
        public void AddMovie_NewMovie_DefaultsToAvailable()
        {
            var service = CreateService();
            service.AddMovie(SampleMovie());
            var movie = service.FindByID("M001");
            Assert.NotNull(movie);
            Assert.True(movie!.IsAvailable);
            Assert.Equal("Available", movie.AvailabilityStatus);
        }

        [Fact]
        public void RemoveMovie_ExistingID_RemovesSuccessfully()
        {
            var service = CreateService();
            service.AddMovie(SampleMovie("M001"));
            bool result = service.RemoveMovie("M001");
            Assert.True(result);
            Assert.Empty(service.GetAllMovies());
        }

        [Fact]
        public void RemoveMovie_NonExistentID_ReturnsFalse()
        {
            var service = CreateService();
            service.AddMovie(SampleMovie("M001"));
            bool result = service.RemoveMovie("M999");
            Assert.False(result);
            Assert.Single(service.GetAllMovies());
        }

        [Fact]
        public void GetAllMovies_EmptyCollection_ReturnsEmptyList()
        {
            var service = CreateService();
            var result = service.GetAllMovies();
            Assert.NotNull(result);
            Assert.Empty(result);
        }
    }
}
