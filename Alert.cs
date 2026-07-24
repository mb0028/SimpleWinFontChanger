using System.Runtime.InteropServices;

public static class Alert
{
    [DllImport("user32.dll")]
    private static extern IntPtr GetActiveWindow();

    public static IntPtr GetWindowHandle() => GetActiveWindow();

    [DllImport("user32.dll", SetLastError = true)]
    static extern int MessageBox(IntPtr hwnd, string lpText, string lpCaption, uint uType);

    public static void Show(string title, string text)
        => MessageBox(GetWindowHandle(), text, title, (uint)(0x00000000L | 0x00000010L));
}
