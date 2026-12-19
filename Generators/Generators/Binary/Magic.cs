/// <summary>
/// Magic values for binary programs.
/// </summary>
public static class Magic
{
    public static string version = "1.0";

    public static string h0 => $"{0xDF:X2}";
    public static string h1 => $"{0xD8:X2}";
    public static string h2 => $"{(byte)'A':X2}";
    public static string h3 => $"{(byte)'G':X2}";
    public static string h4 => $"{(byte)'\r':X2}";
    public static string h5 => $"{(byte)'\n':X2}";
    public static string h6 => $"{0x1A:X2}";
    public static string h7 => $"{(byte)'\n':X2}";
}