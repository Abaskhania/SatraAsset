using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using SatraAsset.Data;
using SatraAsset.Model;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Net.NetworkInformation;

namespace SatraAsset.Pages.Assets
{
    [Authorize]
    public class AddMyAssetModel : PageModel
    {
        private readonly ApplicationDBContext _context;

        public AddMyAssetModel(ApplicationDBContext context)
        {
            _context = context;
        }
        public SelectList AssetLocations { get; set; }
        [Required(ErrorMessage = "لطفا شماره اموال را وارد نمایید")]
        [Display(Name ="شماره اموال")]
        [BindProperty]
        public string AssetCode { get; set; }
        [Required(ErrorMessage = "لطفا محل خدمت را وارد نمایید")]
        [Display(Name = "محل خدمت")]
        [BindProperty]
        public int AssetLocationID { get; set; }
        [Required(ErrorMessage = "لطفا شماره اتاق را وارد نمایید")]
        [Display(Name = "شماره اتاق")]
        [BindProperty]
        public string AssetRoom { get; set; }
        public List<Asset> Assets { get; set; } = new();
        public List<MyAssetCode> MyAssetCodes { get; set; } = new();

        public int PersonelID { get; set; }
        public void OnGet()
        {
            AssetLocations = new SelectList(_context.ServiceLocations.OrderBy(s => s.Name), nameof(ServiceLocation.Id), nameof(ServiceLocation.Name));
            //this.MyAssetCodes = _context.MyAssetCodes.Include(t => t.Location).Where(a => a.Username == User.Identity.Name).ToList();

            this.PersonelID = _context.SatraUser.FirstOrDefault(t => t.Username == User.Identity!.Name)!.PersonelID!.Value;
            loadAssets();
        }
        public IActionResult OnPost()
        {
            AssetLocations = new SelectList(_context.ServiceLocations.OrderBy(s => s.Name), nameof(ServiceLocation.Id), nameof(ServiceLocation.Name));
            
            //if (_context.MyAssetCodes.Any(a => a.AssetCode == this.AssetCode && a.Username == User.Identity.Name))
            //{
            //    this.MyAssetCodes = _context.MyAssetCodes.Include(t => t.Location).Where(a => a.Username == User.Identity.Name).ToList();
            //    ModelState.AddModelError("", "شماره اموال فوق در لیست وجود دارد");
            //    return Page();
            //}
            //if (_context.MyAssetCodes.Any(a => a.AssetCode == this.AssetCode))
            //{
            //    this.MyAssetCodes = _context.MyAssetCodes.Include(t => t.Location).Where(a => a.Username == User.Identity.Name).ToList();
            //    ModelState.AddModelError("", "شماره اموال فوق تحویل  شخص دیگری می باشد  ");
            //    return Page();
            //}
            PersianCalendar pc = new PersianCalendar();
            DateTime CurrentDate = DateTime.Now;
            string CurrentDateSH = $"{pc.GetYear(CurrentDate)}/{pc.GetMonth(CurrentDate):00}/{pc.GetDayOfMonth(CurrentDate):00}";
            this.PersonelID = _context.SatraUser.FirstOrDefault(t => t.Username == User.Identity!.Name)!.PersonelID!.Value;


            Asset _asset = _context.Assets.Include(t => t.AssetProperties).ThenInclude(t => t.AssetProperty).Include(t => t.AssetPersonels).ThenInclude(t => t.Personel).FirstOrDefault(t => t.AssetCode == this.AssetCode && t.Status==AssetStatus.Active && t.IsValid==true)!;
            if (_asset==null)
            {
                //this.MyAssetCodes = _context.MyAssetCodes.Include(t => t.Location).Where(a => a.Username == User.Identity.Name).ToList();
                ModelState.AddModelError("", "شماره اموال فوق در سامانه وجود ندارد");
                loadAssets();
                return Page();
            }
            if (_asset.AssetPersonels.Any(t=>t.PersonelId==this.PersonelID && t.ReturnAt==""))
            {
               
                ModelState.AddModelError("", "شماره اموال فوق در لیست موجود می باشد  ");
                loadAssets();
                return Page();
            }
            
            _asset.AssetPersonels.Add(new AssetRecipient { PersonelId = this.PersonelID, CreateUser = User.Identity!.Name!, CreateAt = CurrentDateSH, IsVerif = true,VerifUser= User.Identity!.Name!,VerifDate= CurrentDateSH, ReturnAt = "",IsSelfDeclaration=true });
            _context.MyAssetCodes.Add(new MyAssetCode { AssetCode = this.AssetCode,AssetRoom=this.AssetRoom,LocationID=this.AssetLocationID, Username = User.Identity.Name,PersonelID=this.PersonelID,CreateAt=CurrentDateSH });
            _context.SaveChanges();          

            loadAssets();


            return Page();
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
        //public IActionResult OnGetDelete(int id)
        //{
        //    //AssetLocations = new SelectList(_context.ServiceLocations.OrderBy(s => s.Name), nameof(ServiceLocation.Id), nameof(ServiceLocation.Name));
        //    //MyAssetCode t=_context.MyAssetCodes.Find(id)!;
        //    //if (t != null)
        //    //{
        //    //    _context.MyAssetCodes.Remove(t);
        //    //    _context.SaveChanges();
        //    //}

        //    //this.MyAssetCodes = _context.MyAssetCodes.Include(t => t.Location).Where(a => a.Username == User.Identity!.Name).ToList();
        //    //return Page();

            
        //}
    }
}
