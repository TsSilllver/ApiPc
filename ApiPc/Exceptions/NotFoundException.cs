namespace ApiPc.Exceptions;

/// <summary>
/// Исключение, выбрасываемое при отсутствии сущности
/// </summary>
public class NotFoundException(string message) : Exception(message)
{
}