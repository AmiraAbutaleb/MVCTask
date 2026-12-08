using MVCTask.Entity;
using MVCTask.Models;
using MVCTask.Repository;

namespace GymManagement.BLL.Services.Classes
{
    public class TrainerService 
    {

        private readonly TrainerReposetory _trainerRepository;

        public TrainerService(TrainerReposetory repo)
        {
            _trainerRepository = repo;
        }
        public async Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);

            return trainers.Select(t => new Trainer()
            {
                Id = t.Id,
                Name = t.Name,
                Email = t.Email,
                Phone = t.Phone,
                Specialty = t.Speciality.ToString()
            });
        }

        public async Task<Trainer> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(trainerId, ct);
            if (trainer is null) return null;

            return new Trainer()
            {
                Name = trainer.Name,
                Specialty = $"{trainer.Speciality.ToString()} Trainer",
                Email = trainer.Email,
                Phone = trainer.Phone,
                DateOfBirth = trainer.DateOfBirth.ToString()
                

            };
        }


        public async Task<Trainer> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(trainerId, ct);
            if (trainer is null) return null;

            return new TrainerToUpdateViewModel()
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Specialties = trainer.Speciality
            };



        }




        public async Task<bool> UpdateTrainerAsync(int trainerId, Trainer tr, CancellationToken ct = default)
        {

            var trainer = await _trainerRepository.GetByIdAsync(trainerId);
            if (trainer is null) return false;

            if (await _trainerRepository.AnyAsync(t => t.Email == tr.Email && t.Id != trainerId, ct))
                return false;

            if (await _trainerRepository.AnyAsync(t => t.Phone == tr.Phone && t.Id != trainerId, ct))
                return false;

            trainer.Email = tr.Email;
            trainer.Phone = tr.Phone;
            trainer.Speciality = tr.Specialty;
            
            trainer.UpdatedAt = DateTime.Now;


            _trainerRepository.Update(trainer);
            
            var res= await _trainerRepository.SaveChangesAsync(ct);
            return res > 0;


        }


        public async Task<bool> CreateTrainerAsync(Trainer trainer, CancellationToken ct = default)
        {
            try
            {

                if (await IsEmailExists(trainer.Email) || await IsPhoneExists(trainer.Phone)) return false;
                var TrainerEntity = new Trainer()
                {
                    Name = trainer.Name,
                    DateOfBirth = trainer.DateOfBirth,
                    Phone = trainer.Phone,
                    Email = trainer.Email,
                    Specialty = trainer.Specialty 
                   
                };


                _trainerRepository.Add(TrainerEntity);
                

               return 

            }
            catch (Exception)
            {
                return false;
            }
        }



        public async Task<bool> RemoveTrainerAsync(int trainerId, CancellationToken ct = default)
        {
            var trainerToRemove = await _trainerRepository.GetByIdAsync(trainerId);
            if (trainerToRemove is null || await HasActiveSessions(trainerId, ct)) return false;
            _trainerRepository.Delete(trainerToRemove);

            var res = await _trainerRepository.SaveChangesAsync();
            return res > 0;
        }

        #region Helper Methods
        private async Task<bool> IsEmailExists(string email)
        {
            var existing = await _trainerRepository.AnyAsync(m => m.Email == email);
            return existing;
        }
        private async Task<bool> IsPhoneExists(string phone)
        {
            var existing = await _trainerRepository.AnyAsync(m => m.Phone == phone);
            return existing;
        }
        private async Task<bool> HasActiveSessions(int Id, CancellationToken ct)
        {
            var activeSessions = await _sessionRepository.AnyAsync(s => s.TrainerId == Id && s.StartDate > DateTime.Now, ct);
            return activeSessions;
        }


        #endregion

    }
}

