using System.ComponentModel.DataAnnotations;
using System.Data;
using Microsoft.Data.SqlClient;
using SalesOrder.Api.Errors;
using SalesOrder.Contracts.Models;

namespace SalesOrder.Api.Data;

public sealed class SqlSalesOrderRepository : ISalesOrderRepository
{
    private const string ProcedureName = "dbo.usp_SalesOrder";
    private readonly string _connectionString;
    private readonly ILogger<SqlSalesOrderRepository> _logger;

    public SqlSalesOrderRepository(
        IConfiguration configuration,
        ILogger<SqlSalesOrderRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is missing. Configure ConnectionStrings__DefaultConnection.");
        _logger = logger;
    }

    public async Task<IReadOnlyList<SalesOrderDto>> GetAllAsync(
        string? search,
        DateOnly? orderDate,
        CancellationToken cancellationToken)
    {
        var orders = new List<SalesOrderDto>();

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = CreateProcedureCommand(connection, "LIST");
        command.Parameters.Add("@P_SEARCH", SqlDbType.NVarChar, 100).Value =
            string.IsNullOrWhiteSpace(search) ? DBNull.Value : search.Trim();
        command.Parameters.Add("@P_ORDER_DATE", SqlDbType.Date).Value =
            orderDate.HasValue ? orderDate.Value.ToDateTime(TimeOnly.MinValue) : DBNull.Value;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var idOrdinal = reader.GetOrdinal("SO_ORDER_ID");
        var orderNoOrdinal = reader.GetOrdinal("ORDER_NO");
        var dateOrdinal = reader.GetOrdinal("ORDER_DATE");
        var customerIdOrdinal = reader.GetOrdinal("COM_CUSTOMER_ID");
        var customerNameOrdinal = reader.GetOrdinal("CUSTOMER_NAME");

        while (await reader.ReadAsync(cancellationToken))
        {
            orders.Add(new SalesOrderDto(
                reader.GetInt64(idOrdinal),
                reader.GetString(orderNoOrdinal),
                DateOnly.FromDateTime(reader.GetDateTime(dateOrdinal)),
                reader.GetInt32(customerIdOrdinal),
                reader.IsDBNull(customerNameOrdinal) ? string.Empty : reader.GetString(customerNameOrdinal)));
        }

        return orders;
    }

    public async Task<SalesOrderDto?> GetByIdAsync(long id, CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = CreateProcedureCommand(connection, "GET");
        command.Parameters.Add("@P_SO_ORDER_ID", SqlDbType.BigInt).Value = id;

        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new SalesOrderDto(
            reader.GetInt64(reader.GetOrdinal("SO_ORDER_ID")),
            reader.GetString(reader.GetOrdinal("ORDER_NO")),
            DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("ORDER_DATE"))),
            reader.GetInt32(reader.GetOrdinal("COM_CUSTOMER_ID")),
            reader.IsDBNull(reader.GetOrdinal("CUSTOMER_NAME"))
                ? string.Empty
                : reader.GetString(reader.GetOrdinal("CUSTOMER_NAME")));
    }

    public async Task<IReadOnlyList<CustomerDto>> GetCustomersAsync(CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT COM_CUSTOMER_ID, CUSTOMER_NAME
            FROM dbo.COM_CUSTOMER
            ORDER BY CUSTOMER_NAME, COM_CUSTOMER_ID;
            """;

        var customers = new List<CustomerDto>();
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var nameOrdinal = reader.GetOrdinal("CUSTOMER_NAME");
            customers.Add(new CustomerDto(
                reader.GetInt32(reader.GetOrdinal("COM_CUSTOMER_ID")),
                reader.IsDBNull(nameOrdinal) ? string.Empty : reader.GetString(nameOrdinal)));
        }

        return customers;
    }

    public Task<long> CreateAsync(UpsertSalesOrderRequest request, CancellationToken cancellationToken) =>
        ExecuteMutationAsync("INSERT", null, request, cancellationToken);

    public async Task UpdateAsync(long id, UpsertSalesOrderRequest request, CancellationToken cancellationToken)
    {
        await ExecuteMutationAsync("UPDATE", id, request, cancellationToken);
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken)
    {
        await ExecuteMutationAsync("DELETE", id, null, cancellationToken);
    }

    private async Task<long> ExecuteMutationAsync(
        string action,
        long? id,
        UpsertSalesOrderRequest? request,
        CancellationToken cancellationToken)
    {
        if (request is not null &&
            (string.IsNullOrWhiteSpace(request.OrderNo) || request.OrderDate is null || request.CustomerId <= 0))
        {
            throw new ValidationException("A valid order number, order date, and customer are required.");
        }

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = CreateProcedureCommand(connection, action);
        command.Parameters.Add("@P_SO_ORDER_ID", SqlDbType.BigInt).Value = id.HasValue ? id.Value : DBNull.Value;
        command.Parameters.Add("@P_ORDER_NO", SqlDbType.VarChar, 20).Value =
            request is null ? DBNull.Value : request.OrderNo.Trim();
        command.Parameters.Add("@P_ORDER_DATE", SqlDbType.Date).Value =
            request is null ? DBNull.Value : request.OrderDate!.Value.ToDateTime(TimeOnly.MinValue);
        command.Parameters.Add("@P_CUSTOMER_ID", SqlDbType.Int).Value =
            request is null ? DBNull.Value : request.CustomerId;

        var resultId = command.Parameters.Add("@P_RESULT_ID", SqlDbType.BigInt);
        resultId.Direction = ParameterDirection.Output;

        try
        {
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
        catch (SqlException exception) when (exception.Number is 51001 or 2601 or 2627)
        {
            throw new DuplicateOrderNumberException("An order with this order number already exists.");
        }
        catch (SqlException exception) when (exception.Number == 51002)
        {
            throw new CustomerNotFoundException("The selected customer does not exist.");
        }
        catch (SqlException exception) when (exception.Number == 51003)
        {
            throw new SalesOrderNotFoundException("The requested sales order does not exist.");
        }
        catch (SqlException exception) when (exception.Number is 51005 or 51006)
        {
            throw new ValidationException("A valid order number and order date are required.", exception);
        }
        catch (SqlException exception)
        {
            _logger.LogError(exception, "SQL Server error while executing sales-order action {Action}", action);
            throw;
        }

        if (resultId.Value is not long value)
        {
            throw new InvalidOperationException($"The stored procedure did not return a result ID for action '{action}'.");
        }

        return value;
    }

    private static SqlCommand CreateProcedureCommand(SqlConnection connection, string action)
    {
        var command = new SqlCommand(ProcedureName, connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@P_ACTION", SqlDbType.VarChar, 10).Value = action;
        return command;
    }
}
