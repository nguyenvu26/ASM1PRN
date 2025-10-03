using ASM1232.Models;
using ASMFE.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace ASMFE.Pages
{
    public class DeleteModel : PageModel
    {
        private readonly ProductApiClient _httpClient;

        public DeleteModel(ProductApiClient httpClient)
        {
            _httpClient = httpClient;
        }

        [BindProperty]
        public Product Product { get; set; }

        // GET: Hiện confirm trước khi xóa
        public async Task<IActionResult> OnGetAsync(int id)
        {
            Product = await _httpClient.GetProductAsync(id);
            if (Product == null)
            {
                return NotFound();
            }
            return Page();
        }

        // POST: Thực hiện xóa
        public async Task<IActionResult> OnPostAsync(int id)
        {
            await _httpClient.DeleteProductAsync(id);
            TempData["Message"] = "Xóa sản phẩm thành công!";
            return RedirectToPage("/Index");
        }
    }
}
