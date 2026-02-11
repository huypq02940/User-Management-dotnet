namespace UserManagement.exception;

public class CustomResourceNotFoundException : Exception
{
    public CustomResourceNotFoundException(string message) : base(message){}
}