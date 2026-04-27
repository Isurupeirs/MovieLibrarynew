using Microsoft.Win32;
using MovieLibrary.Models;
using MovieLibrary.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace MovieLibrary
{
    public partial class MainWindow : Window
    {
        private readonly MovieService _service = new MovieService();

        public MainWindow()
        {
            InitializeComponent();
            LoadSampleData();
            RefreshGrid(_service.GetAllMovies());
        }

        private void LoadSampleData()
        {
            try
            {
                _service.AddMovie(new Movie("M001", "Inception",       "Christopher Nolan", "Sci-Fi",   2010));
                _service.AddMovie(new Movie("M002", "The Matrix",      "Wachowski Sisters", "Action",   1999));
                _service.AddMovie(new Movie("M003", "Interstellar",    "Christopher Nolan", "Sci-Fi",   2014));
                _service.AddMovie(new Movie("M004", "Parasite",        "Bong Joon-ho",      "Thriller", 2019));
                _service.AddMovie(new Movie("M005", "The Dark Knight", "Christopher Nolan", "Action",   2008));
            }
            catch { }
        }

        private void RefreshGrid(List<Movie> movies)
        {
            MovieDataGrid.ItemsSource = null;
            MovieDataGrid.ItemsSource = movies;
            TxtMovieCount.Text = $"Movies: {movies.Count}";
        }

        private void SetStatus(string message) => TxtStatus.Text = message;

        private void BtnAddMovie_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtMovieID.Text) ||
                string.IsNullOrWhiteSpace(TxtTitle.Text)   ||
                string.IsNullOrWhiteSpace(TxtDirector.Text)||
                string.IsNullOrWhiteSpace(TxtGenre.Text)   ||
                string.IsNullOrWhiteSpace(TxtYear.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(TxtYear.Text, out int year) || year < 1888 || year > 2100)
            {
                MessageBox.Show("Please enter a valid release year (1888-2100).", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                var movie = new Movie(TxtMovieID.Text.Trim(), TxtTitle.Text.Trim(),
                    TxtDirector.Text.Trim(), TxtGenre.Text.Trim(), year);
                _service.AddMovie(movie);
                RefreshGrid(_service.GetAllMovies());
                SetStatus($"'{movie.Title}' added successfully.");
                TxtMovieID.Clear(); TxtTitle.Clear();
                TxtDirector.Clear(); TxtGenre.Clear(); TxtYear.Clear();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Duplicate ID", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnLinearSearch_Click(object sender, RoutedEventArgs e)
        {
            string query = TxtSearchTitle.Text.Trim();
            if (string.IsNullOrWhiteSpace(query)) { SetStatus("Enter a title to search."); return; }
            var results = _service.LinearSearchByTitle(query);
            RefreshGrid(results);
            SetStatus(results.Count > 0
                ? $"Linear search: {results.Count} result(s) for '{query}'."
                : $"Linear search: no results for '{query}'.");
        }

        private void BtnBinarySearch_Click(object sender, RoutedEventArgs e)
        {
            string query = TxtSearchID.Text.Trim();
            if (string.IsNullOrWhiteSpace(query)) { SetStatus("Enter a Movie ID to search."); return; }
            var result = _service.BinarySearchByID(query);
            if (result != null) { RefreshGrid(new List<Movie> { result }); SetStatus($"Found '{result.Title}'."); }
            else { RefreshGrid(new List<Movie>()); SetStatus($"No movie found with ID '{query}'."); }
        }

        private void BtnShowAll_Click(object sender, RoutedEventArgs e)
        {
            RefreshGrid(_service.GetAllMovies());
            SetStatus("Showing all movies.");
        }

        private void BtnBubbleSort_Click(object sender, RoutedEventArgs e)
        {
            RefreshGrid(_service.BubbleSortByTitle());
            SetStatus("Bubble Sort applied - sorted by Title A to Z.");
        }

        private void BtnMergeSort_Click(object sender, RoutedEventArgs e)
        {
            RefreshGrid(_service.MergeSortByYear());
            SetStatus("Merge Sort applied - sorted by Release Year.");
        }

        private void BtnBorrow_Click(object sender, RoutedEventArgs e)
        {
            string movieID  = TxtBorrowID.Text.Trim();
            string username = TxtBorrowerName.Text.Trim();
            if (string.IsNullOrWhiteSpace(movieID) || string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Please enter both a Movie ID and your name.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                string result = _service.BorrowMovie(movieID, username);
                MessageBox.Show(result, "Borrow Result", MessageBoxButton.OK, MessageBoxImage.Information);
                SetStatus(result);
                RefreshGrid(_service.GetAllMovies());
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnReturn_Click(object sender, RoutedEventArgs e)
        {
            string movieID = TxtReturnID.Text.Trim();
            if (string.IsNullOrWhiteSpace(movieID))
            {
                MessageBox.Show("Please enter a Movie ID to return.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            string result = _service.ReturnMovie(movieID);
            MessageBox.Show(result, "Return Result", MessageBoxButton.OK, MessageBoxImage.Information);
            SetStatus(result);
            RefreshGrid(_service.GetAllMovies());
        }

        private void BtnCheckQueue_Click(object sender, RoutedEventArgs e)
        {
            string movieID = TxtQueueID.Text.Trim();
            if (string.IsNullOrWhiteSpace(movieID)) { TxtQueueResult.Text = "Enter a Movie ID."; return; }
            var queue = _service.GetWaitingList(movieID);
            TxtQueueResult.Text = queue.Count == 0
                ? "No one waiting."
                : $"{queue.Count} waiting:\n" + string.Join("\n", queue.Select((u, i) => $"  {i + 1}. {u}"));
        }

        private void MovieDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MovieDataGrid.SelectedItem is Movie selected)
            {
                TxtBorrowID.Text = selected.MovieID;
                TxtReturnID.Text = selected.MovieID;
                TxtQueueID.Text  = selected.MovieID;
            }
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog { Filter = "JSON files (*.json)|*.json", FileName = "movies.json" };
            if (dialog.ShowDialog() == true)
            {
                try { _service.ExportToJson(dialog.FileName); SetStatus($"Exported to {dialog.FileName}"); MessageBox.Show("Exported successfully!", "Export", MessageBoxButton.OK, MessageBoxImage.Information); }
                catch (Exception ex) { MessageBox.Show($"Export failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
            }
        }

        private void BtnImport_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog { Filter = "JSON files (*.json)|*.json" };
            if (dialog.ShowDialog() == true)
            {
                try { _service.ImportFromJson(dialog.FileName); RefreshGrid(_service.GetAllMovies()); SetStatus($"Imported from {dialog.FileName}"); MessageBox.Show("Imported successfully!", "Import", MessageBoxButton.OK, MessageBoxImage.Information); }
                catch (Exception ex) { MessageBox.Show($"Import failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
            }
        }
    }
}
