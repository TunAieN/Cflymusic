using Microsoft.AspNetCore.Mvc;
using WebCflymusic.Models;

namespace WebCflymusic.ViewComponents
{
	public class MenuViewComponents : ViewComponent
	{
		private readonly CflymusicContext _context;


		public MenuViewComponents(CflymusicContext context)
		{
			_context = context;
		}

		public async Task<IViewComponentResult> InvokeAsync()
		{
			var items = _context.Menus.Where(m => (bool)m.Status).
			OrderBy(m => m.SortOrder).ToList();
			
			return await Task.FromResult<IViewComponentResult>(View(items));
		}
	}
}
