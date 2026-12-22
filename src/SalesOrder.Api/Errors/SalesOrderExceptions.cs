namespace SalesOrder.Api.Errors;

public sealed class DuplicateOrderNumberException(string message) : Exception(message)
{
}

public sealed class CustomerNotFoundException(string message) : Exception(message)
{
}

public sealed class SalesOrderNotFoundException(string message) : Exception(message)
{
}
