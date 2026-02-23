using System;

namespace Domain;

public class Movie
{
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Director { get; set; } =string.Empty;
        public int Year { get; set; }
        public int Duration { get; set; }
        public string Genre { get; set; }=string.Empty;
        public string Description { get; set; }=string.Empty;
    public int CountOfScreens { get; set; }

    public override string ToString()
    {
        return $"Movie: {Title}, Director: {Director}, Year: {Year}, Duration: {Duration} min, Genre: {Genre}, Description: {Description}";
    }

}
