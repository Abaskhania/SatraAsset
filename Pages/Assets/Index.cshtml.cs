using ClosedXML.Excel;
using DocumentFormat.OpenXml.InkML;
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
    [Authorize(Roles = "Admin,IT")]
    public class IndexModel : PageModel
    {

        private readonly ApplicationDBContext _context;

        public IndexModel(ApplicationDBContext context)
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


        public async Task OnGetAsync(int pagenumber = 1)
        {
            AssetCategories = new SelectList(_context.Categories.OrderBy(t => t.Name), nameof(Category.Id), nameof(Category.Name),CategoryID);
            AssetLocations = new SelectList(_context.ServiceLocations.OrderBy(s => s.Name), nameof(ServiceLocation.Id), nameof(ServiceLocation.Name),LocationID);
            
            

            
            var query = _context.Assets
                .Include(s=>s.Category)
                .Include(s=>s.Location) 
                //.Include(s=>s.AssetPersonels)
                .Where(s=>s.IsValid==true)
                .AsNoTracking()
                .AsQueryable();

            // Search
            if (!string.IsNullOrWhiteSpace(Search))
            {
                Search = Search.Trim();
                
                query = query.Where(x =>
                    x.Name.Contains(Search) ||
                    x.AssetCode.Contains(Search) ||
                    (x.SerialNumber != null &&
                     x.SerialNumber.Contains(Search)) ||
                     x.AssetProperties.Any(t=>t.Value.Contains(Search))||
                     x.AssetPersonels.Any(t=>t.ReturnAt=="" && (t.Personel.ClerkID.ToString()== Search ||t.Personel.NCD== Search || t.Personel.Family.Contains(Search))) 
                     
                     );
                
            }

            //query = query.Where(t => t.AssetProperties.Any(x => x.Value.Contains(Search)));
            // Status filter
            if (Status.HasValue)
            {
                query = query.Where(x => x.Status == Status.Value);
            }

            if (LocationID.HasValue)
            {
                query = query.Where(x => x.LocationID == LocationID.Value);
            }
            if (CategoryID.HasValue)
            {
                query = query.Where(x => x.CategoryID == CategoryID.Value);
            }
            currentPage = pagenumber;
            totalcount = await query.CountAsync();
            TotalPages = (int)Math.Ceiling(totalcount / (double)pageSize);
            Assets = await query
                .OrderByDescending(x => x.Id)
                .Skip((pagenumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            /*Asset t = _context.Assets.Include(s=>s.AssetPersonels).ThenInclude(x => x.Personel).FirstOrDefault();
            AssetRecipient a = new AssetRecipient();
            a.AssetId = t.Id;
            a.PersonelId = 1;
            a.CreateAt = "1405/12/03";
            a.CreateUser = "Ali";
            t.AssetPersonels.Add(a);
            await _context.SaveChangesAsync();*/
        }
        public async Task OnPostAsync(int pagenumber = 1)
        {
            pagenumber = 1;
            AssetCategories = new SelectList(_context.Categories.OrderBy(t => t.Name), nameof(Category.Id), nameof(Category.Name),CategoryID);
            AssetLocations = new SelectList(_context.ServiceLocations.OrderBy(s => s.Name), nameof(ServiceLocation.Id), nameof(ServiceLocation.Name),LocationID);

            var query = _context.Assets
                .Include(s => s.Category)
                .Include(s => s.Location)
                //.Include(s => s.AssetPersonels)
                .Where(s => s.IsValid == true)
                .AsNoTracking()
                .AsQueryable();

            // Search
            if (!string.IsNullOrWhiteSpace(Search))
            {
                
                Search = Search.Trim();

                query = query.Where(x =>
                    x.Name.Contains(Search) ||
                    x.AssetCode.Contains(Search) ||
                    (x.SerialNumber != null &&
                     x.SerialNumber.Contains(Search)) ||
                     x.AssetProperties.Any(t => t.Value.Contains(Search)) ||
                     x.AssetPersonels.Any(t => t.ReturnAt == "" && (t.Personel.ClerkID.ToString() == Search || t.Personel.NCD == Search || t.Personel.Family.Contains(Search)))
                     );
            }

            //query = query.Where(t => t.AssetProperties.Any(x => x.Value.Contains(Search)));
            // Status filter
            if (Status.HasValue)
            {
                query = query.Where(x => x.Status == Status.Value);
            }
            if (LocationID.HasValue)
            {
                query = query.Where(x => x.LocationID == LocationID.Value);
            }
            if (CategoryID.HasValue)
            {
                query = query.Where(x => x.CategoryID == CategoryID.Value);
            }
            currentPage = pagenumber;
            totalcount = await query.CountAsync();
            TotalPages = (int)Math.Ceiling(totalcount / (double)pageSize);
            Assets = await query
                .OrderByDescending(x => x.Id)
                .Skip((pagenumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            /*Asset t = _context.Assets.Include(s=>s.AssetPersonels).ThenInclude(x => x.Personel).FirstOrDefault();
            AssetRecipient a = new AssetRecipient();
            a.AssetId = t.Id;
            a.PersonelId = 1;
            a.CreateAt = "1405/12/03";
            a.CreateUser = "Ali";
            t.AssetPersonels.Add(a);
            await _context.SaveChangesAsync();*/
        }
        public async  Task<IActionResult> OnPostExcellAsync(int pagenumber = 1)
        {
            AssetCategories = new SelectList(_context.Categories.OrderBy(t => t.Name), nameof(Category.Id), nameof(Category.Name),CategoryID);
            AssetLocations = new SelectList(_context.ServiceLocations.OrderBy(s => s.Name), nameof(ServiceLocation.Id), nameof(ServiceLocation.Name),LocationID);

            var query = _context.Assets
                .Include(s => s.Category)
                .Include(s => s.Location)
                .Include(s => s.AssetPersonels)
                .Where(s => s.IsValid == true)
                .AsNoTracking()
                .AsQueryable();

            // Search
            if (!string.IsNullOrWhiteSpace(Search))
            {
                Search = Search.Trim();

                query = query.Where(x =>
                    x.Name.Contains(Search) ||
                    x.AssetCode.Contains(Search) ||
                    (x.SerialNumber != null &&
                     x.SerialNumber.Contains(Search)) ||
                     x.AssetProperties.Any(t => t.Value.Contains(Search)) ||
                     x.AssetPersonels.Any(t => t.ReturnAt == "" && (t.Personel.ClerkID.ToString() == Search || t.Personel.NCD == Search || t.Personel.Family.Contains(Search)))
                     );
            }

            //query = query.Where(t => t.AssetProperties.Any(x => x.Value.Contains(Search)));
            // Status filter
            if (Status.HasValue)
            {
                query = query.Where(x => x.Status == Status.Value);
            }
            if (LocationID.HasValue)
            {
                query = query.Where(x => x.LocationID == LocationID.Value);
            }
            if (CategoryID.HasValue)
            {
                query = query.Where(x => x.CategoryID == CategoryID.Value);
            }
            currentPage = pagenumber;
            totalcount = await query.CountAsync();
            TotalPages = (int)Math.Ceiling(totalcount / (double)pageSize);
            Assets = await query
                .OrderByDescending(x => x.Id)
                //.Skip((pagenumber - 1) * pageSize)
                //.Take(pageSize)
                .ToListAsync();
            using var workbook = new XLWorkbook();

            var worksheet = workbook.Worksheets.Add("ReportResult");

            // Header
            worksheet.Cell(1, 1).Value = "کد اموال";
            worksheet.Cell(1, 2).Value = "نام اموال";
            worksheet.Cell(1, 3).Value = "دسته بندی";
            worksheet.Cell(1, 4).Value = "محل خدمت";
            worksheet.Cell(1, 5).Value = "شماره سریال";


            // Data
            for (int i = 0; i < Assets.Count; i++)
            {
                worksheet.Cell(i + 2, 1).Value = Assets[i].AssetCode;
                worksheet.Cell(i + 2, 2).Value = Assets[i].Name;
                worksheet.Cell(i + 2, 3).Value = Assets[i].Category.Name;
                worksheet.Cell(i + 2, 4).Value = Assets[i].Location.Name;
                worksheet.Cell(i + 2, 5).Value = Assets[i].SerialNumber;

            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "ReportResult.xlsx"
            );
            /*Asset t = _context.Assets.Include(s=>s.AssetPersonels).ThenInclude(x => x.Personel).FirstOrDefault();
            AssetRecipient a = new AssetRecipient();
            a.AssetId = t.Id;
            a.PersonelId = 1;
            a.CreateAt = "1405/12/03";
            a.CreateUser = "Ali";
            t.AssetPersonels.Add(a);
            await _context.SaveChangesAsync();*/
        }
    }
}
