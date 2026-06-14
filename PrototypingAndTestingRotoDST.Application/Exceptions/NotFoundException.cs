namespace PrototypingAndTestingRotoDST.Application.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string entityName, object key)
            : base($"Encja '{entityName}' z identyfikatorem '{key}' nie została znaleziona.") { }

        // Application/Common/Exceptions/ForbiddenAccessException.cs
        public class ForbiddenAccessException : Exception
        {
            public ForbiddenAccessException(string message) : base(message) { }
        }
    }
}
