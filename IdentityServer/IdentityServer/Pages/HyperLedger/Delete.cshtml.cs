using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IdentityServer.Pages.HyperLedger
{
    public class DeleteModel : PageModel
    {

        private readonly IHttpRequestService _httpRequestService;

        public DeleteModel(IHttpRequestService httpRequestService)
        {
            _httpRequestService = httpRequestService;
        }

        [BindProperty]
        public Asset User { get; set; }

        public async Task OnGetAsync(string id)
        {
            User = await _httpRequestService.GetUserById(id);
        }

        public IActionResult OnPost(string id)
        {
            _httpRequestService.DeleteUser(id);
           return RedirectToPage("Index");
        }
    }
}
