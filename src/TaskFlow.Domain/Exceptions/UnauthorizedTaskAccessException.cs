namespace TaskFlow.Domain.Exceptions;

public class UnauthorizedTaskAccessException(Guid taskId)
    : Exception($"Access to task '{taskId}' is not authorized.");
