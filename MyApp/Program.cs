using Domain;
using Infrastructure.Interface;
using Infrastructure.Service;

MovieService movieService = new MovieService();
TheaterService theaterService = new TheaterService();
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

Console.WriteLine("=== ФИЛЬМЫ ЖАНРА Sci-Fi ===\n");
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
        ScreeningTime = DateTime.Now.AddDays(1).AddHours(18),
        TicketPrice = 10.00m, 
        AvailableSeats = 100,
        MovieTitle = movies[0].Title, 
        TheaterName = theaters[0].Name 
    };
    
    Screening screening2 = new Screening 
    { 
        MovieId = movies[1].Id, 
        TheaterId = theaters[1].Id, 
        ScreeningTime = DateTime.Now.AddDays(1).AddHours(20), 
        TicketPrice = 12.00m, 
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
        
        if (availableScreenings.Count > 1)
        {
            bool result3 = ticketService.BuyTicket(availableScreenings[1].Id, "Charlie", "B1");
            Console.WriteLine(result3 ? "Билет для Charlie успешно куплен!" : "Не удалось купить билет (нет свободных мест)");
            
            bool result4 = ticketService.BuyTicket(availableScreenings[1].Id, "Diana", "B2");
            Console.WriteLine(result4 ? "Билет для Diana успешно куплен!" : "Не удалось купить билет (нет свободных мест)");
        }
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

    Console.WriteLine("\n============ НОВЫЕ ЗАДАЧИ ============\n");

    Console.WriteLine("📌 Сеансы с ценой выше средней");
    Console.WriteLine("------------------------------------------------------------");
    Console.WriteLine("ID | Movie        | Price | Screening Time");
    Console.WriteLine("------------------------------------------------------------");
    
    var highPriceScreenings = screeningService.GetScreeningsAboveAveragePrice();
    foreach (var s in highPriceScreenings)
    {
        Console.WriteLine($"{s.Id,-3} | {s.MovieTitle,-12} | {s.TicketPrice,5:F2} | {s.ScreeningTime:dd.MM.yyyy HH:mm}");
    }
    Console.WriteLine();

    Console.WriteLine("📌 Проданные билеты по сеансам");
    Console.WriteLine("------------------------------------------------------------");
    Console.WriteLine("Screening ID | Movie        | Tickets Sold");
    Console.WriteLine("------------------------------------------------------------");
    
    var ticketsByScreening = ticketService.GetTicketsCountByScreening();
    foreach (var t in ticketsByScreening)
    {
        Console.WriteLine($"{t.ScreeningId,-12} | {t.MovieTitle,-12} | {t.TicketsSold}");
    }
    Console.WriteLine();

    Console.WriteLine("📌 Средняя цена билета по кинотеатрам");
    Console.WriteLine("------------------------------------------------------------");
    Console.WriteLine("Theater Name      | Avg Price");
    Console.WriteLine("------------------------------------------------------------");
    
    var avgPriceByTheater = screeningService.GetAveragePriceByTheater();
    foreach (var t in avgPriceByTheater)
    {
        Console.WriteLine($"{t.TheaterName,-17} | {t.AvgPrice,8:F2}");
    }
    Console.WriteLine();

    Console.WriteLine("📌 Фильмы с длительностью выше средней");
    Console.WriteLine("------------------------------------------------------------");
    Console.WriteLine("Title           | Duration");
    Console.WriteLine("------------------------------------------------------------");
    
    var longMovies = movieService.GetMoviesLongerThanAverage();
    foreach (var m in longMovies)
    {
        Console.WriteLine($"{m.Title,-15} | {m.Duration}");
    }
    Console.WriteLine();

    string movieName = "Inception";
    Console.WriteLine($"📌 Кинотеатры с фильмом \"{movieName}\"");
    Console.WriteLine("------------------------------------------------------------");
    Console.WriteLine("Theater Name");
    Console.WriteLine("------------------------------------------------------------");
    
    var theatersWithMovie = theaterService.GetTheatersByMovieTitle(movieName);
    foreach (var t in theatersWithMovie)
    {
        Console.WriteLine(t);
    }
    Console.WriteLine();

    Console.WriteLine("📌 Количество сеансов по кинотеатрам");
    
    var sessionsCount = screeningService.GetSessionsCountByTheater();
    foreach (var s in sessionsCount)
    {
        Console.WriteLine($"{s.TheaterName,-17} | {s.SessionsCount}");
    }
    Console.WriteLine();

    
    Console.WriteLine("📌 Средняя стоимость билета по фильмам");
    
    var avgPriceByMovie = ticketService.GetAverageTicketPriceByMovie();
    foreach (var m in avgPriceByMovie)
    {
        Console.WriteLine($"{m.MovieTitle,-18} | {m.AvgPrice,8:F2}");
    }
    Console.WriteLine();

    Console.WriteLine("📌 Все проданные билеты");
    
    var allTicketsWithDetails = ticketService.GetAllTicketsWithDetails();
    foreach (var t in allTicketsWithDetails)
    {
        Console.WriteLine($"{t.TicketId,-9} | {t.MovieTitle,-18} | {t.TheaterName,-16} | {t.SeatNumber,-4} | {t.CustomerName,-8} | {t.Price,6:F2}");
    }
    Console.WriteLine();

    Console.WriteLine("📌 Кинотеатры без ближайших сеансов");
    
    var theatersWithoutSessions = screeningService.GetTheatersWithoutSessionsNext7Days();
    foreach (var t in theatersWithoutSessions)
    {
        Console.WriteLine(t);
    }
    Console.WriteLine();

    var years = new List<int> { 1994, 1999, 2010 };
    Console.WriteLine($" Фильмы по выбранным годам: {string.Join(", ", years)}");
    
    var moviesByYears = movieService.GetMoviesByYears(years);
    foreach (var m in moviesByYears)
    {
        Console.WriteLine($"{m.Title,-25} | {m.Year}");
    }
    Console.WriteLine();

    int minFreeSeats = 50;
    Console.WriteLine($" Сеансы с количеством свободных мест больше {minFreeSeats}");
    
    var freeSeatsScreenings = screeningService.GetScreeningsWithFreeSeatsMoreThan(minFreeSeats);
    foreach (var s in freeSeatsScreenings)
    {
        Console.WriteLine($"{s.Id,-2} | {s.MovieTitle,-12} | {s.AvailableSeats,-10} | {s.ScreeningTime:dd.MM.yyyy HH:mm}");
    }
    Console.WriteLine();

    Console.WriteLine("============ Самый продолжительный фильм ============");
    movieService.GetMovieWithMaxDuration();
}

Console.WriteLine("\nНажмите любую клавишу для выхода...");
Console.ReadKey();

