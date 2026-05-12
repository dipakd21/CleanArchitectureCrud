using CleanArchitecture.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.Services
{
    public interface IBlogService
    {
        Task<List<Blog>> GetAllAsync();
        Task<Blog> GetByIdAsync(int id);
        Task<Blog> CreateAsync(Blog bolg);
        Task<int> UpdateAsync(int id, Blog blog);

        Task DeleteAsync(int id);
 //       Task<int> UpdateAsync(int id, CleanArchitecture.API.Controllers.BlogController updatedBlog);
    }
}
