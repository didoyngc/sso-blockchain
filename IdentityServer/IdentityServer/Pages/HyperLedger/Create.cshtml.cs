using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TwoFactorAuthNet;

namespace IdentityServer.Pages.HyperLedger
{
    public class CreateModel : PageModel
    {
        private readonly IHttpRequestService _httpRequestService;

        public CreateModel(IHttpRequestService httpRequestService)
        {
            _httpRequestService = httpRequestService;
        }



        [BindProperty]
        public Asset User { get; set; }
        public string? GeneratedSecret { get; set; }
        public string? RegistrationMessage { get; set; }
        public bool RegistrationSucceeded { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPost()
        {
           if (!ModelState.IsValid)
           {
               return Page();
           }
           
            var tfa = new TwoFactorAuth("SSO");
            var secret = string.IsNullOrWhiteSpace(User.Owner) ? tfa.CreateSecret(160) : User.Owner;
            var response = await _httpRequestService.RegisterSsoUserAsync(User.ID ?? string.Empty, secret);

            RegistrationSucceeded = response.Success;
            GeneratedSecret = response.Success ? secret : null;
            RegistrationMessage = response.Success
                ? "User registered on Hyperledger Fabric. Configure the authenticator with the secret below."
                : $"Registration failed: {response.Error}";

            return Page();
        }
    }
}
