using Microsoft.Win32;
using MovieLibrary.Models;
using MovieLibrary.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace new_test_1
{
    public partial class MainWindow : Window
    {
        private readonly MovieService _service = new MovieService();
        private ObservableCollection<Movie> Movies = new ObservableCollection<Movie>();

        public MainWindow()
        {
            InitializeComponent();
            MovieListBox.ItemsSource = Movies;
            LoadSampleData();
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
                RefreshList(_service.GetAllMovies());
            }
            catch { }
        }

        private void RefreshList(List<Movie> movies)
        {
            Movies.Clear();
            foreach (var m in movies)
                Movies.Add(m);
        }

        private void SetStatus(string msg) => LblStatus.Content = msg;

        // ADD MOVIE
        private void BtnAddMovie_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtMovieID.Text)  ||
                string.IsNullOrWhiteSpace(TxtTitle.Text)    ||
                string.IsNullOrWhiteSpace(TxtDirector.Text) ||
                string.IsNullOrWhiteSpace(TxtGenre.Text)    ||
                string.IsNullOrWhiteSpace(TxtYear.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Missing Info",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TxtYear.Text, out int year) || year < 1888 || year > 2100)
            {
                MessageBox.Show("Please enter a valid year (1888-2100).", "Invalid Year",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var movie = new Movie(
                    TxtMovieID.Text.Trim(), TxtTitle.Text.Trim(),
                    TxtDirector.Text.Trim(), TxtGenre.Text.Trim(), year);

                _service.AddMovie(movie);
                RefreshList(_service.GetAllMovies());
                SetStatus($"Movie '{movie.Title}' added successfully.");
                TxtMovieID.Clear(); TxtTitle.Clear();
                TxtDirector.Clear(); TxtGenre.Clear(); TxtYear.Clear();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Duplicate ID",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // LINEAR SEARCH - Week 4: loops through every item one by one
        private void BtnLinearSearch_Click(object sender, RoutedEventArgs e)
        {
            string query = TxtSearchTitle.Text.Trim();
            if (string.IsNullOrWhiteSpace(query)) { SetStatus("Type a title to search."); return; }
            var results = _service.LinearSearchByTitle(query);
            RefreshList(results);
            SetStatus(results.Count > 0
                ? $"Linear Search: {results.Count} result(s) for '{query}'."
                : $"Linear Search: nothing found for '{query}'.");
        }

        // BINARY SEARCH - Week 4: sorts first then splits in half each time
        private void BtnBinarySearch_Click(object sender, RoutedEventArgs e)
        {
            string query = TxtSearchID.Text.Trim();
            if (string.IsNullOrWhiteSpace(query)) { SetStatus("Type a Movie ID to search."); return; }
            var result = _service.BinarySearchByID(query);
            if (result != null)
            {
                RefreshList(new List<Movie> { result });
                SetStatus($"Binary Search: found '{result.Title}'.");
            }
            else
            {
                RefreshList(new List<Movie>());
                SetStatus($"Binary Search: no movie found with ID '{query}'.");
            }
        }

        // SHOW ALL
        private void BtnShowAll_Click(object sender, RoutedEventArgs e)
        {
            RefreshList(_service.GetAllMovies());
            SetStatus("Showing all movies.");
        }

        // BUBBLE SORT - Week 2: compare and swap adjacent elements
        private void BtnBubbleSort_Click(object sender, RoutedEventArgs e)
        {
            RefreshList(_service.BubbleSortByTitle());
            SetStatus("Bubble Sort: sorted by Title A to Z.");
        }

        // MERGE SORT - Week 2: divide and conquer by year
        private void BtnMergeSort_Click(object sender, RoutedEventArgs e)
        {
            RefreshList(_service.MergeSortByYear());
            SetStatus("Merge Sort: sorted by Release Year oldest to newest.");
        }

        // BORROW - Week 3: Queue FIFO, if unavailable user joins waiting queue
        private void BtnBorrow_Click(object sender, RoutedEventArgs e)
        {
            string movieID  = TxtBorrowID.Text.Trim();
            string username = TxtBorrowerName.Text.Trim();

            if (string.IsNullOrWhiteSpace(movieID) || string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Please enter both a Movie ID and your name.", "Missing Info",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                string result = _service.BorrowMovie(movieID, username);
                MessageBox.Show(result, "Borrow Result",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                RefreshList(_service.GetAllMovies());
                SetStatus(result);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // RETURN - Week 3: on return, next person in queue gets the movie
        private void BtnReturn_Click(object sender, RoutedEventArgs e)
        {
            string movieID = TxtReturnID.Text.Trim();
            if (string.IsNullOrWhiteSpace(movieID))
            {
                MessageBox.Show("Please enter a Movie ID to return.", "Missing Info",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            string result = _service.ReturnMovie(movieID);
            MessageBox.Show(result, "Return Result",
                MessageBoxButton.OK, MessageBoxImage.Information);
            RefreshList(_service.GetAllMovies());
            SetStatus(result);
        }

        // CHECK QUEUE - Week 3: shows FIFO waiting list for a movie
        private void BtnCheckQueue_Click(object sender, RoutedEventArgs e)
        {
            string movieID = TxtQueueID.Text.Trim();
            if (string.IsNullOrWhiteSpace(movieID))
            {
                MessageBox.Show("Please enter a Movie ID.", "Missing Info",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var queue = _service.GetWaitingList(movieID);
            if (queue.Count == 0)
                MessageBox.Show($"No one is waiting for '{movieID}'.", "Waiting Queue",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            else
            {
                string list = string.Join("\n", queue.Select((u, i) => $"  {i + 1}. {u}"));
                MessageBox.Show($"{queue.Count} person(s) waiting:\n{list}", "Waiting Queue",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            SetStatus($"Queue checked for '{movieID}'.");
        }

        // ROW CLICK - auto fills Movie ID into all three boxes
        private void MovieListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MovieListBox.SelectedItem is Movie selected)
            {
                TxtBorrowID.Text = selected.MovieID;
                TxtReturnID.Text = selected.MovieID;
                TxtQueueID.Text  = selected.MovieID;
                SetStatus($"Selected: {selected.Title} ({selected.MovieID})");
            }
        }

        // EXPORT JSON
        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog { Filter = "JSON files (*.json)|*.json", FileName = "movies.json" };
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _service.ExportToJson(dialog.FileName);
                    SetStatus($"Exported to {dialog.FileName}");
                    MessageBox.Show("Exported successfully!", "Done", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Export failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // IMPORT JSON
        private void BtnImport_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog { Filter = "JSON files (*.json)|*.json" };
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _service.ImportFromJson(dialog.FileName);
                    RefreshList(_service.GetAllMovies());
                    SetStatus($"Imported from {dialog.FileName}");
                    MessageBox.Show("Imported successfully!", "Done", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Import failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
