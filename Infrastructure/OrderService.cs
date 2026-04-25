using System.Data;
using Npgsql;

namespace Infrastructure;

public class OrderService
{
    const string connectionstring = "Host=localhost;Database=CRUD1;Username=postgres;Password=america2025";

    public void GetOrderCountByCustomer()
    {
        using var connection = new NpgsqlConnection(connectionstring);

        connection.Open();

        var sql = @"select c.firstname ,  count(*) from orders o
                join customers c on c.id = customer_id
                group by c.firstname";

        var ds = new DataSet();
        var adapter = new NpgsqlDataAdapter(sql, connection);

        adapter.Fill(ds);

        var table = ds.Tables[0];

        foreach (DataRow row in table.Rows)
        {
            System.Console.WriteLine($"{row[0]} | {row[1]} ");
        }

    }


    public void GetCustomerWithMaxOrders()
    {
        using var connection = new NpgsqlConnection(connectionstring);

        connection.Open();

        var sql = @"select c.firstname ,  quantity from orders o
                join customers c on c.id = customer_id
                order by quantity desc
                limit 1";

        var ds = new DataSet();
        var adapter = new NpgsqlDataAdapter(sql, connection);

        adapter.Fill(ds);

        var table = ds.Tables[0];

        foreach (DataRow row in table.Rows)
        {
            System.Console.WriteLine($"{row[0]} | {row[1]} ");
        }
    }


    public void GetOrdersAboveAverageTotalPrice()
    {
        using var connection = new NpgsqlConnection(connectionstring);

        connection.Open();

        var sql = @"select c.firstname ,  quantity from orders o
                join customers c on c.id = customer_id
                order by quantity desc
                limit 1";

        var ds = new DataSet();
        var adapter = new NpgsqlDataAdapter(sql, connection);

        adapter.Fill(ds);

        var table = ds.Tables[0];

        foreach (DataRow row in table.Rows)
        {
            System.Console.WriteLine($"{row[0]} | {row[1]} ");
        }
    }


    public void GetCustomerWithMaxOrders()
    {
        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();
        var sql = @"
        SELECT c.*, COUNT(o.id) AS total_orders
        FROM customers c
        JOIN orders o ON c.id = o.customer_id
        GROUP BY c.id
        ORDER BY total_orders DESC
        LIMIT 1";

        var adapter = new NpgsqlDataAdapter(sql, connection);
        var ds = new DataSet();
        adapter.Fill(ds);



        var table = ds.Tables[0];

        foreach (DataRow row in table.Rows)
        {
            System.Console.WriteLine($"{row[0]} | {row[1]} ");
        }


    }


}
