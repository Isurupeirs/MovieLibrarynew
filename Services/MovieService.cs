using MovieLibrary.DataStructures;
using MovieLibrary.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace MovieLibrary.Services
{
    public class MovieService
    {
        private MovieLinkedList movieList = new();
        private MovieHashtable movieTable = new();
        private BorrowQueue borrowQueue = new();

        public void AddMovie(Movie movie)
        {
            movieTable.Insert(movie);
            movieList.Add(movie);
        }

        public bool RemoveMovie(string movieID)
        {
            movieTable.Remove(movieID);
            borrowQueue.ClearQueue(movieID);
            return movieList.Remove(movieID);
        }

        public List<Movie> GetAllMovies() => movieList.ToList();

        public Movie? FindByID(string movieID) => movieTable.GetByID(movieID);

        public List<Movie> LinearSearchByTitle(string title)
        {
            List<Movie> results = new();
            foreach (var m in movieList.ToList())
                if (m.Title.Contains(title, StringComparison.OrdinalIgnoreCase))
                    results.Add(m);
            return results;
        }

        public Movie? BinarySearchByID(string movieID)
        {
            List<Movie> sorted = movieList.ToList().OrderBy(m => m.MovieID).ToList();
            int left = 0, right = sorted.Count - 1;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                int cmp = string.Compare(sorted[mid].MovieID, movieID, StringComparison.OrdinalIgnoreCase);
                if (cmp == 0) return sorted[mid];
                if (cmp < 0) left = mid + 1;
                else right = mid - 1;
            }
            return null;
        }

        public List<Movie> BubbleSortByTitle()
        {
            Movie[] arr = movieList.ToList().ToArray();
            for (int i = 0; i < arr.Length - 1; i++)
                for (int j = 0; j < arr.Length - i - 1; j++)
                    if (string.Compare(arr[j].Title, arr[j + 1].Title, StringComparison.OrdinalIgnoreCase) > 0)
                        (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
            List<Movie> sorted = arr.ToList();
            movieList.RebuildFrom(sorted);
            return sorted;
        }

        public List<Movie> MergeSortByYear()
        {
            List<Movie> sorted = MergeSort(movieList.ToList());
            movieList.RebuildFrom(sorted);
            return sorted;
        }

        private List<Movie> MergeSort(List<Movie> list)
        {
            if (list.Count <= 1) return list;
            int mid = list.Count / 2;
            var left  = MergeSort(list.GetRange(0, mid));
            var right = MergeSort(list.GetRange(mid, list.Count - mid));
            return Merge(left, right);
        }

        private List<Movie> Merge(List<Movie> left, List<Movie> right)
        {
            List<Movie> result = new();
            int i = 0, j = 0;
            while (i < left.Count && j < right.Count)
            {
                if (left[i].ReleaseYear <= right[j].ReleaseYear) result.Add(left[i++]);
                else result.Add(right[j++]);
            }
            while (i < left.Count)  result.Add(left[i++]);
            while (j < right.Count) result.Add(right[j++]);
            return result;
        }

        public string BorrowMovie(string movieID, string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty.");
            Movie? movie = movieTable.GetByID(movieID);
            if (movie == null) return "Movie not found.";
            if (movie.IsAvailable)
            {
                movie.IsAvailable = false;
                return $"'{movie.Title}' borrowed by {username}.";
            }
            borrowQueue.Enqueue(movieID, username);
            return $"'{movie.Title}' unavailable. {username} added to waiting list (position {borrowQueue.GetQueueCount(movieID)}).";
        }

        public string ReturnMovie(string movieID)
        {
            Movie? movie = movieTable.GetByID(movieID);
            if (movie == null) return "Movie not found.";
            if (movie.IsAvailable) return $"'{movie.Title}' was not borrowed.";
            movie.IsAvailable = true;
            if (borrowQueue.HasWaiting(movieID))
            {
                string? next = borrowQueue.Dequeue(movieID);
                movie.IsAvailable = false;
                return $"'{movie.Title}' returned and assigned to {next}.";
            }
            return $"'{movie.Title}' returned and is now available.";
        }

        public int GetQueueCount(string movieID) => borrowQueue.GetQueueCount(movieID);
        public List<string> GetWaitingList(string movieID) => borrowQueue.GetWaitingList(movieID);

        public void ExportToJson(string filePath)
        {
            string json = JsonSerializer.Serialize(
                movieList.ToList(),
                new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        public void ImportFromJson(string filePath)
        {
            string json = File.ReadAllText(filePath);
            List<Movie>? movies = JsonSerializer.Deserialize<List<Movie>>(json);
            if (movies == null) throw new InvalidDataException("Invalid JSON file.");
            movieList = new MovieLinkedList();
            movieTable = new MovieHashtable();
            foreach (var movie in movies) AddMovie(movie);
        }
    }
}
