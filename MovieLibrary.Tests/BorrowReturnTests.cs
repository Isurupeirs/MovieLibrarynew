using MovieLibrary.Models;
using MovieLibrary.Services;
using Xunit;

namespace MovieLibrary.Tests
{
    public class BorrowReturnTests
    {
        private MovieService CreateServiceWithOneMovie()
        {
            var service = new MovieService();
            service.AddMovie(new Movie("M001", "Inception", "Nolan", "Sci-Fi", 2010));
            return service;
        }

        [Fact]
        public void BorrowMovie_AvailableMovie_ReturnsSuccessMessage()
        {
            var result = CreateServiceWithOneMovie().BorrowMovie("M001", "Alice");
            Assert.Contains("borrowed", result, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void BorrowMovie_AvailableMovie_MarksMovieAsBorrowed()
        {
            var service = CreateServiceWithOneMovie();
            service.BorrowMovie("M001", "Alice");
            var movie = service.FindByID("M001");
            Assert.NotNull(movie);
            Assert.False(movie!.IsAvailable);
            Assert.Equal("Borrowed", movie.AvailabilityStatus);
        }

        [Fact]
        public void BorrowMovie_UnavailableMovie_AddsUserToWaitingQueue()
        {
            var service = CreateServiceWithOneMovie();
            service.BorrowMovie("M001", "Alice");
            var result = service.BorrowMovie("M001", "Bob");
            Assert.Contains("waiting", result, StringComparison.OrdinalIgnoreCase);
            Assert.Equal(1, service.GetQueueCount("M001"));
        }

        [Fact]
        public void BorrowMovie_MultipleUsersWaiting_QueueOrderIsCorrect()
        {
            var service = CreateServiceWithOneMovie();
            service.BorrowMovie("M001", "Alice");
            service.BorrowMovie("M001", "Bob");
            service.BorrowMovie("M001", "Carol");
            var queue = service.GetWaitingList("M001");
            Assert.Equal(2, queue.Count);
            Assert.Equal("Bob",   queue[0]);
            Assert.Equal("Carol", queue[1]);
        }

        [Fact]
        public void BorrowMovie_EmptyUsername_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                CreateServiceWithOneMovie().BorrowMovie("M001", ""));
        }

        [Fact]
        public void BorrowMovie_WhitespaceUsername_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                CreateServiceWithOneMovie().BorrowMovie("M001", "   "));
        }

        [Fact]
        public void BorrowMovie_NonExistentMovieID_ReturnsNotFoundMessage()
        {
            var result = CreateServiceWithOneMovie().BorrowMovie("M999", "Alice");
            Assert.Contains("not found", result, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void ReturnMovie_BorrowedMovie_MarksAsAvailable()
        {
            var service = CreateServiceWithOneMovie();
            service.BorrowMovie("M001", "Alice");
            service.ReturnMovie("M001");
            Assert.True(service.FindByID("M001")!.IsAvailable);
        }

        [Fact]
        public void ReturnMovie_WithQueueWaiting_AutoAssignsToNextUser()
        {
            var service = CreateServiceWithOneMovie();
            service.BorrowMovie("M001", "Alice");
            service.BorrowMovie("M001", "Bob");
            var result = service.ReturnMovie("M001");
            Assert.Contains("Bob", result);
            Assert.False(service.FindByID("M001")!.IsAvailable);
            Assert.Equal(0, service.GetQueueCount("M001"));
        }

        [Fact]
        public void ReturnMovie_NoQueueWaiting_MovieBecomesAvailable()
        {
            var service = CreateServiceWithOneMovie();
            service.BorrowMovie("M001", "Alice");
            var result = service.ReturnMovie("M001");
            Assert.Contains("available", result, StringComparison.OrdinalIgnoreCase);
            Assert.True(service.FindByID("M001")!.IsAvailable);
        }

        [Fact]
        public void ReturnMovie_NotCurrentlyBorrowed_ReturnsWarningMessage()
        {
            var result = CreateServiceWithOneMovie().ReturnMovie("M001");
            Assert.Contains("not borrowed", result, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void ReturnMovie_NonExistentID_ReturnsNotFoundMessage()
        {
            var result = CreateServiceWithOneMovie().ReturnMovie("M999");
            Assert.Contains("not found", result, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void GetQueueCount_NoWaiting_ReturnsZero()
        {
            Assert.Equal(0, CreateServiceWithOneMovie().GetQueueCount("M001"));
        }

        [Fact]
        public void GetWaitingList_EmptyQueue_ReturnsEmptyList()
        {
            var list = CreateServiceWithOneMovie().GetWaitingList("M001");
            Assert.NotNull(list);
            Assert.Empty(list);
        }
    }
}
