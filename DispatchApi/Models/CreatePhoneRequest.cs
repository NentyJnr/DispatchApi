namespace DispatchApi.Models
{
    public record CreatePhoneRequest(
        string PhoneNumber,
        string PhoneMake,
        string PhoneModel,
        string PhoneRemark);
}
