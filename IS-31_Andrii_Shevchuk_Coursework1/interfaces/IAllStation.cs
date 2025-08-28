using IS_31_Andrii_Shevchuk_Coursework1.Models;

namespace IS_31_Andrii_Shevchuk_Coursework1.interfaces
{
    public interface IAllStation
    {
        IEnumerable<Station> Stations {get;}
        void AddNewStation(string Name);
        void RemoveStation(string Name);
    }
}
