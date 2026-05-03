using System.IO.Pipelines;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using tmnt_web_api_practice.DTOs;
using tmnt_web_api_practice.Exceptions;

namespace tmnt_web_api_practice.Services;

public class OrderService : IOrderService
{

    private readonly string _connectionString;

    public OrderService(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
    }

    public async Task<TurtleOrdersDto> GetOrdersAsync(int IdTurtle)
    {
        const string sql = @"
            SELECT t.Name, t.Weapon, o.IdOrder, o.OrderDate, o.Notes, p.Name as PizzaName, p.Price
            FROM Turtles t 
            LEFT JOIN Orders o on t.IdTurtle = o.IdTurtle
            LEFT JOIN OrderItems oi ON oi.IdOrder = o.IdOrder
            LEFT JOIN Pizzas p ON p.IdPizza = oi.IdPizza
            WHERE t.IdTurtle = @IdTurtle;
";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);

        command.Parameters.AddWithValue("@IdTurtle", IdTurtle);

        await connection.OpenAsync();

        await using var reader = await command.ExecuteReaderAsync();

        TurtleOrdersDto? dto = null;

        while (await reader.ReadAsync())
        {
            if (dto is null)
            {
                dto = new TurtleOrdersDto
                {
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    Weapon = reader.GetString(reader.GetOrdinal("Weapon")),
                    Orders = new List<OrderDetailsDto>()
                };
            }

            if (!reader.IsDBNull(reader.GetOrdinal("IdOrder")))
            {

                var orderId = reader.GetInt32(reader.GetOrdinal("IdOrder"));
                var order = dto.Orders.FirstOrDefault(o => o.IdOrder == orderId);

                if (order is null)
                {
                    order = new OrderDetailsDto()
                    {
                        IdOrder = orderId,
                        Notes = reader.IsDBNull(reader.GetOrdinal("Notes")) ? 
                            string.Empty : reader.GetString(reader.GetOrdinal("Notes")),
                        OrderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate")),
                        Pizzas = new List<PizzaDto>()
                    };
                    dto.Orders.Add(order);
                }

                if (!reader.IsDBNull(reader.GetOrdinal("PizzaName")))
                {
                    order.Pizzas.Add(new PizzaDto()
                    {
                        Name = reader.GetString(reader.GetOrdinal("PizzaName")),
                        Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                    });

                }
            }
        }
        
        return dto ?? throw new NotFoundException("Turtle not found");
    }

    
    public async Task<int> CreateOrdersAsync(int IdTurtle, CreateOrderDto request)
    {
        await using var connection = new SqlConnection(_connectionString);
        
        // Inserting queries that I will run after all checks
        
        const string createOrder = @"
           INSERT INTO Orders (OrderDate, Notes, IdTurtle)
           VALUES (@OrderDate,  @Notes, @IdTurtle) 
           SELECT @@IDENTITY;  
";

        const string AddOrderItem = @"
            INSERT INTO OrderItems (IdOrder, IdPizza, PriceAtOrder)
            VALUES (@IdOrder, @IdPizza, @PriceAtOrder);
";
        
        
        const string checkTurtleExists = @"
            SELECT  COUNT(*) 
            FROM Turtles
            WHERE IdTurtle = @IdTurtle;
";
        

        
        await connection.OpenAsync();

        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();
        
        await using var checkTurtlesCommand = new SqlCommand(checkTurtleExists, connection, transaction);
        checkTurtlesCommand.Parameters.AddWithValue("@IdTurtle", IdTurtle);
        
        var turtleCount = (int)(await checkTurtlesCommand.ExecuteScalarAsync() ?? 0);
        if (turtleCount == 0)
        {
            throw new NotFoundException("Turtle not found");
        }
        
        foreach (var pizza in request.Pizzas)
        {
            const string checkPizza = @"SELECT COUNT(1) FROM Pizzas WHERE IdPizza = @IdPizza;";
            await using var checkPizzaCommand = new SqlCommand(checkPizza, connection, transaction);
            
            checkPizzaCommand.Parameters.AddWithValue("@IdPizza", pizza.IdPizza);
            
            var exists = (int) (await checkPizzaCommand.ExecuteScalarAsync() ?? 0);

            if (exists == 0)
            {
                throw new NavigationException("Pizza not found");
            }
        }
        
        await using var command = new  SqlCommand(createOrder, connection, transaction);
        
        command.Parameters.AddWithValue("@OrderDate", request.OrderDate);
        command.Parameters.AddWithValue("@Notes", string.IsNullOrEmpty(request.Notes) 
            ? DBNull.Value : request.Notes);
        command.Parameters.AddWithValue("@IdTurtle", IdTurtle);
        
        var newOrderId = Convert.ToInt32(await command.ExecuteScalarAsync());
        
        
        
        command.Parameters.Clear();
        command.CommandText = AddOrderItem;
        
        foreach (var pizza in request.Pizzas)
        {
            command.Parameters.Clear();
    
            command.Parameters.AddWithValue("@IdOrder", newOrderId);
            command.Parameters.AddWithValue("@IdPizza", pizza.IdPizza);
            command.Parameters.AddWithValue("@PriceAtOrder", pizza.Price);
            
            await command.ExecuteNonQueryAsync(); 
        }
        
        await transaction.CommitAsync();
        return newOrderId;
        
    }
}