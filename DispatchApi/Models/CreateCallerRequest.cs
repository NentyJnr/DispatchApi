namespace DispatchApi.Models
{
    public record CreateCallerRequest(
        string FirstName,
        string MiddleName,
        string LastName,
        string Sex,
        string CallersRem);
}
