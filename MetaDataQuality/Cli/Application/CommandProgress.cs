using System.Diagnostics;
using MetaCli.Core;

namespace MetaDataQuality.Cli.Application;

// The process attached to the user owns the live line. A pipe (ISE, CI, a log
// file) gets complete lines at milestones, never cursor movement or a spinner.
internal sealed class CommandProgress(Action<string> write) : IDisposable
{
    private readonly object sync = new();
    private readonly Stopwatch elapsed = new();
    private MetaCliActivityIndicator? activity;
    private MetaCliProgressMeter? meter;
    private Timer? sample;
    private CliProgress current;
    private CliProgress? displayed;
    private TimeSpan nextReminder;

    public void Report(CliProgress update)
    {
        var (label, completed, total, detail) = update;
        if (CliProgress.IsForwarded)
        {
            CliProgress.Report(label, completed, total, detail);
            return;
        }

        lock (sync)
        {
            // A step can learn its total after work has already started.
            if (current.Label != label || (current.Total > 0) != (total > 0))
            {
                Clear();
                elapsed.Restart();
                if (total > 0)
                    meter = MetaCliProgressMeter.TryStart(label);
                else
                    activity = MetaCliActivityIndicator.TryStart(label);
            }
            current = update;
            if (activity is not null)
                return;
            if (meter is not null)
            {
                meter.Report(completed, total, Detail(update));
                return;
            }

            // Sample the latest state even if the first SQL call or workspace load
            // takes a long time. A fast pass leaves just its final count in the log.
            sample ??= new Timer(_ => Sample(), null, TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(5));
            var firstDetail = completed == 1 && detail != null && displayed?.Completed is null or 0;
            if (total > 0 && (completed == total || firstDetail))
                WriteSnapshot();
        }
    }

    private void Sample()
    {
        lock (sync)
        {
            if (sample is null || elapsed.Elapsed < TimeSpan.FromSeconds(5))
                return;
            if (displayed == current && (current.Total > 0 && current.Completed == current.Total ||
                                        elapsed.Elapsed < nextReminder))
                return;
            try { WriteSnapshot(); }
            catch (IOException) { sample.Dispose(); } // The host closed its pipe.
        }
    }

    private static string? Detail(CliProgress update)
    {
        if (update.Total == 0 || update.Completed == update.Total)
            return update.Detail;

        var percentage = $"{100L * update.Completed / update.Total}%";
        return update.Detail is null ? percentage : $"{update.Detail}  {percentage}";
    }

    private void WriteSnapshot()
    {
        var (label, completed, total, _) = current;
        var counts = total > 0 ? $"  {completed}/{total}" : "";
        var extra = Detail(current) is { } detail ? $"  {detail}" : "";
        var now = elapsed.Elapsed;
        var clock = now < TimeSpan.FromSeconds(1) ? "" : $"  {now:hh\\:mm\\:ss}";
        write($"  {label}{counts}{extra}{clock}");
        // A single SQL check can take half an hour. Keep elapsed time visible
        // during a wait, spacing unchanged snapshots further apart.
        nextReminder = now + TimeSpan.FromSeconds(Math.Clamp(now.TotalSeconds, 15, 300));
        displayed = current;
    }

    public void Clear()
    {
        lock (sync)
        {
            sample?.Dispose();
            sample = null;
            activity?.Dispose();
            activity = null;
            if (meter != null)
            {
                meter.Dispose();
                meter = null;
                if (current.Total > 0 && current.Completed == current.Total)
                    WriteSnapshot();
            }
            current = default;
            displayed = null;
        }
    }

    public void Dispose() => Clear();
}
