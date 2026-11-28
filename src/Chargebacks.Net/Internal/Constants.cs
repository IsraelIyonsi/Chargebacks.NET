namespace Chargebacks.Internal;

internal static class Constants
{
    public const string RulesEdition =
        "Reference data current as of 2026-10; verify against each network's current operating rules before relying on it.";

    public const int MaxCodeLength = 16;
    public const int MaxTitleLength = 128;
    public const int MaxWindowDays = 3660;
    public const int BusinessScanSpanMultiplier = 7;
    public const int BusinessScanSlackDays = 366;

    public const int VisaDefaultDays = 30;
    public const int MastercardDefaultDays = 45;
    public const int AmexDefaultDays = 20;
    public const int DiscoverDefaultDays = 30;

    public const char FirstPrintableAscii = ' ';
    public const char LastPrintableAscii = '~';
}
