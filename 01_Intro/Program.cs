using System.Diagnostics;

namespace _01_Intro
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Process current = Process.GetCurrentProcess();
            //current.PriorityClass = ProcessPriorityClass.High;
            //Console.WriteLine("--------- Current process info------");
            //Console.WriteLine($"{current.PriorityClass}");
            //Console.WriteLine($"{current.ProcessName}");
            //Console.WriteLine($"{current.Id}");
            //Console.WriteLine($"{current.MachineName}");
            //Console.WriteLine($"{current.PrivateMemorySize64/1024}");
            //Console.WriteLine($"{current.StartTime}");
            //Console.WriteLine($"{current.TotalProcessorTime}");
            //Console.WriteLine($"{current.UserProcessorTime}");


            //Process[] processes = Process.GetProcesses();
            //Console.WriteLine("Process Name\t\tPID\t\tPriority\t\tMAchine name");
            //foreach (Process p in processes)
            //{
            //    try
            //    {
            //        Console.WriteLine($"{p.ProcessName}\t{p.Id}\t{p.PriorityClass}\t{p.MachineName}");
            //    }
            //    catch (Exception ex)
            //    {
            //        Console.ForegroundColor = ConsoleColor.Red;
            //        Console.WriteLine($"Error with : {p.ProcessName}");
            //        Console.ResetColor();
            //    }
            //}
            //Process.Start("Calc.exe");
            //Process.Start("msedge", "google.com");
            //Process.Start(new ProcessStartInfo("msedge", "https://www.example.com")
            //{
            //    UseShellExecute = true
            //});

            ProcessStartInfo info = new ProcessStartInfo { 
            FileName = @"notepad",
            Arguments = $@"{Environment.GetFolderPath(Environment.SpecialFolder.Desktop)}\777.txt",
            WindowStyle = ProcessWindowStyle.Maximized
            };

            Process pr =  Process.Start(info);
            Console.ReadKey();
            //pr.Kill();
            pr.Close();//clear reference
            //pr.CloseMainWindow();
            Console.WriteLine("Operation has done");
            Console.WriteLine("Wait for exit....");
            pr.WaitForExit();
            Console.WriteLine(pr.ExitCode);
            Console.WriteLine(pr.ExitTime);
        }
    }
}
