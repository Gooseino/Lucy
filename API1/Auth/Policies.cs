namespace API1.Auth
{
    public static class Policies
    {
        public const string AdminOnly = "AdminOnly";

        public const string OwnerOrAdmin = "OwnerOrAdmin";

        public const string LoginRateLimit = "login";
    }
}
