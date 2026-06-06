using GymSystemDemo.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDemo.DAL.Repositorys.Interfaces
{
    public interface IPlanRepositorty
    {
        Task<IEnumerable<Plan>> GetAllAsync(bool tracking=false,CancellationToken ct=default);
        Task<Plan?> GetByIdAsync(int id,CancellationToken ct=default);
        void Add (Plan plan);
        void Update (Plan plan);
        void Delete (int id);
        Task<int> ComplateAsync();
    }
}
