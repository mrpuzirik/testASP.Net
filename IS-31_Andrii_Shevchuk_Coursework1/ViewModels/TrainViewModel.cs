using IS_31_Andrii_Shevchuk_Coursework1.Models;

namespace IS_31_Andrii_Shevchuk_Coursework1.ViewModels
{
    public class TrainViewModel
    {
        public IEnumerable<Train> AllTrain { get; set; }
        public Train CurrentTrain { get; set; }
        public string SelectedTrain { get; set; }
    }
}
