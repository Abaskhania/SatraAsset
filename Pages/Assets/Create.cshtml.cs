using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SatraAsset.Data;
using SatraAsset.Model;
using System.Globalization;

namespace SatraAsset.Pages.Assets
{
    [Authorize(Roles = "Admin,IT")]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDBContext _context;

        public CreateModel(ApplicationDBContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Asset Asset { get; set; } = new();

        [BindProperty]
        public Dictionary<int, string?> PropertyValues { get; set; } = new();
        [BindProperty]
        public int? PesonelID { get; set; } 

        public SelectList AssetCategories { get; set; }
        public SelectList AssetLocations { get; set; }
        public SelectList AssetRecipient { get; set; }
        public void OnGet()
        {
            PersianCalendar pc = new PersianCalendar();
            DateTime CurrentDate = DateTime.Now;
            Asset.PurchaseAt =EnglishDigitsToPersian( $"{pc.GetYear(CurrentDate)}/{pc.GetMonth(CurrentDate):00}/{pc.GetDayOfMonth(CurrentDate):00}");
            AssetCategories = new SelectList(_context.Categories.OrderBy(t=>t.Name), nameof(Category.Id), nameof(Category.Name));
            AssetLocations = new SelectList(_context.ServiceLocations.OrderBy(s=>s.ParentID).ThenBy(s=>s.Id), nameof(ServiceLocation.Id), nameof(ServiceLocation.Name));
            AssetRecipient = new SelectList(_context.Personels.OrderBy(s => s.Family), nameof(Personel.ID), nameof(Personel.FullName));
        }

        public async Task<IActionResult> OnGetPropertiesAsync(int categoryid)
        {
            IList<AssetProperty> props= _context.AssetProperties.Where(t => t.CategoryId == categoryid).OrderBy(t=>t.SortOrder).ToList();
            return Partial("_PartialAssetProperty", props);
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if(!ModelState.IsValid)
            {
                AssetCategories = new SelectList(_context.Categories, nameof(Category.Id), nameof(Category.Name),Asset.CategoryID);
                AssetLocations = new SelectList(_context.ServiceLocations.OrderBy(s => s.ParentID).ThenBy(s => s.Id), nameof(ServiceLocation.Id), nameof(ServiceLocation.Name),Asset.LocationID);
                AssetRecipient = new SelectList(_context.Personels.OrderBy(s => s.Family), nameof(Personel.ID), nameof(Personel.FullName), PesonelID);
                return Page();
            }
            if (_context.Assets.Any(a => a.AssetCode == Asset.AssetCode & a.Status==AssetStatus.Active & a.IsValid==true))
            {
                AssetCategories = new SelectList(_context.Categories, nameof(Category.Id), nameof(Category.Name), Asset.CategoryID);
                AssetLocations = new SelectList(_context.ServiceLocations.OrderBy(s => s.ParentID).ThenBy(s => s.Id), nameof(ServiceLocation.Id), nameof(ServiceLocation.Name), Asset.LocationID);
                AssetRecipient = new SelectList(_context.Personels.OrderBy(s => s.Family), nameof(Personel.ID), nameof(Personel.FullName), PesonelID);
                ModelState.AddModelError("","شماره اموال تکراری است");
                return Page();
            }
            PersianCalendar pc = new PersianCalendar();
            DateTime CurrentDate = DateTime.Now;
            string CurrentDateSH = $"{pc.GetYear(CurrentDate)}/{pc.GetMonth(CurrentDate):00}/{pc.GetDayOfMonth(CurrentDate):00}";


            Asset.CreatedAt = $"{pc.GetYear(CurrentDate)}/{pc.GetMonth(CurrentDate):00}/{pc.GetDayOfMonth(CurrentDate):00}" + $" {pc.GetHour(CurrentDate):00}:{pc.GetMinute(CurrentDate):00}"; ;
            Asset.CreatedUser = User.Identity.Name;
            if(!String.IsNullOrEmpty(Asset.PurchaseAt))
                Asset.PurchaseAt =  PersianDigitsToEnglish(Asset.PurchaseAt);
            if (!String.IsNullOrEmpty(Asset.WarrantyExpiryAt))
                Asset.WarrantyExpiryAt = PersianDigitsToEnglish(Asset.WarrantyExpiryAt);

            if(PesonelID.HasValue)
            {
                this.Asset.AssetPersonels.Add(new AssetRecipient { PersonelId = PesonelID.Value, CreateUser = User.Identity!.Name!, CreateAt = CurrentDateSH, IsVerif = false,ReturnAt="" });
            }
            _context.Assets.Add(Asset);
            await _context.SaveChangesAsync();
            foreach (var item in PropertyValues)
            {
                if(item.Value!=null)
                    Asset.AssetProperties.Add(new AssetPropertyValue{AssetPropertyId=item.Key,Value= PersianDigitsToEnglish(item.Value) });
            }
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
        //public async Task<IActionResult> OnPostRecipientAsync()
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        AssetCategories = new SelectList(_context.Categories, nameof(Category.Id), nameof(Category.Name), Asset.CategoryID);
        //        AssetLocations = new SelectList(_context.ServiceLocations.OrderBy(s => s.ParentID).ThenBy(s => s.Id), nameof(ServiceLocation.Id), nameof(ServiceLocation.Name), Asset.LocationID);
        //        AssetRecipient = new SelectList(_context.Personels.OrderBy(s => s.Family), nameof(Personel.ID), nameof(Personel.FullName), PesonelID);
        //        return Page();
        //    }
        //    if (_context.Assets.Any(a => a.AssetCode == Asset.AssetCode & a.Status == AssetStatus.Active & a.IsValid == true))
        //    {
        //        AssetCategories = new SelectList(_context.Categories, nameof(Category.Id), nameof(Category.Name), Asset.CategoryID);
        //        AssetLocations = new SelectList(_context.ServiceLocations.OrderBy(s => s.ParentID).ThenBy(s => s.Id), nameof(ServiceLocation.Id), nameof(ServiceLocation.Name), Asset.LocationID);
        //        AssetRecipient = new SelectList(_context.Personels.OrderBy(s => s.Family), nameof(Personel.ID), nameof(Personel.FullName), PesonelID);
        //        ModelState.AddModelError("", "شماره اموال تکراری است");
        //        return Page();
        //    }
        //    PersianCalendar pc = new PersianCalendar();
        //    DateTime CurrentDate = DateTime.Now;
        //    Asset.CreatedAt = $"{pc.GetYear(CurrentDate)}/{pc.GetMonth(CurrentDate):00}/{pc.GetDayOfMonth(CurrentDate):00}" + $" {pc.GetHour(CurrentDate):00}:{pc.GetMinute(CurrentDate):00}";
        //    Asset.CreatedUser = User.Identity.Name;
        //    if (!String.IsNullOrEmpty(Asset.PurchaseAt))
        //        Asset.PurchaseAt = PersianDigitsToEnglish(Asset.PurchaseAt);
        //    if (!String.IsNullOrEmpty(Asset.WarrantyExpiryAt))
        //        Asset.WarrantyExpiryAt = PersianDigitsToEnglish(Asset.WarrantyExpiryAt);


        //    _context.Assets.Add(Asset);
        //    await _context.SaveChangesAsync();
        //    foreach (var item in PropertyValues)
        //    {
        //        if (item.Value != null)
        //            Asset.AssetProperties.Add(new AssetPropertyValue { AssetPropertyId = item.Key, Value = PersianDigitsToEnglish(item.Value) });
        //    }
        //    await _context.SaveChangesAsync();

        //    return RedirectToPage("./Details",new {id=Asset.Id });
        //}
        private static string PersianDigitsToEnglish(string input)
        {
            
            return input
                .Replace('۰', '0')
                .Replace('۱', '1')
                .Replace('۲', '2')
                .Replace('۳', '3')
                .Replace('۴', '4')
                .Replace('۵', '5')
                .Replace('۶', '6')
                .Replace('۷', '7')
                .Replace('۸', '8')
                .Replace('۹', '9');
        }
        private static string EnglishDigitsToPersian(string input)
        {
            return input
                .Replace('0','۰' )
                .Replace('1','۱' )
                .Replace('2','۲' )
                .Replace('3','۳' )
                .Replace('4','۴' )
                .Replace('5','۵' )
                .Replace('6','۶' )
                .Replace('7','۷' )
                .Replace('8','۸' )
                .Replace('9','۹' );
        }
    }
}
