using IS_31_Andrii_Shevchuk_Coursework1.interfaces;
using IS_31_Andrii_Shevchuk_Coursework1.Mocks;
using IS_31_Andrii_Shevchuk_Coursework1.Models;
using IS_31_Andrii_Shevchuk_Coursework1.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace IS_31_Andrii_Shevchuk_Coursework1.Controllers
{
    public class StationController : Controller
    {

        private readonly ITrain _iTrain;
        private readonly IAllStation _iAllStation;
        public StationController(ITrain iTrain, IAllStation iAllStation)
        {
            _iTrain = iTrain;
            _iAllStation = iAllStation;
            foreach(var iStation in _iAllStation.Stations)
            {
                iStation.Train = FindTrainForThisStation(iStation.Name);
            }
        }
        private List<Train> FindTrainForThisStation(string name)
        {
            List<Train> trainsForThisStation = new List<Train>();
            foreach (var train in _iTrain.Trains)
            {
                foreach (var station in train.Station)
                {
                    if (station.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    {
                        trainsForThisStation.Add(train);
                    }
                }
            }
            return trainsForThisStation;
        }
        public ViewResult station()
        {

            StationViewModel obj = new StationViewModel
            {
                AllStations = _iAllStation.Stations.ToList(),
                CurrentStation = _iAllStation.Stations.FirstOrDefault(),
                SelectedStation = _iAllStation.Stations.FirstOrDefault()?.Name
            };
            return View(obj);
        }

         [HttpPost]
         public ViewResult curstation(StationViewModel model)
         {
            model.AllStations = _iAllStation.Stations;

            if (!string.IsNullOrEmpty(model.SelectedStation))
            {
                model.CurrentStation = _iAllStation.Stations.FirstOrDefault(t => t.Name == model.SelectedStation);
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Будь ласка, оберіть дійсну станцію.");
            }
            return View("station", model);
        }
    }
}
