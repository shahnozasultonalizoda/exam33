using System.Data;
using Npgsql;

namespace Infrastructure;

public class ProductService
{
    const string connectionstring = "Host=localhost;Database=CRUD1;Username=postgres;Password=america2025";

    public void  GetProductsByCategory(string category)
    {
        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();

        var sql = @"select * from products
                where category = @category";
        

        var ds = new DataSet();

        var adapter = new NpgsqlDataAdapter(sql , connection);
            adapter.SelectCommand!.Parameters.AddWithValue("@category", category);

        adapter.Fill(ds);

        var table = ds.Tables[0];

        foreach (DataRow row in table.Rows)
        {
            System.Console.WriteLine($"{row[0]} | {row[1]} | {row[2]} | {row[3]} | {row[4]} | {row[5]} | {row[6]} ");
        }
    }


    public void GetUniqueManufacturers()
    {
        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();

        var sql = @"select distinct manufacturer from products";

        var ds = new DataSet();

        var adapter = new NpgsqlDataAdapter(sql , connection);

        adapter.Fill(ds);

        var table = ds.Tables[0];

        foreach (DataRow row in table.Rows)
        {
            System.Console.WriteLine($"{row[0]}");
        }
    }




}
