using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using SatraAsset.Data;
using SatraAsset.Model;
using System.ComponentModel.DataAnnotations;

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
        [Required(ErrorMessage = "لطفا محل استقرار را وارد نمایید")]
        [Display(Name = "محل استقرار")]
        [BindProperty]
        public int AssetLocationID { get; set; }
        [Required(ErrorMessage = "لطفا شماره اتاق را وارد نمایید")]
        [Display(Name = "شماره اتاق")]
        [BindProperty]
        public string AssetRoom { get; set; }

        public List<MyAssetCode> MyAssetCodes { get; set; } = new();
        public void OnGet()
        {
            AssetLocations = new SelectList(_context.ServiceLocations.OrderBy(s => s.Name), nameof(ServiceLocation.Id), nameof(ServiceLocation.Name));
            this.MyAssetCodes = _context.MyAssetCodes.Include(t => t.Location).Where(a => a.Username == User.Identity.Name).ToList();
        }
        public IActionResult OnPost()
        {
            AssetLocations = new SelectList(_context.ServiceLocations.OrderBy(s => s.Name), nameof(ServiceLocation.Id), nameof(ServiceLocation.Name));
            if (!_context.Assets.Any(a=>a.AssetCode==this.AssetCode))
            {
                this.MyAssetCodes = _context.MyAssetCodes.Include(t => t.Location).Where(a => a.Username == User.Identity.Name).ToList();
                ModelState.AddModelError("","شماره اموال فوق در سامانه وجود ندارد");
                return Page();
            }
            if (_context.MyAssetCodes.Any(a => a.AssetCode == this.AssetCode && a.Username == User.Identity.Name))
            {
                this.MyAssetCodes = _context.MyAssetCodes.Include(t => t.Location).Where(a => a.Username == User.Identity.Name).ToList();
                ModelState.AddModelError("", "شماره اموال فوق در لیست وجود دارد");
                return Page();
            }
            if (_context.MyAssetCodes.Any(a => a.AssetCode == this.AssetCode))
            {
                this.MyAssetCodes = _context.MyAssetCodes.Include(t => t.Location).Where(a => a.Username == User.Identity.Name).ToList();
                ModelState.AddModelError("", "شماره اموال فوق تحویل  شخص دیگری می باشد  ");
                return Page();
            }

            _context.MyAssetCodes.Add(new MyAssetCode { AssetCode = this.AssetCode,AssetRoom=this.AssetRoom,LocationID=this.AssetLocationID, Username = User.Identity.Name });
            _context.SaveChanges();
            this.MyAssetCodes = _context.MyAssetCodes.Include(t=>t.Location).Where(a => a.Username == User.Identity.Name).ToList();
            return Page();
        }
        public IActionResult OnGetDelete(int id)
        {
            AssetLocations = new SelectList(_context.ServiceLocations.OrderBy(s => s.Name), nameof(ServiceLocation.Id), nameof(ServiceLocation.Name));
            MyAssetCode t=_context.MyAssetCodes.Find(id)!;
            if (t != null)
            {
                _context.MyAssetCodes.Remove(t);
                _context.SaveChanges();
            }

            this.MyAssetCodes = _context.MyAssetCodes.Include(t => t.Location).Where(a => a.Username == User.Identity!.Name).ToList();
            return Page();

            
        }
    }
}
