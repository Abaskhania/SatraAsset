using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SatraAsset.Data;
using SatraAsset.Model;

namespace SatraAsset.Pages.Assets
{
    [Authorize(Roles ="Admin")]
    public class AssetsByRecipientModel : PageModel
    {
        public List<Asset> Assets { get; set; } = new();
        public List<MyAssetCode> MyAssetCodes { get; set; } = new();
        private readonly ApplicationDBContext _context;

        public AssetsByRecipientModel(ApplicationDBContext context)
        {
            _context = context;
        }
        [BindProperty(SupportsGet =true)]
        public int PersonelID { get; set; }
        public SelectList AssetRecipient { get; set; }
        public void OnGet()
        {
            AssetRecipient = new SelectList(_context.Personels.OrderBy(s => s.Family), nameof(Personel.ID), nameof(Personel.FullName));
            loadAssets();
        }
        private void loadAssets()
        {
            //this.MyAssetCodes = _context.MyAssetCodes.Include(t => t.Location).Where(a => a.Username == User.Identity.Name).ToList();
            var query = _context.Assets.Include(s => s.Category).Include(s => s.Location).Include(s => s.AssetPersonels)
                .AsNoTracking()
                .AsQueryable();

            // Search

            //int personelID = _context.SatraUser.Include(t => t.Personel).FirstOrDefault(t => t.Username == User.Identity.Name).Personel.ID;
            query = query.Where(x => x.AssetPersonels.Any(x => x.PersonelId == this.PersonelID && x.ReturnAt == ""));

            this.Assets = query
                .OrderByDescending(x => x.Id)
                .ToList();
        }
    }
}
