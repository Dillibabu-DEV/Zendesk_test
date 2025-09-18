using Microsoft.AspNetCore.Mvc;
//using Zendesk_Dashboard.Data;
using Zendesk_Dashboard.Models;
using Zendesk_Dashboard.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;


namespace Zendesk_Dashboard.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;
        public DashboardController(AppDbContext context )
        {
            _context = context;
        }
        public ActionResult Dashboard()
        {
            var queryResults = GetQueryResults(); // Your logic here
            ViewBag.TicketCount = queryResults.Count;

            return View(queryResults); // Or pass a composite model if needed
        }
        private List<QueryResult> GetQueryResults()
        {
            // Replace this with your actual data-fetching logic
            return new List<QueryResult>
        {
            new QueryResult { ID = 1, Status = "Open", Company_Name_Sortable = "Client A" },
            new QueryResult { ID = 2, Status = "Closed", Company_Name_Sortable = "Client B" }
        };
        }

        public IActionResult Index()
        {
            int ticketCount = _context.ZendeskInfo.Count(); 
            ViewBag.TicketCount = ticketCount;
            return View();
        }

        [HttpPost]
        public IActionResult RunQuery(string queryType)
        {
            List<QueryResult> results = new();

            switch (queryType)
            {
                case "Button1":
                    {
                        var results1 = _context.ZendeskInfo
                   .Select(z => new QueryResult
                   {
                       ID = z.ID,
                       Status = z.Status,
                       Company_Name_Sortable = z.Company_Name_Sortable
                   })
                   .Take(10)
                   .ToList();

                        return View("Index", results1);
                    }
                case "Button2":
                    {
                        var groupedResults = _context.ZendeskInfo
                            .GroupBy(z => z.Company_Name_Sortable)
                            .Select(g => new CompanyTicketCount
                            {
                                ClientName = g.Key,
                                TotalCount = g.Count()
                            })
                            .OrderBy(x => x.ClientName)
                            .ToList();

                        return View("Index", groupedResults);
                    }
                case "Button3":
                    {
                        var groupedResults1 = _context.ZendeskInfo
                            .GroupBy(z => new { z.Status, z.Company_Name_Sortable })
                            .Select(g => new StatusClientCount
                            {
                               Status = g.Key.Status,
                               ClientName = g.Key.Company_Name_Sortable,
                               Scount = g.Count()
                            })
                            .OrderBy(x => x.ClientName)
                            .ToList();
                        return View("Index", groupedResults1);
                    }
            }

            return View("Index", results);
        }
        
    }

}
