using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SatraAsset.Data;
using SatraAsset.Model;

namespace SatraAsset.Pages
{
    public class PrivacyModel : PageModel
    {
        private readonly ApplicationDBContext _context;

        public PrivacyModel(ApplicationDBContext context)
        {
            _context = context;
        }
        public void OnGet()
        {
            //5
            //IList<AssetRecipient>? a= _context.AssetRecipient.Take(10).ToList();
        }
    }

}
