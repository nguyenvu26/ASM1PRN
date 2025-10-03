using ASM1232.DTO;
using ASMFE.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ASMFE.Pages
{
    public class UpdateModel : PageModel
    {
        private readonly ProductApiClient _client;

        public UpdateModel(ProductApiClient client)
        {
            _client = client;
        }

        [BindProperty]
        public ProductUpdateDto Product { get; set; } = new ProductUpdateDto();

        [FromRoute]
        public int Id { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var product = await _client.GetProductAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            // Map sang UpdateDto
            Product = new ProductUpdateDto
            {
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                ImageUrl = product.ImageUrl
            };

            Id = id;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            await _client.UpdateProductAsync(Id, Product);
            return RedirectToPage("Index");
        }
    }
}
