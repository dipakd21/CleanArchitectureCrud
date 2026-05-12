using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.Services
{
    public class BlogService : IBlogService
    {
        private readonly IBlogRepository _blogRepository;

        public BlogService(IBlogRepository blogRepository)
        {
            _blogRepository = blogRepository;
        }
        public async Task<Blog> CreateAsync(Blog bolg)
        {
           return await _blogRepository.CreateAsync(bolg);
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _blogRepository.DeleteAsync(id);
        }

        public async Task<List<Blog>> GetAllAsync()
        {
           return await (_blogRepository.GetAllAsync());
        }

        public async Task<Blog> GetByIdAsync(int id)
        {
            return await _blogRepository.GetByIdAsynk(id);
        }

        public async Task<int> UpdateAsync(int id, Blog blog)
        {
            return await _blogRepository.UpdateAsync(id, blog);
        }

        //public Task<int> UpdateAsync(int id, CleanArchitecture.API.Controllers.BlogController updatedBlog)
        //{
        //    throw new NotImplementedException();
        //}

        Task IBlogService.DeleteAsync(int id)
        {
            return DeleteAsync(id);
        }
    }
}
