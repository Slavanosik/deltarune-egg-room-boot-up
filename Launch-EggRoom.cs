using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;

internal static class LaunchEggRoom
{
    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            string exePath = Assembly.GetExecutingAssembly().Location;
            string scriptDir = Path.GetDirectoryName(exePath);
            if (string.IsNullOrEmpty(scriptDir))
            {
                return 2;
            }

            string ps1Path = Path.Combine(scriptDir, "EggRoom.ps1");
            if (!File.Exists(ps1Path))
            {
                return 2;
            }

            string psExe = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.System),
                @"WindowsPowerShell\v1.0\powershell.exe");

            if (!File.Exists(psExe))
            {
                psExe = "powershell.exe";
            }

            StringBuilder argBuilder = new StringBuilder();
            argBuilder.Append("-NoProfile -NonInteractive -ExecutionPolicy Bypass -WindowStyle Hidden -File ");
            argBuilder.Append(QuoteArg(ps1Path));

            if (args != null)
            {
                for (int i = 0; i < args.Length; i++)
                {
                    argBuilder.Append(' ');
                    argBuilder.Append(QuoteArg(args[i]));
                }
            }

            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = psExe,
                Arguments = argBuilder.ToString(),
                WorkingDirectory = scriptDir,
                UseShellExecute = false,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden
            };

            Process.Start(psi);
            return 0;
        }
        catch
        {
            return 1;
        }
    }

    private static string QuoteArg(string arg)
    {
        if (string.IsNullOrEmpty(arg))
        {
            return "\"\"";
        }

        bool needsQuotes = false;
        for (int i = 0; i < arg.Length; i++)
        {
            char c = arg[i];
            if (char.IsWhiteSpace(c) || c == '"')
            {
                needsQuotes = true;
                break;
            }
        }

        if (!needsQuotes)
        {
            return arg;
        }

        StringBuilder sb = new StringBuilder();
        sb.Append('"');
        int backslashes = 0;

        for (int i = 0; i < arg.Length; i++)
        {
            char c = arg[i];
            if (c == '\\')
            {
                backslashes++;
            }
            else if (c == '"')
            {
                sb.Append('\\', backslashes * 2 + 1);
                sb.Append('"');
                backslashes = 0;
            }
            else
            {
                if (backslashes > 0)
                {
                    sb.Append('\\', backslashes);
                    backslashes = 0;
                }
                sb.Append(c);
            }
        }

        if (backslashes > 0)
        {
            sb.Append('\\', backslashes * 2);
        }

        sb.Append('"');
        return sb.ToString();
    }
}
