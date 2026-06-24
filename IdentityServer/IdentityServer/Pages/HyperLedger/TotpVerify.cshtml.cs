using System.Diagnostics;
using duende.deneme.ui.Pages;
using duende.deneme.ui.Pages.Login;
using Duende.IdentityServer;
using Duende.IdentityServer.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;

namespace IdentityServer.Pages.HyperLedger
{
    public class TotpVerifyModel : PageModel
    {

         private readonly IHttpRequestService _httpRequestService;

        [BindProperty]
        public string TotpCode { get; set; }

        public bool? VerificationResult { get; set; }
        public string VerificationMessage { get; set; }
        public InputModel _input { get; set; }
        public IdentityServerUser _user { get; set; }
        public AuthenticationProperties _props { get; set; }
        public AuthorizationRequest _context { get; set; }
        
        public TotpVerifyModel(IHttpRequestService httpRequestService)
        {
            _httpRequestService = httpRequestService;
        }

        public void OnGet()
        {


        }

        public async Task<IActionResult> OnPost()
        {
            // Stopwatch stopwatch = new Stopwatch();
            // stopwatch.Start();

            var inputJson = HttpContext.Session.GetString("Input");
            var userJson = HttpContext.Session.GetString("User");
            var propsJson = HttpContext.Session.GetString("Props");
            var contextJson = HttpContext.Session.GetString("Context");

            if (string.IsNullOrWhiteSpace(inputJson) || string.IsNullOrWhiteSpace(userJson) || string.IsNullOrWhiteSpace(propsJson))
            {
                VerificationResult = false;
                VerificationMessage = "Session expired. Please log in again.";
                return Page();
            }

            _input = JsonConvert.DeserializeObject<InputModel>(inputJson);
            _user = JsonConvert.DeserializeObject<IdentityServerUser>(userJson);
            _props = JsonConvert.DeserializeObject<AuthenticationProperties>(propsJson);
            _context = string.IsNullOrWhiteSpace(contextJson)
                ? null
                : JsonConvert.DeserializeObject<AuthorizationRequest>(contextJson);

            var response = await _httpRequestService.VerifySsoTotpAsync(_input.Username, TotpCode);

            VerificationResult = response.Success;
            VerificationMessage = response.Success ? "Verification successful!" : $"TOTP verification failed: {response.Error}";

            if (VerificationResult.Value)
            {
                //return Redirect(returnUrl ?? "~/");
                await HttpContext.SignInAsync(_user, _props);


                if (_context != null)
                {

                    // we can trust model.ReturnUrl since GetAuthorizationContextAsync returned non-null
                    return Redirect(_input.ReturnUrl ?? "~/");
                }

                // request for a local page
                if (Url.IsLocalUrl(_input.ReturnUrl))
                {
                    return Redirect(_input.ReturnUrl);
                }
                else if (string.IsNullOrEmpty(_input.ReturnUrl))
                {
                    return Redirect("~/");
                }
                else
                {
                    // user might have clicked on a malicious link - should be logged
                    throw new ArgumentException("invalid return URL");
                }
            }
            return Page();
        }
    }
}
