using IS_31_Andrii_Shevchuk_Coursework1.Models;

namespace IS_31_Andrii_Shevchuk_Coursework1.ViewModels
{
	public class StationViewModel
	{
		public IEnumerable<Station> AllStations { get; set; }
		public Station CurrentStation { get; set; }
        public string SelectedStation { get; set; }
    }
}
