using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SatraAsset.Pages
{
    [AllowAnonymous]
    public class ConstructionModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
