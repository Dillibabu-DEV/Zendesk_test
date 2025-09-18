namespace Zendesk_Dashboard.Models
{
    public class CompanyTicketCount
    {
        public string ClientName { get; set; }
        public int TotalCount { get; set; }
    }
    public class QueryResult
    {
        public int ID { get; set; }
        public string Status { get; set; }
        public string Company_Name_Sortable { get; set; }

    }
    public class StatusClientCount
    {
        public string Status { get; set; }
        public string ClientName { get; set; }
        public int Scount { get; set; }
    }
    public class DashboardViewModel
    {
        public List<QueryResult> QueryResults { get; set; }
        public List<CompanyTicketCount> GroupedResults { get; set; }
        public List<StatusClientCount> StatusClientResults { get; set; }
        public int TicketCount { get; set; }
    }

}
