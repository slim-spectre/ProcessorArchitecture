namespace GoodProject;

using System.Text;

class SystemInfoHelper
{
    public static void PrintSystemInfo()
    {
        SYSTEM_INFO sysInfo;
        NativeMethods.GetSystemInfo(out sysInfo);

        Console.WriteLine("═══════════════════════════════════════════════");
        Console.WriteLine("           SYSTEM INFORMATION");
        Console.WriteLine("═══════════════════════════════════════════════\n");

        // Архітектура процесора
        var arch = (ProcessorArchitecture)sysInfo.wProcessorArchitecture;
        Console.WriteLine($"Processor Architecture: {arch}");
        
        string archDescription = arch switch
        {
            ProcessorArchitecture.Intel => "x86 (32-bit)",
            ProcessorArchitecture.AMD64 => "x64 (64-bit)",
            ProcessorArchitecture.ARM64 => "ARM64 (64-bit)",
            ProcessorArchitecture.ARM => "ARM (32-bit)",
            _ => "Unknown"
        };
        Console.WriteLine($"  → {archDescription}\n");

        // Кількість процесорів
        Console.WriteLine($"Number of Processors: {sysInfo.dwNumberOfProcessors}");
        Console.WriteLine($"  → Logical cores available to OS\n");

        // Розмір сторінки пам'яті
        Console.WriteLine($"Page Size: {sysInfo.dwPageSize:N0} bytes");
        Console.WriteLine($"  → {sysInfo.dwPageSize / 1024} KB (memory allocation unit)\n");

        // Діапазон адресного простору
        Console.WriteLine($"Application Address Space:");
        Console.WriteLine($"  Min: 0x{sysInfo.lpMinimumApplicationAddress:X16}");
        Console.WriteLine($"  Max: 0x{sysInfo.lpMaximumApplicationAddress:X16}");
        
        long addressSpaceSize = sysInfo.lpMaximumApplicationAddress.ToInt64() - 
                                sysInfo.lpMinimumApplicationAddress.ToInt64();
        Console.WriteLine($"  → {addressSpaceSize / (1024.0 * 1024 * 1024):F1} GB virtual address space\n");

        // Granularity для VirtualAlloc
        Console.WriteLine($"Allocation Granularity: {sysInfo.dwAllocationGranularity:N0} bytes");
        Console.WriteLine($"  → {sysInfo.dwAllocationGranularity / 1024} KB (VirtualAlloc alignment)\n");

        // Системні директорії
        var sysDir = new StringBuilder(260);
        var winDir = new StringBuilder(260);
        NativeMethods.GetSystemDirectory(sysDir, (uint)sysDir.Capacity);
        NativeMethods.GetWindowsDirectory(winDir, (uint)winDir.Capacity);

        Console.WriteLine($"System Directory: {sysDir}");
        Console.WriteLine($"Windows Directory: {winDir}\n");

        // Маска активних процесорів (bitmap)
        Console.WriteLine($"Active Processor Mask: 0x{sysInfo.dwActiveProcessorMask:X}");
        Console.WriteLine($"  → Binary: {Convert.ToString(sysInfo.dwActiveProcessorMask.ToInt64(), 2).PadLeft(64, '0')}");
        
        int activeCores = CountBits(sysInfo.dwActiveProcessorMask.ToInt64());
        Console.WriteLine($"  → {activeCores} cores enabled\n");

        Console.WriteLine("═══════════════════════════════════════════════");
    }

    private static int CountBits(long value)
    {
        int count = 0;
        while (value != 0)
        {
            count += (int)(value & 1);
            value >>= 1;
        }
        return count;
    }
}
