using System;
using Domain;

namespace Infrastructure.Interface;

public interface IMovie
{
        List<Movie> GetAllMovies();
        Movie GetMovieById(int id);
        void AddMovie(Movie movie);
        void UpdateMovie(Movie movie);
        void DeleteMovie(int id);
        List<Movie> GetMoviesByGenre(string genre);
        List<string> GetUniqueDirectors();
        List<Movie> GetMoviesSortedByYearDescending();
        void GetMovieWithMaxDuration();
        List<Movie> GetMoviesLongerThanAverage();
        List<Movie> GetMoviesByYears(List<int> years);
}
