using ASM1232.Models;
using ASMFE.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ASMFE.Pages
{
    public class CreateProductModel : PageModel
    {
        private readonly ProductApiClient _client;

        public CreateProductModel(ProductApiClient client)
        {
            _client = client;
        }

        [BindProperty]
        public Product Product { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            await _client.CreateProductAsync(Product);
            return RedirectToPage("Index");
        }
    }
}
