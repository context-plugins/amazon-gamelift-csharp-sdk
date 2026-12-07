using AmazonGamelift.Servers;

namespace AmazonGamelift;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public SecondaryOptions Secondary { get; set; } = new();
}
