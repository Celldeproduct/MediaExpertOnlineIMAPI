using MediaExpert.Core.Constants;

namespace MediaExpert.Core.Models;

/// <summary>
/// Internal domain model for a sellable device variant (one SKU = one model + storage size).
/// Carries the internal <see cref="BasePrice"/>, which is never exposed directly — it is served
/// through the pricing endpoints instead.
/// </summary>
public sealed class DeviceModel
{
    public int SKUID { get; init; }

    public int DeviceModelID { get; init; }

    public int DeviceVendorID { get; init; }

    public string VendorName { get; init; } = string.Empty;

    public string ModelName { get; init; } = string.Empty;

    public int StorageCapacity { get; init; }

    public string MeasurementUnitType { get; init; } = TradeInConstants.DefaultMeasurementUnit;

    /// <summary>Maximum/base value before any condition deductions.</summary>
    public decimal BasePrice { get; init; }

    public string DeviceModelFullName =>
        $"{VendorName} {ModelName} {StorageCapacity} {MeasurementUnitType}";
}
