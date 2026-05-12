using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Interface;
using CleanArchitecture.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Infrastructure.Repository
{
    public class BlogRepository : IBlogRepository
    {
        private readonly BlogDbContext _blogDbContext;

        public BlogRepository(BlogDbContext blogDbContext)
        {
            _blogDbContext = blogDbContext;
        
        }
        public async Task<Blog> CreateAsync(Blog blog)
        {
            await _blogDbContext.Blogs.AddAsync(blog);
            await _blogDbContext.SaveChangesAsync();
            return blog;

        }

        public async Task<int> DeleteAsync(int id)
        {
            var blog = await _blogDbContext.Blogs.FindAsync(id);

            if (blog == null)
            {
                return 0;
            }

            _blogDbContext.Blogs.Remove(blog);

            return await _blogDbContext.SaveChangesAsync();
        }

        public async Task<List<Blog>> GetAllAsync()
        {
           return await _blogDbContext.Blogs.ToListAsync();
        }

        public async Task<Blog> GetByIdAsynk(int id)
        {
            return await _blogDbContext.Blogs
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == id);
        }


        public async Task<int> UpdateAsync(int id, Blog blog)
        {
            var existingBlog = await _blogDbContext.Blogs.FindAsync(id);

            if (existingBlog == null)
            {
                return 0;
            }

            existingBlog.Name = blog.Name;
            existingBlog.Description = blog.Description;
            existingBlog.Author = blog.Author;
            existingBlog.ImageUrl = blog.ImageUrl;

            return await _blogDbContext.SaveChangesAsync();
        }
    }
    }
