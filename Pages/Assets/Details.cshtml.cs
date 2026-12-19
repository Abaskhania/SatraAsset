using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SatraAsset.Data;
using SatraAsset.Model;
using System.Globalization;

namespace SatraAsset.Pages.Assets
{
    [Authorize(Roles="Admin,IT")]
    public class DetailsModel(ApplicationDBContext context) : PageModel
    {
        private readonly ApplicationDBContext _context = context;

        [BindProperty]
        public Asset? Asset { get; set; } = new();
        [BindProperty]
        public MyAssetCode? SelfDeclarationAsset { get; set; }
        [BindProperty]
        public string Pers_NCD { get; set; } = "";
        public SelectList? AssetCategories { get; set; }
        public SelectList? AssetLocations { get; set; }
        [BindProperty]
        public int? PersonelID { get; set; }
        public SelectList AssetRecipient { get; set; }
        public string Result { get; set; } = string.Empty;
        public IActionResult OnGet(int id)
        {
            
            this.Asset = _context.Assets.Include(t=>t.AssetProperties).ThenInclude(t => t.AssetProperty).Include(t=>t.Category).Include(t => t.Location).Include(t=>t.AssetPersonels).ThenInclude(t=>t.Personel).FirstOrDefault(t=>t.Id==id);
            SelfDeclarationAsset = _context.MyAssetCodes.Include(t=>t.Location).FirstOrDefault(t => t.AssetCode == this.Asset.AssetCode);

            AssetRecipient = new SelectList(_context.Personels.OrderBy(s => s.Family), nameof(Personel.ID), nameof(Personel.FullName));
            if (this.Asset is null)
            {
                return NotFound();
            }
            AssetCategories = new SelectList(_context.Categories, nameof(Category.Id), nameof(Category.Name));
            AssetLocations = new SelectList(_context.ServiceLocations.OrderBy(s => s.ParentID).ThenBy(s => s.Id), nameof(ServiceLocation.Id), nameof(ServiceLocation.Name));
            return Page();
        }
        public void OnPost()
        {
            //Personel? pers = _context.Personels.FirstOrDefault(t => t.NCD.Contains(Pers_NCD) || t.ClerkID.ToString() == Pers_NCD);
            

            
            if (PersonelID.HasValue)
            {
                PersianCalendar pc = new PersianCalendar();
                DateTime CurrentDate = DateTime.Now;
                string CurrentDateSH = $"{pc.GetYear(CurrentDate)}/{pc.GetMonth(CurrentDate):00}/{pc.GetDayOfMonth(CurrentDate):00}";
                this.Asset = _context.Assets.Include(t => t.AssetProperties).ThenInclude(t => t.AssetProperty).Include(t => t.AssetPersonels).ThenInclude(t => t.Personel).FirstOrDefault(t => t.Id == this.Asset.Id)!;


                AssetRecipient? ar = this.Asset.AssetPersonels.FirstOrDefault(t => t.ReturnAt == "" && t.IsSelfDeclaration==false);
                if (ar != null)
                    ar.ReturnAt = CurrentDateSH;
                this.Asset.AssetPersonels.Add(new AssetRecipient { PersonelId = PersonelID.Value, CreateUser = User.Identity!.Name!, CreateAt = CurrentDateSH,IsVerif=false,ReturnAt="" });
                _context.SaveChanges();
                AssetCategories = new SelectList(_context.Categories, nameof(Category.Id), nameof(Category.Name));
                AssetLocations = new SelectList(_context.ServiceLocations.OrderBy(s => s.ParentID).ThenBy(s => s.Id), nameof(ServiceLocation.Id), nameof(ServiceLocation.Name));
                AssetRecipient = new SelectList(_context.Personels.OrderBy(s => s.Family), nameof(Personel.ID), nameof(Personel.FullName));
                SelfDeclarationAsset = _context.MyAssetCodes.Include(t => t.Location).FirstOrDefault(t => t.AssetCode == this.Asset.AssetCode);
            }
            else
            {
                this.Result = "فردی با این مشخصات یافت نشد.";
            }
        }

    }
}
