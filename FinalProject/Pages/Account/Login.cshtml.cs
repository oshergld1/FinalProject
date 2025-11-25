using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FinalProject.Pages.Users
{
    public class LoginModel : PageModel
    {
        public string msg { get; set; } = string.Empty;

        [BindProperty]
        public string Username { get; set; } = "";

        [BindProperty]
        public string password { get; set; } = "";

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (Username == "Gilad" && password == "1968")
            {
                HttpContext.Session.SetString("Login", Username);
                HttpContext.Session.SetString("Admin", "true");
                return RedirectToPage("/Index");
            }

            Helper helper = new Helper();

            string SQLStr = "SELECT * FROM Users WHERE UserName = @u AND Password = @p";
            SqlCommand cmd = new SqlCommand(SQLStr);
            cmd.Parameters.AddWithValue("@u", Username.Trim());
            cmd.Parameters.AddWithValue("@p", password.Trim());

            DataTable dt = helper.RetrieveTable(cmd, "Users");

            if (dt.Rows.Count > 0)
            {
                HttpContext.Session.SetString("Login", Username);
                HttpContext.Session.SetString("Admin", "false");
                return RedirectToPage("/Index");
            }

            msg = "Wrong username or password.";
            return Page();
        }

    }
}
