using System.Security.Cryptography;
using System.Text;
using ToolContractsLib;

namespace SampleToolsLib;

/// <summary>
/// Console-runnable reflection plugin that computes a SHA-256 fingerprint of input text.
/// </summary>
public class HashChecksumPlugin : IToolPlugin
{
    private string _algorithmName = "SHA-256";

    public string Name => "Hash Checksum";
    public string Description => "Computes an abbreviated SHA-256 digest for diagnostics.";

    public string Run(string input)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        string hex = Convert.ToHexString(bytes);
        return $"{_algorithmName}:{hex[..16]}...";
    }

    public string FormatTag(string prefix, int length)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(prefix));
        string hex = Convert.ToHexString(bytes);
        int clamped = Math.Clamp(length, 4, hex.Length);
        return $"{prefix}-{hex[..clamped]}";
    }
}
