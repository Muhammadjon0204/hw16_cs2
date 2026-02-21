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
}
