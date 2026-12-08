using MVCTask.Service;
using Microsoft.AspNetCore.Mvc;
using MVCTask.Models;

namespace GymManagement.PL.Controllers
{
    public class TrainersController : Controller
    {
        private readonly TrainerService _trainerService;

        public TrainersController(TrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        
        
        public async Task<IActionResult> Index()
        {
            var trainers = await _trainerService.GetAllTrainersAsync();
            return View(trainers);
        }
        

        #region Create Trainer
        public IActionResult Create()
        {
            return View();
        }

        // POST: Trainer/Create
        [HttpPost]
        public async Task<IActionResult> CreateTrainer(CreateTrainerViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(nameof(Create), model);
            }


            var result = await _trainerService.CreateTrainerAsync(model);

            if (result)
            {
                TempData["SuccessMessage"] = "Trainer created successfully!";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError("DataMissed", "Trainer with this email or phone already exists.");
                return View(nameof(Create), model);
            }

        }
      

        
        public async Task<IActionResult> Details(int id)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id);

            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }
        

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var trainer = await _trainerService.GetTrainerToUpdateAsync(id);

            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        
        [HttpPost]
        public async Task<IActionResult> Edit(int id, TrainerToUpdateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var result = await _trainerService.UpdateTrainerAsync(id, model);

            if (result)
            {
                TempData["SuccessMessage"] = "Trainer updated successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to update trainer.";
            }

            return RedirectToAction(nameof(Index));

        }
        

       
        public async Task<IActionResult> Delete(int id)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id);

            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.TrainerId = trainer.Id;
            return View();
        }

        
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _trainerService.RemoveTrainerAsync(id);

            if (result)
            {
                TempData["SuccessMessage"] = "Trainer deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete trainer";
            }


            return RedirectToAction(nameof(Index));
        }
        


    }
}

