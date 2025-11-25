using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FinalProject.Model;
using System.Data;

namespace FinalProject.Pages.Users
{
    public class IndexModel : PageModel
    {
        public DataTable dt { get; set; }
        [BindProperty]
        public string filter { get; set; } = string.Empty;
        [BindProperty]
        public string column { get; set; } = string.Empty;
        [BindProperty]
        public string Order { get; set; } = string.Empty;
        [BindProperty]
        public int Id { get; set; }
        public IActionResult OnGet()
        {
            Helper helper = new Helper();
            string SQL = "SELECT * FROM Users";
            dt = helper.RetrieveTable(SQL, "Users");
            return Page();
        }

        public IActionResult OnPostFilter()
        {
            Helper helper = new Helper();
            string SQL;
            if (filter == string.Empty)
            {
                SQL = "SELECT * FROM Users";
            }
            else
            {
                SQL = $"SELECT * FROM Users WHERE FirstName LIKE '%{filter}%' OR LastName Like '%{filter}%'";
            }
            dt = helper.RetrieveTable(SQL, "Users");
            return Page();
        }
        public IActionResult OnPostSort()
        {
            Helper helper = new Helper();
            string SQL = $"SELECT * FROM Users ORDER BY {column} {Order}";
            dt = helper.RetrieveTable(SQL, "Users");
            return Page();
        }

        public IActionResult OnPostDelete()
        {
            Helper helper = new Helper();
            helper.Delete(Id, "Users");
            string SQL = "SELECT * FROM Users";
            dt = helper.RetrieveTable(SQL, "Users");
            return Page();
        }
    }
}
