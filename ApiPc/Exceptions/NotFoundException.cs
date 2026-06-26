namespace ApiPc.Exceptions;

public class NotFoundException(string error) : Exception(error)
{
}