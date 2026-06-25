namespace GatherUp.Core.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string entity, int id)
            : base($"{entity} with id {id} was not found.") { }
    }

    public class LockedReceiptException : Exception
    {
        public LockedReceiptException(string receiptNumber)
            : base($"Receipt '{receiptNumber}' is locked and cannot be modified or deleted.") { }
    }

    public class ValidationException : Exception
    {
        public ValidationException(string message) : base(message) { }
    }

    public class UnauthorizedActionException : Exception
    {
        public UnauthorizedActionException(string message) : base(message) { }
    }
}
