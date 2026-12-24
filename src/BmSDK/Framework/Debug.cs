using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace BmSDK.Framework;

public static class Debug
{
    private static readonly Stack<string> s_senderStack = new();
    private static readonly ConsoleColor s_defaultColor = Console.ForegroundColor;

    /// <summary>
    /// Mirrors log output to BmSDK.log, after the lines BmSDK.Host wrote there.
    /// </summary>
    internal static void InitFileLog()
    {
        try
        {
            var writer = new StreamWriter(
                Path.Combine(FileUtils.GetBinariesPath(), "BmSDK.log"),
                append: true
            )
            {
                AutoFlush = true,
            };

            Trace.Listeners.Add(new FileLogListener(writer));
        }
        catch (SystemException e)
        {
            LogError(
                $"Couldn't open BmSDK.log, continuing without it: {e.Message}",
                skipSender: false
            );
        }
    }

    public static void Log(
        object? msg,
        bool skipSender = false,
        [CallerFilePath] string? callerFilePath = null
    )
    {
        Trace.WriteLine(FormatLine(msg, skipSender, callerFilePath));
    }

    public static void LogWarning(
        object msg,
        bool skipSender = false,
        [CallerFilePath] string? callerFilePath = null
    )
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Log(msg, skipSender, callerFilePath);
        Console.ForegroundColor = s_defaultColor;
    }

    public static void LogError(
        object msg,
        bool skipSender = false,
        [CallerFilePath] string? callerFilePath = null
    )
    {
        var line = FormatLine(msg, skipSender, callerFilePath);
        ErrorOverlay.Add(line);

        Console.ForegroundColor = ConsoleColor.Red;
        Trace.WriteLine(line);
        Console.ForegroundColor = s_defaultColor;
    }

    private static string FormatLine(object? msg, bool skipSender, string? callerFilePath)
    {
        var msgText = msg?.ToString() ?? "null";
        if (skipSender)
        {
            return msgText;
        }

        // Get sender, else fall back to the source file name.
        if (!s_senderStack.TryPeek(out var sender))
        {
            sender = callerFilePath is null ? "UNKNOWN" : Path.GetFileName(callerFilePath);
        }

        return $"{sender}: {msgText}";
    }

    internal static void PushSender(string sender)
    {
        s_senderStack.Push(sender);
    }

    internal static void PopSender()
    {
        s_senderStack.Pop();
    }

    internal static void RunWithSender(string sender, Action action)
    {
        s_senderStack.Push(sender);
        try
        {
            action();
        }
        finally
        {
            s_senderStack.Pop();
        }
    }

    /// <summary>
    /// Reports a failed write once until writing works again, instead of throwing into the code that logged.
    /// Later lines are still attempted, so the log recovers if the file becomes writable again.
    /// </summary>
    private sealed class FileLogListener(TextWriter writer) : TextWriterTraceListener(writer)
    {
        private bool _reported;

        public override void Write(string? message) => Guard(() => base.Write(message));

        public override void WriteLine(string? message) => Guard(() => base.WriteLine(message));

        public override void Flush() => Guard(base.Flush);

        private void Guard(Action write)
        {
            try
            {
                write();
                _reported = false;
            }
            catch (SystemException e)
            {
                if (_reported)
                {
                    return;
                }

                // Set first, because LogError writes to this listener again.
                _reported = true;
                LogError(
                    $"Couldn't write to BmSDK.log, lines may be missing: {e.Message}",
                    skipSender: true
                );
            }
        }
    }
}
