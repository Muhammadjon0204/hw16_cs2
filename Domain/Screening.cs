using System;

namespace Domain;

public class Screening
{

     public int Id { get; set; }
        public int MovieId { get; set; }
        public int TheaterId { get; set; }
        public DateTime ScreeningTime { get; set; }
        public decimal TicketPrice { get; set; }
        public string ScreeningRoom { get; set; } = string.Empty;
        public int AvailableSeats { get; set; }
        public string MovieTitle { get; set; } = string.Empty;
        public string TheaterName { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"ID: {Id}, Фильм: {MovieTitle}, Кинотеатр: {TheaterName}, " +
                   $"Время: {ScreeningTime:dd.MM.yyyy HH:mm}, Цена: {TicketPrice:C}, " +
                   $"Свободных мест: {AvailableSeats}";
        }

}
