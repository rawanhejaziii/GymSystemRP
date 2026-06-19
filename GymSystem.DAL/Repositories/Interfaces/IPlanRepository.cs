using GymSystem.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymSystem.DAL.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAll();
        Task<Plan?> GetById(int Id);
        void Add(Plan plan);
        void Update(Plan plan);
        void Delete(int Id);
        Task<int> CompleteAsync();

    }
}
