using System.Runtime.InteropServices;

namespace Truecraft.Services;

public class ConsoleService
{
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool SetCurrentConsoleFontEx(
        IntPtr hConsoleOutput,
        bool bMaximumWindow,
        ref ConsoleFontInfoEx lpConsoleCurrentFontEx);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr GetStdHandle(int nStdHandle);

    private const int STD_OUTPUT_HANDLE = -11;

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct ConsoleFontInfoEx
    {
        public uint cbSize;
        public uint nFont;
        public short dwSizeX;
        public short dwSizeY;
        public int FontFamily;
        public int FontWeight;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string FaceName;
    }

    public void SetFontSize(short size)
    {
        var handle = GetStdHandle(STD_OUTPUT_HANDLE);
        var info = new ConsoleFontInfoEx { cbSize = (uint)Marshal.SizeOf<ConsoleFontInfoEx>() };
        info.dwSizeX = 0;
        info.dwSizeY = size;
        info.FontFamily = 54;
        info.FontWeight = 400;
        info.FaceName = "Consolas";
        SetCurrentConsoleFontEx(handle, false, ref info);
    }

    public void ClearLine()
    {
        Console.SetCursorPosition(0, Console.CursorTop);
        Console.Write(new string(' ', Console.WindowWidth - 1));
        Console.SetCursorPosition(0, Console.CursorTop);
    }
}
