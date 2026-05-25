using MediaExpert.Core.Constants;
using MediaExpert.Core.Models;

namespace MediaExpert.Core.Services.Mock;

/// <summary>
/// Central in-memory seed data shared by the mock services so that catalog, pricing, grading and
/// promotions all agree (e.g. an offer price is derived from the same base price the catalog uses).
/// Swap any single service for a real backend without touching the others — this just goes away
/// once every service is wired to live data.
/// </summary>
internal static class MockData
{
    public static IReadOnlyList<DeviceVendor> Vendors { get; } = new List<DeviceVendor>
    {
        new() { DeviceVendorID = 49, Name = "Alcatel" },
        new() { DeviceVendorID = 50, Name = "Samsung" },
        new() { DeviceVendorID = 51, Name = "Apple" },
    };

    public static IReadOnlyList<DeviceModel> Models { get; } = new List<DeviceModel>
    {
        // Alcatel
        new() { SKUID = 900, DeviceModelID = 9001, DeviceVendorID = 49, VendorName = "Alcatel", ModelName = "Alcatel 1", StorageCapacity = 16, BasePrice = 60m },

        // Samsung — SKUID 1081 matches the documented base-price sample (235).
        new() { SKUID = 1081, DeviceModelID = 7001, DeviceVendorID = 50, VendorName = "Samsung", ModelName = "Galaxy S21", StorageCapacity = 128, BasePrice = 235m },
        new() { SKUID = 2103, DeviceModelID = 7002, DeviceVendorID = 50, VendorName = "Samsung", ModelName = "Galaxy S25", StorageCapacity = 256, BasePrice = 1500m },

        // Apple — SKUIDs 25031/25032 match the documented device-model sample.
        new() { SKUID = 25031, DeviceModelID = 10642, DeviceVendorID = 51, VendorName = "Apple", ModelName = "iPad 3G", StorageCapacity = 16, BasePrice = 300m },
        new() { SKUID = 25032, DeviceModelID = 10642, DeviceVendorID = 51, VendorName = "Apple", ModelName = "iPad 3G", StorageCapacity = 32, BasePrice = 360m },
    };

    public static IReadOnlyList<GradingTest> Tests { get; } = new List<GradingTest>
    {
        new() { TestTypeID = 1, TestType = "Inspection Test", TestID = 1, Test = "Power", TestDetail = "Does the device turn on and stay on without a charger?", TestSummaryDetail = "The device powers on, charges properly, and works without a charger", PercentageDeduction = 95, LanguageID = 1 },
        new() { TestTypeID = 1, TestType = "Inspection Test", TestID = 2, Test = "Display", TestDetail = "Is the screen working and free from physical damage?", TestSummaryDetail = "The display is fully functional with no major defects", PercentageDeduction = 80, LanguageID = 1 },
        new() { TestTypeID = 1, TestType = "Inspection Test", TestID = 3, Test = "Body Condition", TestDetail = "Are the front, back, and bezel casings in good condition?", TestSummaryDetail = "Device body is intact with no major physical damage", PercentageDeduction = 70, LanguageID = 1 },
        new() { TestTypeID = 1, TestType = "Inspection Test", TestID = 4, Test = "Buttons Functionality", TestDetail = "Does the device have all the buttons and are they functional?", TestSummaryDetail = "All buttons are present and working correctly without excessive force", PercentageDeduction = 75, LanguageID = 1 },
        new() { TestTypeID = 2, TestType = "Cosmetic Test", TestID = 5, Test = "Camera", TestDetail = "Are the front and rear cameras working without defects?", TestSummaryDetail = "Both cameras capture clear images with no defects", PercentageDeduction = 60, LanguageID = 1 },
    };

    public static IReadOnlyList<Promotion> Promotions { get; } = new List<Promotion>
    {
        // SKUID == null applies to all devices.
        new() { PromotionID = 1032, PromotionName = "ABCTEST", PromotionValue = 12345, TransactionValue = 55, SKUID = null },
        new() { PromotionID = 1033, PromotionName = "SamsungS25_OFFER", PromotionValue = 5000, TransactionValue = 100, SKUID = 2103 },
        new() { PromotionID = 121, PromotionName = "iPad_TradeIn", PromotionValue = 50, TransactionValue = 100, SKUID = 25031 },
    };

    public static DeviceModel? FindBySku(int skuId) =>
        Models.FirstOrDefault(m => m.SKUID == skuId);

    public static IEnumerable<Promotion> PromotionsForSku(int skuId) =>
        Promotions.Where(p => p.SKUID is null || p.SKUID == skuId);

    /// <summary>
    /// Placeholder offer-price logic: each failed test removes the portion of base value it
    /// represents — i.e. (100 − PercentageDeduction)% of base — capped overall by
    /// <see cref="TradeInConstants.MaxDeductionFraction"/>. The authoritative calculation lives in
    /// the real grading/pricing backend; this only keeps the mock deterministic and sensible.
    /// </summary>
    public static decimal CalculateOfferPrice(decimal basePrice, IReadOnlyCollection<int> failedTestIds)
    {
        if (failedTestIds.Count == 0)
        {
            return decimal.Round(basePrice, 2);
        }

        var lostFraction = 0m;
        foreach (var testId in failedTestIds)
        {
            var test = Tests.FirstOrDefault(t => t.TestID == testId);
            if (test is null)
            {
                continue; // unknown test id — ignore
            }

            lostFraction += (100 - test.PercentageDeduction) / 100m;
        }

        if (lostFraction > TradeInConstants.MaxDeductionFraction)
        {
            lostFraction = TradeInConstants.MaxDeductionFraction;
        }

        return decimal.Round(basePrice * (1 - lostFraction), 2);
    }
}
