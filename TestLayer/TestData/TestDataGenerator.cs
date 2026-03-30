namespace TestLayer.TestData
{
    public static class TestDataGenerator
    {
        // Random suffix avoids collisions when Chrome and Firefox tests run in parallel
        public static string GenerateUniqueLoginName() =>
            $"usr{DateTime.Now:MMddHHmmss}{Random.Shared.Next(100, 999)}";

        public static string GenerateUniqueEmail() =>
            $"test{DateTime.Now:MMddHHmmss}{Random.Shared.Next(100, 999)}@testmail.com";

        public static string Password        => "GloryToUkraine";
        public static string FirstName       => "Taras";
        public static string LastName        => "Shevchenko";
        public static string Address1        => "123 Palianytsia Street";
        public static string City            => "Kyiv";
        public static string Postcode        => "50000";
        public static string CountryValue    => "220";   // Ukraine
        public static string RegionValue     => "3490";  // Kyiv region
        public static string Telephone       => "+380000000000";
    }
}