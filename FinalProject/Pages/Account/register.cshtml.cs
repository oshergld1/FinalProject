using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;
using Microsoft.Data.SqlClient;

namespace FinalProject.Pages.Users
{
    public class registerModel : PageModel
    {
        [BindProperty]
        public string userName { get; set; }

        [BindProperty]
        public string firstName { get; set; }

        [BindProperty]
        public string lastName { get; set; }

        [BindProperty]
        public string password { get; set; }

        [BindProperty]
        public string email { get; set; }

        [BindProperty]
        public string phone { get; set; }

        [BindProperty]
        public string city { get; set; }

        public string msg { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            Helper helper = new Helper();

            string SQLStr = "SELECT * FROM Users WHERE UserName = @UserName AND Password = @Password";

            SqlCommand cmd = new SqlCommand(SQLStr);
            cmd.Parameters.AddWithValue("@UserName", userName);
            cmd.Parameters.AddWithValue("@Password", password);

            DataTable dt = helper.RetrieveTable(cmd, "Users");

            if (dt.Rows.Count > 0)
            {
                msg = "Username already exists!";
                return Page();
            }

            string insertSQL = @"INSERT INTO Users (UserName, Password, FirstName, LastName, Email, Phone, City) 
                         VALUES (@UserName, @Password, @FirstName, @LastName, @Email, @Phone, @City)";

            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            string conString = configuration.GetConnectionString("UsersDB");

            SqlConnection con = new SqlConnection(conString);
            SqlCommand insertCmd = new SqlCommand(insertSQL, con);

            insertCmd.Parameters.AddWithValue("@UserName", userName);
            insertCmd.Parameters.AddWithValue("@Password", password);
            insertCmd.Parameters.AddWithValue("@FirstName", firstName);
            insertCmd.Parameters.AddWithValue("@LastName", lastName);
            insertCmd.Parameters.AddWithValue("@Email", email);
            insertCmd.Parameters.AddWithValue("@Phone", phone);
            insertCmd.Parameters.AddWithValue("@City", city);

            try
            {
                con.Open();
                insertCmd.ExecuteNonQuery();
                con.Close();

                return RedirectToPage("/Account/Login");
            }
            catch (Exception ex)
            {
                msg = "Error: " + ex.Message;
                return Page();
            }
        }

    }
}