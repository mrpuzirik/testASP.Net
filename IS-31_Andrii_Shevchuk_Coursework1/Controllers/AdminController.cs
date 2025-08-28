using IS_31_Andrii_Shevchuk_Coursework1.interfaces;
using IS_31_Andrii_Shevchuk_Coursework1.Mocks;
using IS_31_Andrii_Shevchuk_Coursework1.Models;
using IS_31_Andrii_Shevchuk_Coursework1.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace IS_31_Andrii_Shevchuk_Coursework1.Controllers
{
    public class AdminController : Controller
    {
        private readonly IAdmins _admins;
        private readonly ITrain _trainService;
        private readonly IAllStation _stationService;
        private Train _curtrain;
        public AdminController (IAdmins admins, ITrain trainService, IAllStation stationService)
        {
            _admins = admins;
            _trainService = trainService;
            _stationService = stationService;
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            foreach (var admin in _admins.Admins)
            {
                if (username == admin.login && password == admin.password)
                {
                    return RedirectToAction("Edit");
                }

            }           

            ViewBag.Message = "Invalid username or password";
            return View();
        }
        public IActionResult Edit()
        {
            var model = new AdminViewModel
            {
                AllTrain = _trainService.Trains,
                AllStations = _stationService.Stations
            };
            return View(model);
        }
        [HttpPost]
        public IActionResult AddTrain(string SelectedTrain)
        {
            _trainService.AddNewTrain(SelectedTrain);
            var model = new AdminViewModel
            {
                AllTrain = _trainService.Trains,
                AllStations = _stationService.Stations
            };
            return View("Edit", model);
        }
        [HttpPost]
        public IActionResult DeleteTrain(string SelectedTrain)
        {            
            _trainService.DeleteTrain(SelectedTrain);
            var model = new AdminViewModel
            {
                AllTrain = _trainService.Trains,
                AllStations = _stationService.Stations
            };
            return View("Edit", model);
        }
        [HttpPost]
        public IActionResult AddStation(string SelectedStation)
        {
            _stationService.AddNewStation(SelectedStation);
            var model = new AdminViewModel
            {
                AllTrain = _trainService.Trains,
                AllStations = _stationService.Stations
            };
            return View("Edit", model);
        }
        [HttpPost]
        public IActionResult DeleteStation(string SelectedStation)
        {
            _stationService.RemoveStation(SelectedStation);
            var model = new AdminViewModel
            {
                AllTrain = _trainService.Trains,
                AllStations = _stationService.Stations
            };
            return View("Edit", model);
        }
        [HttpPost]
        public IActionResult EditStation(string SelectedTrain)
        {
            _curtrain = _trainService.Trains.FirstOrDefault(t => t.Name == SelectedTrain);
            var model = new AdminViewModel
            {
                AllStations = _stationService.Stations,
                AllTrain = _trainService.Trains,
                SelectedTrain = SelectedTrain,
                curettrain = _curtrain,
            };
            return View("EditStopStation", model);
        }
        [HttpPost]
        public IActionResult DeleteStopStation(string SelectedStopStation, string SelectedTrain)
        {
            _curtrain = _trainService.Trains.FirstOrDefault(t => t.Name == SelectedTrain);
            StationStop temp = _curtrain.Station.FirstOrDefault(t => t.Name == SelectedStopStation);
            _curtrain.Station.Remove(temp);
            var model = new AdminViewModel
            {
                AllStations = _stationService.Stations,
                AllTrain = _trainService.Trains,
                curettrain = _curtrain,
                SelectedTrain = SelectedTrain,
            };
            return View("EditStopStation", model);
        }
        [HttpPost]
        public IActionResult AddNewStopStation(string SelectedStopStation, string arivaltime, string departuredate, string SelectedTrain)
        {
            _curtrain = _trainService.Trains.FirstOrDefault(t => t.Name == SelectedTrain);
            
            _curtrain.Station.Add(new StationStop
            {
                Name = SelectedStopStation,
                ArrivaleTime = DateTime.Parse(arivaltime),
                DepartureTime = DateTime.Parse(departuredate)
            });
            var model = new AdminViewModel
            {
                AllStations = _stationService.Stations,
                AllTrain = _trainService.Trains,
                curettrain = _curtrain,
                SelectedTrain = SelectedTrain,
            };
            return View("EditStopStation", model);
        }
    }
}
