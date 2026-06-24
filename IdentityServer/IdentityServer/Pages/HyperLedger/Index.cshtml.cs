using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using static Duende.IdentityServer.Models.IdentityResources;

namespace IdentityServer.Pages.HyperLedger
{
    public class IndexModel : PageModel
    {
        private readonly IHttpRequestService _httpRequestService;

        public IndexModel(IHttpRequestService httpRequestService)
        {
            _httpRequestService = httpRequestService;
        }

        public List<BlockchainUser> Users { get; set; }
        public async Task OnGetAsync()
        {

            Users = await _httpRequestService.GetAllSsoUsersAsync();

        }
    }
}
