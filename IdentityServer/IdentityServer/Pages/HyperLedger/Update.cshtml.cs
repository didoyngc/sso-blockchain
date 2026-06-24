using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IdentityServer.Pages.HyperLedger
{
    public class UpdateModel : PageModel
    {

        private readonly IHttpRequestService _httpRequestService;

        public UpdateModel(IHttpRequestService httpRequestService)
        {
            _httpRequestService = httpRequestService;
        }


        [BindProperty]
        public Asset User { get; set; }
        public async Task OnGetAsync(string id)
        {
            User = await _httpRequestService.GetUserById(id);
        }

        public async Task<IActionResult> OnPost()
        {
           if (!ModelState.IsValid)
           {
               return Page();
           }

           await _httpRequestService.UpdateUser(User);
           return RedirectToPage("Index");
        }
    }
}
