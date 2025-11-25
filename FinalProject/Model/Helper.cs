using Microsoft.Data.SqlClient;
using System.Data;

public class Helper
{
    private string conString;

    public Helper()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();
        conString = configuration.GetConnectionString("UsersDB");
    }


    public DataTable RetrieveTable(string SQLStr, string table)
    {
        SqlConnection con = new SqlConnection(conString);
        SqlCommand cmd = new SqlCommand(SQLStr, con);
        SqlDataAdapter ad = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        ad.Fill(ds, table);

        return ds.Tables[table];
    }


    public DataTable RetrieveTable(SqlCommand cmd, string table)
    {
        using (SqlConnection con = new SqlConnection(conString))
        {
            cmd.Connection = con;

            SqlDataAdapter ad = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            ad.Fill(ds, table);

            return ds.Tables[table];
        }
    }
    // -------------------------------------------


    public int Delete(int id, string table)
    {
        SqlConnection con = new SqlConnection(conString);

        string SQLStr = $"SELECT * FROM {table} WHERE Id = {id}";
        SqlCommand cmd = new SqlCommand(SQLStr, con);

        DataSet ds = new DataSet();
        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
        adapter.Fill(ds, table);

        if (ds.Tables[table].Rows.Count == 0)
        {
            return -1;
        }

        ds.Tables[table].Rows[0].Delete();
        SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
        int n = adapter.Update(ds, table);
        return n;
    }
}
