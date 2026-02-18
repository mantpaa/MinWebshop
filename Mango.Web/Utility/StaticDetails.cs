using static Mango.Web.Utility.StaticDetails;

namespace Mango.Web.Utility
{
    public  class StaticDetails
    {
        public static string CouponAPIBase { get; set; } = "https://localhost:7001";
        public static string AuthAPIBase { get; set; } = "https://localhost:7001";
        public static string ProductAPIBase { get; set; } = "https://localhost:7000";
        public const string RoleAdmin = "ADMIN";
        public const string RoleCustomer = "CUSTOMER";
        public const string TokenCookie = "JWTToken";
        public enum ApiType
        {
            GET,
            POST,
            PUT,
            DELETE
        }
    }
}
