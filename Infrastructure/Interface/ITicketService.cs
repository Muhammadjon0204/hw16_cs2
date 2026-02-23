using System;
using Domain;
namespace Infrastructure.Interface;

public interface ITicketService
{
        List<Ticket> GetAllTickets();
        Ticket GetTicketById(int id);
        void AddTicket(Ticket ticket);
        void UpdateTicket(Ticket ticket);
        void DeleteTicket(int id);
        bool BuyTicket(int screeningId, string customerName, string seatNumber);
        List<Ticket> GetTicketsByTheater(int theaterId);
        Dictionary<string, int> GetSoldTicketsCountPerMovie();
        List<Ticket> GetTicketsByMovie(int movieId);
        List<(int ScreeningId, string MovieTitle, int TicketsSold)> GetTicketsCountByScreening();
        List<(string MovieTitle, decimal AvgPrice)> GetAverageTicketPriceByMovie();
        List<(int TicketId, string MovieTitle, string TheaterName, string SeatNumber, string CustomerName, decimal Price)> GetAllTicketsWithDetails();
}
