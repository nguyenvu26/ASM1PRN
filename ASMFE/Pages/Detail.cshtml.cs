using ASMFE.Services;
using ASM1232.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ASMFE.Pages
{
    public class DetailModel : PageModel
    {
        private readonly ProductApiClient _httpClient;

        public DetailModel(ProductApiClient httpClient)
        {
            _httpClient = httpClient;
        }

        [BindProperty]
        public Product Product { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Product = await _httpClient.GetProductAsync(id);

            if (Product == null)
            {
                return NotFound();
            }

            return Page();
        }

    }
}
