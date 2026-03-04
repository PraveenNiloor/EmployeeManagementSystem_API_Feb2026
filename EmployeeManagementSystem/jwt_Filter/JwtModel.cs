namespace EmployeeManagementSystem.jwt_Filter
{
    public class JwtModel
    {
        public string Key { get; set; }
        public string? Issuer { get; set; }
        public string? Audience { get; set; }

        public double? ExpiryTimeInMinutes { get; set; }
    }
}
