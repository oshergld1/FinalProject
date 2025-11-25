using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace FinalProject.Pages.Account
{
    public class AdminModel : PageModel
    {
        public List<UserInfo> Users { get; set; } = new List<UserInfo>();
        public string Search { get; set; }

        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
            AttachDbFilename=C:\Users\osher\source\repos\FinalProject\FinalProject\App_Data\Users.mdf;
            Integrated Security=True;";

        public IActionResult OnGet(string search)
        {
            if (HttpContext.Session.GetString("Admin") != "true")
                return RedirectToPage("/Index");

            Search = search;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "SELECT Id, UserName, FirstName, LastName, Email, Phone, City FROM Users";

                if (!string.IsNullOrEmpty(search))
                    query += " WHERE UserName LIKE @s";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (!string.IsNullOrEmpty(search))
                        cmd.Parameters.AddWithValue("@s", "%" + search + "%");

                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            Users.Add(new UserInfo
                            {
                                Id = rd.GetInt32(0),
                                UserName = rd.GetString(1),
                                FirstName = rd.IsDBNull(2) ? "" : rd.GetString(2),
                                LastName = rd.IsDBNull(3) ? "" : rd.GetString(3),
                                Email = rd.IsDBNull(4) ? "" : rd.GetString(4),
                                Phone = rd.IsDBNull(5) ? "" : rd.GetString(5),
                                City = rd.IsDBNull(6) ? "" : rd.GetString(6)
                            });
                        }
                    }
                }
            }

            return Page();
        }
        public IActionResult OnPostDelete(int id)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("DELETE FROM Users WHERE Id = @Id", con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }

                string moveQuery = @"
            SELECT UserName, Password, FirstName, LastName, Email, Phone, City
            INTO Users_New
            FROM Users
            ORDER BY Id;

            TRUNCATE TABLE Users;

            INSERT INTO Users (UserName, Password, FirstName, LastName, Email, Phone, City)
            SELECT UserName, Password, FirstName, LastName, Email, Phone, City
            FROM Users_New;

            DROP TABLE Users_New;
        ";

                using (SqlCommand cmd = new SqlCommand(moveQuery, con))
                {
                    cmd.ExecuteNonQuery();
                }
            }

            return RedirectToPage();
        }

    }

    public class UserInfo
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string City { get; set; }
    }
}
