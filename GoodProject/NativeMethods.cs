using System.Runtime.InteropServices;
using System.Text;

namespace GoodProject;

static class NativeMethods
{
    [DllImport("kernel32.dll")]
    public static extern void GetSystemInfo(out SYSTEM_INFO lpSystemInfo);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    public static extern void GetSystemDirectory(
        StringBuilder lpBuffer, 
        uint uSize
    );

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    public static extern void GetWindowsDirectory(
        StringBuilder lpBuffer, 
        uint uSize
    );
}
