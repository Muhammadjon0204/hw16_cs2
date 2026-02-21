using System;

namespace Domain;

public class Ticket
{

     public int Id { get; set; }
        public int ScreeningId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string SeatNumber { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string MovieTitle { get; set; } = string.Empty;
        public string TheaterName { get; set; } = string.Empty;
        public DateTime ScreeningTime { get; set; }
        public override string ToString()
        {
            return $"ID: {Id}, Покупатель: {CustomerName}, Фильм: {MovieTitle}, " +
                   $"Кинотеатр: {TheaterName}, Время: {ScreeningTime:dd.MM.yyyy HH:mm}, " +
                   $"Место: {SeatNumber}, Цена: {Price:C}";
        }

}
