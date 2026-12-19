using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SatraAsset.Data;
using SatraAsset.Model;
using System.ComponentModel.DataAnnotations;


namespace SatraAsset.Pages.Assets
{
    [Authorize(Roles ="Admin")]
    public class AssetsByUserModel : PageModel
    {
        private readonly ApplicationDBContext _context;

        public AssetsByUserModel(ApplicationDBContext context)
        {
            _context = context;
        }
        public int pageSize { get; set; } = 10;
        public int totalcount { get; set; }
        public int currentPage { get; set; }
        public int TotalPages { get; set; }
        public List<Asset> Assets { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? Search { get; set; }
        [BindProperty(SupportsGet = true)]
        [Display(Name = "محل خدمت")]
        public int? LocationID { get; set; }
        [BindProperty(SupportsGet = true)]
        [Display(Name = "دسته بندی")]
        public int? CategoryID { get; set; }
        public SelectList AssetCategories { get; set; }
        public SelectList AssetLocations { get; set; }

        [BindProperty(SupportsGet = true)]
        public AssetStatus? Status { get; set; } = AssetStatus.Active;


        public async Task OnGetAsync(string user)
        {
            



            var query = _context.Assets
                .Include(s => s.Category)
                .Include(s => s.Location)
                .Include(s => s.AssetPersonels)
                //.Where(s => s.IsValid == true)
                .AsNoTracking()
                .AsQueryable();

           
            
                query = query.Where(x =>
                   x.CreatedUser==user
                     );

            


            
            Assets = await query
                .OrderByDescending(x => x.Id)
               
                .ToListAsync();


        }
        
    }
}
