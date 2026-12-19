internal sealed class OperationResult
{
	internal bool Success;

	internal string Message;

	internal OperationResult(bool success, string message)
	{
		Success = success;
		Message = message;
	}
}
