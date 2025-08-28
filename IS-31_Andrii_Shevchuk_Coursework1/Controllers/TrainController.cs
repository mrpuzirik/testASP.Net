using IS_31_Andrii_Shevchuk_Coursework1.interfaces;
using IS_31_Andrii_Shevchuk_Coursework1.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace IS_31_Andrii_Shevchuk_Coursework1.Controllers
{
    public class TrainController : Controller
    {
        private readonly ITrain _iTrain;

        public TrainController(ITrain iTrain)
        {
            _iTrain = iTrain;   
        }

        public ViewResult train()
        {
            TrainViewModel obj = new TrainViewModel()
            {
                AllTrain = _iTrain.Trains,
                CurrentTrain = _iTrain.Trains.FirstOrDefault(),
                SelectedTrain = _iTrain.Trains.FirstOrDefault().Name
            };
            return View(obj);
        }

        [HttpPost]
        public ViewResult curtrain(TrainViewModel model)
        {
            model.AllTrain = _iTrain.Trains;

            if (!string.IsNullOrEmpty(model.SelectedTrain))
            {
                model.CurrentTrain = _iTrain.Trains.FirstOrDefault(t => t.Name == model.SelectedTrain);
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Будь ласка, оберіть дійсний потяг.");
            }
            return View("train", model);
        }
    }
}
