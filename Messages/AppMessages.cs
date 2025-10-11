namespace netflix_clone_shared.Messages;

public enum AppMessages
{
    [Message("X-Request-Id header must be provided for idempotent requests.", "APP_01")]
    XRequestIdRequired,
}
