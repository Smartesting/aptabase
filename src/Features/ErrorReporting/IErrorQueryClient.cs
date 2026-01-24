namespace Aptabase.Features.ErrorReporting;

public class ErrorDto
{
    public string ErrorId { get; set; } = "";
    public string AppId { get; set; } = "";
    public DateTime Timestamp { get; set; }
    public string ErrorMessage { get; set; } = "";
    public string ErrorType { get; set; } = "";
    public string StackTrace { get; set; } = "";
    public string Platform { get; set; } = "";
    public string OsName { get; set; } = "";
    public string OsVersion { get; set; } = "";
    public string AppVersion { get; set; } = "";
    public string SdkVersion { get; set; } = "";
    public string SessionId { get; set; } = "";
}

public class ErrorCountDto
{
    public int Count { get; set; }
}

public interface IErrorQueryClient
{
    Task<IEnumerable<ErrorDto>> GetErrorsAsync(string appId, DateTime startDate, DateTime endDate, string? errorType, string? platform, int offset, int limit, CancellationToken cancellationToken);
    Task<ErrorDto?> GetErrorByIdAsync(string appId, string errorId, CancellationToken cancellationToken);
    Task<int> GetErrorCountAsync(string appId, DateTime startDate, DateTime endDate, string? errorType, string? platform, CancellationToken cancellationToken);
}
