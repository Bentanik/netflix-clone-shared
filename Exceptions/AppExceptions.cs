namespace netflix_clone_shared.Exceptions;

public static class AppExceptions
{
    public class XRequestIdRequiredException : BadRequestException
    {
        public XRequestIdRequiredException()
            : base(errorCode: AppMessages.XRequestIdRequired.GetMessage().Code, 
                  message: AppMessages.XRequestIdRequired.GetMessage().Message)
        {
        }
    }
}
