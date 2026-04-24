namespace TaskFlow.Domain.Exceptions;

public class TaskNotFoundException(Guid taskId)
    : Exception($"Task with ID '{taskId}' was not found.");
