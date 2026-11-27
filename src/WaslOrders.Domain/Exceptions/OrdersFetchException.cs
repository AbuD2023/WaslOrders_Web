namespace WaslOrders.Domain.Exceptions;

/// <summary>
/// Domain exception raised when retrieving customer orders fails.
/// </summary>
public sealed class OrdersFetchException(string message, Exception? innerException = null)
    : Exception(message, innerException);
