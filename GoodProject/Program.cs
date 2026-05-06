using GoodProject;

class Program
{
    static void Main()
    {
        try
        {
            SystemInfoHelper.PrintSystemInfo();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: {ex.Message}");
            Console.ResetColor();
        }
    }
}