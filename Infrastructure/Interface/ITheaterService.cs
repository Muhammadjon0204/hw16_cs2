using System;
using Domain;

namespace Infrastructure.Interface;

public interface ITheater
{
        List<Theater> GetAllTheaters();
        Theater GetTheaterById(int id);
        void AddTheater(Theater theater);
        void UpdateTheater(Theater theater);
        void DeleteTheater(int id);
        List<string> GetTheatersByMovieTitle(string movieTitle);

}
