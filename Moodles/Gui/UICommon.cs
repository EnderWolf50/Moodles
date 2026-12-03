namespace Moodles.Gui;
public static class UICommon
{
    // Display names for enums that ECommons would otherwise draw from the member name.
    public static Dictionary<Data.StatusType, string> StatusTypeNames() => new()
    {
        [Data.StatusType.Positive] = Loc.T("Positive"),
        [Data.StatusType.Negative] = Loc.T("Negative"),
        [Data.StatusType.Special] = Loc.T("Special"),
    };

    public static Dictionary<Data.SortOption, string> SortOptionNames() => new()
    {
        [Data.SortOption.Numerical] = Loc.T("Numerical"),
        [Data.SortOption.Alphabetical] = Loc.T("Alphabetical"),
    };
}
