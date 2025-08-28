using IS_31_Andrii_Shevchuk_Coursework1.interfaces;
using IS_31_Andrii_Shevchuk_Coursework1.Models;
using System.Data;

namespace IS_31_Andrii_Shevchuk_Coursework1.Mocks
{
    public class MockTrains : ITrain
    {

        private readonly List<Train> _trains ;
        public MockTrains() {
            _trains = new List<Train>
            {
                new Train { Name = "056", IsFavourite = true, 
                    Station = new List<StationStop>{
                        new StationStop { Name = "Київ", ArrivaleTime = new DateTime(2024, 5, 10, 8, 0, 0), DepartureTime = new DateTime(2024, 5, 10, 8, 15, 0)},
                        new StationStop { Name = "Харків", ArrivaleTime = new DateTime(2024, 5, 10, 10, 0, 0), DepartureTime = new DateTime(2024, 5, 10, 10, 15, 0) },
                        new StationStop { Name = "Львів", ArrivaleTime = new DateTime(2024, 5, 16, 8, 0, 0), DepartureTime = new DateTime(2024, 5, 16, 8, 15, 0)} } },
                new Train { Name = "060", IsFavourite = false, 
                    Station = new List<StationStop>{
                        new StationStop { Name = "Київ", ArrivaleTime = new DateTime(2024, 6, 10, 8, 0, 0), DepartureTime = new DateTime(2024, 6, 10, 8, 15, 0)},
                        new StationStop { Name = "Харків", ArrivaleTime = new DateTime(2024, 6, 10, 10, 0, 0), DepartureTime = new DateTime(2024, 6, 10, 10, 15, 0) },
                        new StationStop { Name = "Львів", ArrivaleTime = new DateTime(2024, 6, 16, 8, 0, 0), DepartureTime = new DateTime(2024, 6, 16, 8, 15, 0)},
                        new StationStop { Name = "Вінниця", ArrivaleTime = new DateTime(2024, 6, 20, 8, 0, 0), DepartureTime = new DateTime(2024, 6, 20, 8, 15, 0)}
                    }                    
                },
                new Train
                {
                    Name = "070",
                    IsFavourite = true,
                    Station = new List<StationStop>
                    {
                        new StationStop { Name = "Одеса", ArrivaleTime = new DateTime(2024, 7, 5, 9, 0, 0), DepartureTime = new DateTime(2024, 7, 5, 9, 15, 0)},
                        new StationStop { Name = "Дніпро", ArrivaleTime = new DateTime(2024, 7, 5, 11, 30, 0), DepartureTime = new DateTime(2024, 7, 5, 11, 45, 0)},
                        new StationStop { Name = "Запоріжжя", ArrivaleTime = new DateTime(2024, 7, 6, 6, 0, 0), DepartureTime = new DateTime(2024, 7, 6, 6, 15, 0)},
                        new StationStop { Name = "Полтава", ArrivaleTime = new DateTime(2024, 7, 7, 10, 0, 0), DepartureTime = new DateTime(2024, 7, 7, 10, 15, 0)}
                    }
                },
                new Train
                {
                    Name = "101",
                    IsFavourite = false,
                    Station = new List<StationStop>
                    {
                        new StationStop { Name = "Львів", ArrivaleTime = new DateTime(2024, 8, 1, 7, 30, 0), DepartureTime = new DateTime(2024, 8, 1, 7, 45, 0)},
                        new StationStop { Name = "Тернопіль", ArrivaleTime = new DateTime(2024, 8, 1, 9, 0, 0), DepartureTime = new DateTime(2024, 8, 1, 9, 15, 0)},
                        new StationStop { Name = "Хмельницький", ArrivaleTime = new DateTime(2024, 8, 2, 11, 0, 0), DepartureTime = new DateTime(2024, 8, 2, 11, 15, 0)},
                        new StationStop { Name = "Київ", ArrivaleTime = new DateTime(2024, 8, 2, 14, 0, 0), DepartureTime = new DateTime(2024, 8, 2, 14, 15, 0)}
                    }
                },
                new Train
                {
                    Name = "505",
                    IsFavourite = true,
                    Station = new List<StationStop>
                    {
                        new StationStop { Name = "Харків", ArrivaleTime = new DateTime(2024, 9, 10, 5, 0, 0), DepartureTime = new DateTime(2024, 9, 10, 5, 15, 0)},
                        new StationStop { Name = "Суми", ArrivaleTime = new DateTime(2024, 9, 10, 7, 0, 0), DepartureTime = new DateTime(2024, 9, 10, 7, 15, 0)},
                        new StationStop { Name = "Чернігів", ArrivaleTime = new DateTime(2024, 9, 11, 9, 0, 0), DepartureTime = new DateTime(2024, 9, 11, 9, 15, 0)},
                        new StationStop { Name = "Київ", ArrivaleTime = new DateTime(2024, 9, 12, 11, 0, 0), DepartureTime = new DateTime(2024, 9, 12, 11, 15, 0)}
                    }
                },
                new Train
                {
                    Name = "710",
                    IsFavourite = false,
                    Station = new List<StationStop>
                    {
                        new StationStop { Name = "Ужгород", ArrivaleTime = new DateTime(2024, 10, 15, 6, 0, 0), DepartureTime = new DateTime(2024, 10, 15, 6, 15, 0)},
                        new StationStop { Name = "Мукачево", ArrivaleTime = new DateTime(2024, 10, 15, 8, 0, 0), DepartureTime = new DateTime(2024, 10, 15, 8, 15, 0)},
                        new StationStop { Name = "Івано-Франківськ", ArrivaleTime = new DateTime(2024, 10, 16, 12, 0, 0), DepartureTime = new DateTime(2024, 10, 16, 12, 15, 0)},
                        new StationStop { Name = "Львів", ArrivaleTime = new DateTime(2024, 10, 17, 14, 0, 0), DepartureTime = new DateTime(2024, 10, 17, 14, 15, 0)}
                    }
                }

            }; 
        }        
        
        public void AddNewTrain(string Name)
        {
            _trains.Add(new Train {  Name = Name, IsFavourite = false });
        }
        public void DeleteTrain(string Name)
        {
            Train temp = _trains.FirstOrDefault(t => t.Name == Name); 
            _trains.Remove(temp);
        }
        public IEnumerable<Train> Trains => _trains;
    }
}
