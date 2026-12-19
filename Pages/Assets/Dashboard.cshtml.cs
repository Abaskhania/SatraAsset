using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SatraAsset.Data;

namespace SatraAsset.Pages.Assets
{
    public class DashboardModel(ApplicationDBContext context) : PageModel
    {
        private readonly ApplicationDBContext _context = context;

        public IList<CreateAssetDTO> ReportCreateUser { get; set; }
        public IList<CreateAssetDTO> ReportUserSelfDeclaration { get; set; }
        public IList<CreateAssetDTO> ReportUpdatedUser { get; set; }
        public void OnGet()
        {

            //ReportCreateUser=_context.Assets
            //    .GroupBy(t => t.CreatedUser)
            //    .Select(g => new CreateAssetDTO
            //    {
            //        username= g.Key,
            //        Count = g.Count(),

            //    }).ToList();

            ReportCreateUser = _context.Assets
                .Where(x=>x.IsValid==true)
                .Join(_context.SatraUser, x => x.CreatedUser, y => y.Username, (x, y) => new { x, y })
                .Join(_context.Personels, o => o.y.PersonelID, c => c.ID, (o, c) => new { o, c })                
                .GroupBy(t =>new { t.c.Family, t.c.Name,t.o.y.Username })                
                .Select(g => new CreateAssetDTO
                {
                    User= g.Key.Username,
                    username = g.Key.Family+ ' '+g.Key.Name,
                    Count = g.Count(),
                }).ToList();

            ReportUserSelfDeclaration = _context.MyAssetCodes
                .Join(_context.SatraUser, x => x.Username, y => y.Username, (x, y) => new { x, y })
                .Join(_context.Personels, o => o.y.PersonelID, c => c.ID, (o, c) => new { o, c })
                .GroupBy(t => new { t.c.Family, t.c.Name })
                .Select(g => new CreateAssetDTO
                {
                    username = g.Key.Family + ' ' + g.Key.Name,
                    Count = g.Count(),
                }).ToList();

            ReportUpdatedUser = _context.Assets
                .Join(_context.SatraUser, x => x.UpdatedUser, y => y.Username, (x, y) => new { x, y })
                .Join(_context.Personels, o => o.y.PersonelID, c => c.ID, (o, c) => new { o, c })
                .GroupBy(t => new { t.c.Family, t.c.Name,t.o.y.Username })
                .Select(g => new CreateAssetDTO
                {
                    username = g.Key.Family + ' ' + g.Key.Name,
                    Count = g.Count(),
                }).ToList();




        }
    }

    public class CreateAssetDTO
    {
        public string username { get; set; }
        public string User { get; set; }
        public int Count { get; set; }
    }
    
}
