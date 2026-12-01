namespace DesktopSplitter.Rdp;

public sealed record RdpMenuGroup(string Name, IReadOnlyList<RdpConnection> Connections);

/// <summary>One submenu per user-defined group; the empty group stays at the RDP root.</summary>
public static class RdpMenuPolicy
{
    public static IReadOnlyList<RdpMenuGroup> Build(IEnumerable<RdpConnection> connections)
    {
        var all = connections.ToList();
        foreach (var connection in all) connection.Validate();
        return all.GroupBy(c => c.Group, StringComparer.OrdinalIgnoreCase)
            .Select(g => new RdpMenuGroup(g.Select(c => c.Group).OrderBy(n => n, StringComparer.Ordinal).First(),
                g.OrderBy(c => c.Name, StringComparer.CurrentCultureIgnoreCase).ThenBy(c => c.Id, StringComparer.Ordinal).ToList()))
            .OrderBy(g => g.Name.Length == 0 ? 0 : 1)
            .ThenBy(g => g.Name, StringComparer.CurrentCultureIgnoreCase)
            .ThenBy(g => g.Name, StringComparer.Ordinal).ToList();
    }
}
