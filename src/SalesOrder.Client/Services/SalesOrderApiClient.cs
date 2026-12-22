using System.Net.Http.Json;
using System.Text.Json;
using SalesOrder.Contracts.Models;

namespace SalesOrder.Client.Services;

public sealed class SalesOrderApiClient(HttpClient httpClient)
{
    public async Task<IReadOnlyList<SalesOrderDto>> GetOrdersAsync(
        string? search,
        DateOnly? orderDate,
        CancellationToken cancellationToken = default)
    {
        var query = new List<string>();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query.Add($"search={Uri.EscapeDataString(search.Trim())}");
        }

        if (orderDate.HasValue)
        {
            query.Add($"orderDate={orderDate.Value:yyyy-MM-dd}");
        }

        var path = "api/sales-orders" + (query.Count == 0 ? string.Empty : $"?{string.Join("&", query)}");
        using var response = await httpClient.GetAsync(path, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<List<SalesOrderDto>>(cancellationToken: cancellationToken)
            ?? [];
    }

    public async Task<IReadOnlyList<CustomerDto>> GetCustomersAsync(CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync("api/customers", cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<List<CustomerDto>>(cancellationToken: cancellationToken)
            ?? [];
    }

    public async Task<SalesOrderDto> CreateOrderAsync(
        UpsertSalesOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync("api/sales-orders", request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<SalesOrderDto>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("The API created the order but returned an empty response.");
    }

    public async Task UpdateOrderAsync(
        long id,
        UpsertSalesOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PutAsJsonAsync($"api/sales-orders/{id}", request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task DeleteOrderAsync(long id, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.DeleteAsync($"api/sales-orders/{id}", cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    private static async Task EnsureSuccessAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        var message = ExtractProblemMessage(body);
        throw new HttpRequestException(
            string.IsNullOrWhiteSpace(message)
                ? $"The API request failed with HTTP {(int)response.StatusCode} ({response.StatusCode})."
                : message,
            inner: null,
            statusCode: response.StatusCode);
    }

    private static string? ExtractProblemMessage(string body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            if (root.TryGetProperty("detail", out var detail) && detail.ValueKind == JsonValueKind.String)
            {
                return detail.GetString();
            }

            if (root.TryGetProperty("title", out var title) && title.ValueKind == JsonValueKind.String)
            {
                return title.GetString();
            }
        }
        catch (JsonException)
        {
            return body;
        }

        return body;
    }
}
