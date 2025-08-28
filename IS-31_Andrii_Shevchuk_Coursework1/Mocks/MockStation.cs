using IS_31_Andrii_Shevchuk_Coursework1.interfaces;
using IS_31_Andrii_Shevchuk_Coursework1.Models;
using System.Collections.Generic;
using System.Linq;

namespace IS_31_Andrii_Shevchuk_Coursework1.Mocks
{
    public class MockStation : IAllStation
    {
        private readonly ITrain _train = new MockTrains();
        private readonly List<Train> _trains;
        private readonly List<Station> _stations;
        public MockStation()
        {
            _trains = (List<Train>)_train.Trains;

            _stations = new List<Station>
            {
                new Station {Name = "Київ"},
                new Station {Name = "Вінниця"},
                new Station {Name = "Дніпро"},
                new Station {Name = "Запоріжжя"},
                new Station {Name = "Івано-Франківськ"},
                new Station {Name = "Львів"},
                new Station {Name = "Мукачево"},
                new Station {Name = "Одеса"},
                new Station {Name = "Полтава"},
                new Station {Name = "Суми"},
                new Station {Name = "Тернопіль"},
                new Station {Name = "Ужгород"},
                new Station {Name = "Харків"},
                new Station {Name = "Хмельницький"},
                new Station {Name = "Чернігів"},
            };

        }
        public IEnumerable<Station> Stations => _stations;

        
        public void AddNewStation(string Name)
        {
            _stations.Add(new Station { Name = Name});
        }
        public void RemoveStation(string Name)
        {
            Station Fordelete = _stations.FirstOrDefault(s => s.Name == Name);
            _stations.Remove(Fordelete);
        }
    }
}
