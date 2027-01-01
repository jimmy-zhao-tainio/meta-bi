using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static async Task PrepareRouting()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "Routing");
        await Prepare("Routing", """
            model Routing
            stored {
                domain Ticket(key TicketKey: Int32, wanted: Text)
                domain Desk(key DeskKey: Int32, label: Text, standby: Int32)
                role ticket: Ticket
                role desk: Desk
                source Logbook(key id: Int32, inquiry: Ticket, handled: Desk)
                    by ticket = inquiry, desk = handled
                entries = count(Logbook.id)
            }
            """, new ReportBindings([], []));
        root = parent;
    }
}
