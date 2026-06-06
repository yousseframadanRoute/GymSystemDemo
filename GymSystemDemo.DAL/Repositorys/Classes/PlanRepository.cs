using GymSystemDemo.DAL.Context;
using GymSystemDemo.DAL.Entities;
using GymSystemDemo.DAL.Repositorys.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDemo.DAL.Repositorys.Classes
{
    public class PlanRepository : IPlanRepositorty
    {
        private readonly GymDbContext dbContext;
        public PlanRepository(GymDbContext db){
            dbContext = db;
            }

        public async Task<IEnumerable<Plan>> GetAllAsync(bool tracking = false, CancellationToken ct = default)
        {
            //if (tracking)
            //{
            //    return await dbContext.Plans.ToListAsync();
            //}
            //else
            //{
            //    return await dbContext.Plans.AsNoTracking().ToListAsync(ct);
            //}

            //i can make it in one line 
            IQueryable<Plan> query = tracking ? dbContext.Plans : dbContext.Plans.AsNoTracking();
            return await query.ToListAsync(ct);

        }
        public async Task<Plan?> GetByIdAsync(int id,CancellationToken ct=default)
        {
            return await dbContext.Plans.FirstOrDefaultAsync(p => p.Id == id,ct);
        }
        public void Add(Plan plan)
        {
           dbContext.Plans.Add(plan);
        }

        public async Task<int> ComplateAsync()
        {
          return await dbContext.SaveChangesAsync();
        }

        public void Delete(int id)
        {
           var prouduct= dbContext.Plans.FirstOrDefault(plan => plan.Id == id);
            if (prouduct != null) 
               dbContext.Remove(prouduct);
        }

        public void Update(Plan plan)
        {
            dbContext.Plans.Update(plan);
        }
    }
}
