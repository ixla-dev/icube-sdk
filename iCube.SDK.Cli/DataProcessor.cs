namespace iCube.SDK.Cli;

public class DataProcessor
{
    public byte[] FromBase64(string base64) => Convert.FromBase64String(base64);
    public byte[] FromHexString(string hexString)
    {
        var bytes  = new List<byte>();
        var length = hexString.Length / 2;
        for (var i = 0; i < length; i += 2)
        {
            var sub    = hexString.Substring(i, 2);
            var parsed = Convert.ToByte(sub, 16);
            bytes.Add(parsed);
        }
        return bytes.ToArray();
    }
}