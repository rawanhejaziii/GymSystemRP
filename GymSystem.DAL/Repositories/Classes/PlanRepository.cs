using GymSystem.DAL.Contexts;
using GymSystem.DAL.Entities;
using GymSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymSystem.DAL.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext gymDbContext;
        public PlanRepository(GymDbContext _gymDbContext)
        {
            gymDbContext = _gymDbContext;
        }

        public void Add(Plan plan)
        {
            gymDbContext.Plans.Add(plan);
        }

        public async Task<int> CompleteAsync()
        {
            return await gymDbContext.SaveChangesAsync();
        }

        public void Delete(int Id)
        {
            var plan = gymDbContext.Plans.FirstOrDefault(p => p.Id == Id);
            if (plan != null)
                gymDbContext.Plans.Remove(plan);
        }

        public async Task<IEnumerable<Plan>> GetAll()
        {
            return await gymDbContext.Plans.ToListAsync();
        }

        public async Task<Plan?> GetById(int Id)
        {
            return await gymDbContext.Plans.FirstOrDefaultAsync(p => p.Id == Id);

        }

        public void Update(Plan plan)
        {
            gymDbContext.Plans.Update(plan);
        }
    }
}
