using IS_31_Andrii_Shevchuk_Coursework1.Models;

namespace IS_31_Andrii_Shevchuk_Coursework1.interfaces
{
    public interface ITrain
    {
        IEnumerable<Train> Trains { get; }
        void AddNewTrain(string Name);
        void DeleteTrain(string Name);
    }
}
