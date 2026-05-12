using CleanArchitecture.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Domain.Interface
{
    public interface IBlogRepository
    {
        Task<List<Blog>> GetAllAsync();

        Task<Blog> GetByIdAsynk(int id);

        Task<Blog> CreateAsync(Blog bolg);
        Task<int> UpdateAsync(int id, Blog bolg);

        Task<int> DeleteAsync(int id);
    }
}
