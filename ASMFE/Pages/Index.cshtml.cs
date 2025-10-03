using ASM1232.Models;
using ASMFE.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ASMFE.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ProductApiClient _client;

        public IndexModel(ProductApiClient client)
        {
            _client = client;
        }

        public List<Product> Products { get; set; } = new();

        public async Task OnGetAsync()
        {
            Products = await _client.GetProductsAsync();
        }
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _client.DeleteProductAsync(id);  // g?i API DELETE
            return RedirectToPage(); // reload l?i danh sách
        }

    }
}
