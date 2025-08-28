using IS_31_Andrii_Shevchuk_Coursework1.interfaces;
using IS_31_Andrii_Shevchuk_Coursework1.Models;
using IS_31_Andrii_Shevchuk_Coursework1.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace IS_31_Andrii_Shevchuk_Coursework1.Controllers
{
    public class TrainFromToController : Controller
    {
        private readonly IAllStation _stationService;
        private readonly ITrain _iTrain;
        public TrainFromToController(IAllStation stationService, ITrain iTrain)
        {
            _iTrain = iTrain;
            _stationService = stationService;
            foreach (var iStation in _stationService.Stations)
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
        public IActionResult trainFromTo()
        {
            var model = new TrainFromToViewModel
            {
                AllStation = _stationService.Stations,
                StartStation = _stationService.Stations.First().Name,
                EndStation = _stationService.Stations.Last().Name,
            };
            return View(model);
        }

        private List<Train> TrainForThisTrip(string start, string end)
        {
            List<Train> trainList = new List<Train>();

            foreach (var train in _stationService.Stations.SelectMany(station => station.Train).Distinct())
            {
                var startIndex = train.Station.FindIndex(s => s.Name == start);
                var endIndex = train.Station.FindIndex(s => s.Name == end);

                if (startIndex != -1 && endIndex != -1 && startIndex < endIndex)
                {
                    trainList.Add(train);
                }
            }

            return trainList;
        }

        [HttpPost]
        public ViewResult TrainForTrip(string StartStation, string EndStation)
        {
            var model = new TrainFromToViewModel
            {
                AllStation = _stationService.Stations,
                StartStation = StartStation,
                EndStation = EndStation
            };

            if (!string.IsNullOrEmpty(model.StartStation) && !string.IsNullOrEmpty(model.EndStation) && model.StartStation != model.EndStation)
            {
                model.TrainFromTo = TrainForThisTrip(model.StartStation, model.EndStation);
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Будь ласка, оберіть дійсні станцію, або щоб станція початку не була така сама як станція кінця маршуту.");
            }
            return View("trainFromTo", model);
        }
    }
}
