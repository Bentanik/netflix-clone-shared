namespace netflix_clone_shared.Messages;

public enum AuthMessages
{
    [Message("Register successfully", "AUTH_01")]
    RegisterSuccessfully,

    [Message("Email exist", "AUTH_02")]
    EmailExist,

    [Message("Email or password is incorrect", "AUTH_03")]
    InvalidCredentials,

    [Message("Login successfully", "AUTH_04")]
    LoginSuccessfully,
}