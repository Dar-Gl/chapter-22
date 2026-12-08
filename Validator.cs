using System.Text.RegularExpressions;

namespace CustomerMaintenance;

public static class Validator
{
    private static readonly HashSet<string> StateCodes = new(
        ("AL AK AZ AR CA CO CT DE DC FL GA HI ID IL IN IA KS KY LA ME MD MA MI MN MS MO MT NE NV NH NJ NM NY NC ND OH OK OR PA RI SC SD TN TX UT VT VA WA WV WI WY AS GU MP PR VI").Split(' '));

    public static bool IsPresent(string value) => !string.IsNullOrWhiteSpace(value);
    public static bool IsState(string value) => StateCodes.Contains(value.ToUpperInvariant());
    public static bool IsZipCode(string value) => Regex.IsMatch(value, @"^[0-9]{5}(-[0-9]{4})?$");
}
