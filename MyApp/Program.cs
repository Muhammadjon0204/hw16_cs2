using Domain;
using Infrastructure.Interface;
using Infrastructure.Service;


IMovie movieService = new MovieService();
ITheater theaterService = new TheaterService();
IScreeningService screeningService = new ScreeningService();
ITicketService ticketService = new TicketService();


Console.WriteLine("=== ДОБАВЛЕНИЕ ФИЛЬМОВ ===\n");

Movie movie1 = new Movie 
{ 
    Title = "Inception", 
    Genre = "Sci-Fi", 
    Duration = 148, 
    Year = 2010, 
    Director = "Christopher Nolan", 
    Description = "A thief who steals corporate secrets through the use of dream-sharing technology." 
};

Movie movie2 = new Movie 
{ 
    Title = "The Matrix", 
    Genre = "Action", 
    Duration = 136, 
    Year = 1999, 
    Director = "The Wachowskis", 
    Description = "A computer hacker learns about the true nature of his reality." 
};

movieService.AddMovie(movie1);
movieService.AddMovie(movie2);
Console.WriteLine("Фильмы успешно добавлены!\n");


Console.WriteLine("=== ВСЕ ФИЛЬМЫ ===\n");
var allMovies = movieService.GetAllMovies();
foreach (var movie in allMovies)
{
    Console.WriteLine($"ID: {movie.Id}, Название: {movie.Title}, Жанр: {movie.Genre}, Год: {movie.Year}");
}
Console.WriteLine();


Console.WriteLine("=== ФИЛЬМЫ ЖАНРА 'Sci-Fi' ===\n");
var sciFiMovies = movieService.GetMoviesByGenre("Sci-Fi");
foreach (var movie in sciFiMovies)
{
    Console.WriteLine($"Название: {movie.Title}, Режиссер: {movie.Director}, Год: {movie.Year}");
}
Console.WriteLine();


Console.WriteLine("=== УНИКАЛЬНЫЕ РЕЖИССЕРЫ ===\n");
var directors = movieService.GetUniqueDirectors();
foreach (var director in directors)
{
    Console.WriteLine($"- {director}");
}
Console.WriteLine();


Console.WriteLine("=== ДОБАВЛЕНИЕ КИНОТЕАТРОВ ===\n");

Theater theater1 = new Theater 
{ 
    Name = "Cinema City", 
    Location = "Downtown", 
    Capacity = 100, 
    Manager = "John Doe", 
    Phone = "123-456-7890" 
};

Theater theater2 = new Theater 
{ 
    Name = "Grand Theater", 
    Location = "Uptown", 
    Capacity = 150, 
    Manager = "Jane Smith", 
    Phone = "987-654-3210" 
};

theaterService.AddTheater(theater1);
theaterService.AddTheater(theater2);
Console.WriteLine("Кинотеатры успешно добавлены!\n");


Console.WriteLine("=== ВСЕ КИНОТЕАТРЫ ===\n");
var allTheaters = theaterService.GetAllTheaters();
foreach (var theater in allTheaters)
{
    Console.WriteLine($"ID: {theater.Id}, Название: {theater.Name}, Локация: {theater.Location}, Вместимость: {theater.Capacity}");
}
Console.WriteLine();


Console.WriteLine("=== ДОБАВЛЕНИЕ СЕАНСОВ ===\n");


var movies = movieService.GetAllMovies();
var theaters = theaterService.GetAllTheaters();

if (movies.Count >= 2 && theaters.Count >= 2)
{
    Screening screening1 = new Screening 
    { 
        MovieId = movies[0].Id, 
        TheaterId = theaters[0].Id, 
        ScreeningTime = DateTime.Now.AddDays(1).AddHours(18), // Завтра в 18:00
        TicketPrice = 10.00m, 
        ScreeningRoom = "Room 1", 
        AvailableSeats = 100,
        MovieTitle = movies[0].Title, 
        TheaterName = theaters[0].Name 
    };
    
    Screening screening2 = new Screening 
    { 
        MovieId = movies[1].Id, 
        TheaterId = theaters[1].Id, 
        ScreeningTime = DateTime.Now.AddDays(1).AddHours(20), // Завтра в 20:00
        TicketPrice = 12.00m, 
        ScreeningRoom = "Room 2", 
        AvailableSeats = 150,
        MovieTitle = movies[1].Title, 
        TheaterName = theaters[1].Name 
    };
    
    screeningService.AddScreening(screening1);
    screeningService.AddScreening(screening2);
    Console.WriteLine("Сеансы успешно добавлены!\n");


    Console.WriteLine("=== ВСЕ СЕАНСЫ (СОРТИРОВКА ПО ВРЕМЕНИ) ===\n");
    var screenings = screeningService.GetScreeningsSortedByTime();
    foreach (var screening in screenings)
    {
        Console.WriteLine($"Фильм: {screening.MovieTitle}, Кинотеатр: {screening.TheaterName}, Время: {screening.ScreeningTime:dd.MM.yyyy HH:mm}, Цена: {screening.TicketPrice:C}, Свободных мест: {screening.AvailableSeats}");
    }
    Console.WriteLine();


    Console.WriteLine("=== ПЕРВЫЕ 5 СЕАНСОВ ===\n");
    var firstFiveScreenings = screeningService.GetFirstFiveScreenings();
    foreach (var screening in firstFiveScreenings)
    {
        Console.WriteLine($"ID: {screening.Id}, Фильм: {screening.MovieTitle}, Время: {screening.ScreeningTime:dd.MM.yyyy HH:mm}");
    }
    Console.WriteLine();


    Console.WriteLine("=== КОЛИЧЕСТВО СЕАНСОВ ПО ФИЛЬМАМ ===\n");
    var screeningCountPerMovie = screeningService.GetScreeningCountPerMovie();
    foreach (var item in screeningCountPerMovie)
    {
        Console.WriteLine($"Фильм: {item.Key}, Количество сеансов: {item.Value}");
    }
    Console.WriteLine();

    Console.WriteLine("=== ПОКУПКА БИЛЕТОВ ===\n");
    
    var availableScreenings = screeningService.GetAllScreenings();
    if (availableScreenings.Count > 0)
    {
        bool result1 = ticketService.BuyTicket(availableScreenings[0].Id, "Alice", "A1");
        Console.WriteLine(result1 ? "Билет для Alice успешно куплен!" : "Не удалось купить билет (нет свободных мест)");
        

        bool result2 = ticketService.BuyTicket(availableScreenings[0].Id, "Bob", "A2");
        Console.WriteLine(result2 ? "Билет для Bob успешно куплен!" : "Не удалось купить билет (нет свободных мест)");
    }
    Console.WriteLine();


    Console.WriteLine("=== ВСЕ БИЛЕТЫ ===\n");
    var allTickets = ticketService.GetAllTickets();
    foreach (var ticket in allTickets)
    {
        Console.WriteLine($"Покупатель: {ticket.CustomerName}, Фильм: {ticket.MovieTitle}, Место: {ticket.SeatNumber}, Цена: {ticket.Price:C}");
    }
    Console.WriteLine();


    Console.WriteLine("=== ПРОДАННЫЕ БИЛЕТЫ ПО ФИЛЬМАМ ===\n");
    var soldTicketsPerMovie = ticketService.GetSoldTicketsCountPerMovie();
    foreach (var item in soldTicketsPerMovie)
    {
        Console.WriteLine($"Фильм: {item.Key}, Продано билетов: {item.Value}");
    }
    Console.WriteLine();


    if (theaters.Count > 0)
    {
        Console.WriteLine($"=== БИЛЕТЫ В КИНОТЕАТРЕ '{theaters[0].Name}' ===\n");
        var ticketsByTheater = ticketService.GetTicketsByTheater(theaters[0].Id);
        foreach (var ticket in ticketsByTheater)
        {
            Console.WriteLine($"Покупатель: {ticket.CustomerName}, Фильм: {ticket.MovieTitle}, Место: {ticket.SeatNumber}");
        }
        Console.WriteLine();
    }

    Console.WriteLine("=== ИНФОРМАЦИЯ О СЕАНСАХ (ОБЪЕДИНЕНИЕ ТАБЛИЦ) ===\n");
    var screeningsWithDetails = screeningService.GetScreeningsWithMovieAndTheater();
    foreach (var screening in screeningsWithDetails)
    {
        Console.WriteLine($"Фильм: {screening.MovieTitle}, Время: {screening.ScreeningTime:dd.MM.yyyy HH:mm}, Кинотеатр: {screening.TheaterName}");
    }
}

Console.WriteLine("\nНажмите любую клавишу для выхода...");
Console.ReadKey();