using System;
using Domain;
namespace Infrastructure.Interface;

public interface IScreeningService
{
        List<Screening> GetAllScreenings();
        Screening GetScreeningById(int id);
        void AddScreening(Screening screening);
        void UpdateScreening(Screening screening);
        void DeleteScreening(int id);
        List<Screening> GetScreeningsSortedByTime();
        List<Screening> GetFirstFiveScreenings();
        Dictionary<string, int> GetScreeningCountPerMovie();
        List<Screening> GetScreeningsWithMovieAndTheater();
        List<Screening> GetScreeningsAboveAveragePrice();
        List<(string TheaterName, decimal AvgPrice)> GetAveragePriceByTheater();
        List<(string TheaterName, int SessionsCount)> GetSessionsCountByTheater();
        List<string> GetTheatersWithoutSessionsNext7Days();
        List<Screening> GetScreeningsWithFreeSeatsMoreThan(int minFreeSeats);
}
