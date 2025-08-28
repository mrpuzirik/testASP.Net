using IS_31_Andrii_Shevchuk_Coursework1.Models;

namespace IS_31_Andrii_Shevchuk_Coursework1.ViewModels
{
    public class AdminViewModel
    {
        public IEnumerable<Station> AllStations { get; set; }
        public string SelectedStation { get; set; }
        public IEnumerable<Train> AllTrain { get; set; }
        public string SelectedTrain { get; set; }
        public Train curettrain {  get; set; }
        public string arivaltime {  get; set; }
        public string departuredate { get; set;}
    }
}
