using System.Data;
using ArtFest.Domain.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ArtFest.Infrastructure.Repositories;

public class ItemRepository
{
    private readonly string _connectionString;

    public ItemRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
    }

    public void CreateItem(string itemName, string itemType)
    {
        using SqlConnection conn = new SqlConnection(_connectionString);
        using SqlCommand cmd = new SqlCommand("sp_ArtFestOperations", conn);

        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@Action", "CreateItem");
        cmd.Parameters.AddWithValue("@ItemName", itemName);
        cmd.Parameters.AddWithValue("@ItemType", itemType);

        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public async Task<List<Item>> GetItems()
    {
        using var connection = new SqlConnection(_connectionString);

        var result = await connection.QueryAsync<Item>(
            "sp_ArtFestOperations",
            new { Action = "GetItems" },
            commandType: CommandType.StoredProcedure);

        return result.ToList();
    }

}
