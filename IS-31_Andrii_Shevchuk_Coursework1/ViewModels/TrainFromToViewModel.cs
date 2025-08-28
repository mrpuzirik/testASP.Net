using IS_31_Andrii_Shevchuk_Coursework1.Models;

namespace IS_31_Andrii_Shevchuk_Coursework1.ViewModels
{
    public class TrainFromToViewModel
    {
        public IEnumerable<Station> AllStation { get; set; }
        public string StartStation { get; set; }
        public string EndStation { get; set; }
        public IEnumerable<Train> TrainFromTo { get; set; }
    }
}
