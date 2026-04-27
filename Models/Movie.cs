namespace MovieLibrary.Models
{
    public class Movie
    {
        public string MovieID { get; set; }
        public string Title { get; set; }
        public string Director { get; set; }
        public string Genre { get; set; }
        public int ReleaseYear { get; set; }
        public bool IsAvailable { get; set; } = true;
        public string AvailabilityStatus => IsAvailable ? "Available" : "Borrowed";

        public Movie(string movieID, string title, string director, string genre, int releaseYear)
        {
            MovieID = movieID;
            Title = title;
            Director = director;
            Genre = genre;
            ReleaseYear = releaseYear;
        }
    }
}
