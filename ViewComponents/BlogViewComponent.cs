using Harmic.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Harmic.ViewComponents
{
    public class BlogViewComponent : ViewComponent
    {
        private readonly HarmicContext _context;

        public BlogViewComponent(HarmicContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var items = _context.TbBlogs.Include(m => m.TbBlogComments)
                                        .Where(m => (bool)m.IsActive)
                                        .OrderByDescending(m => m.BlogId).ToList();

            return await Task.FromResult<IViewComponentResult>(View(items));
        }
    }
}
