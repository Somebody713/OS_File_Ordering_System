using System;
using System.Collections.Generic;
using System.IO;
namespace Project;

class Program
{
    static void Main()
    {
        try
        {
            Scheduler.FCFS(ReadProcesses("processes.txt"));

            Scheduler.SRTF(ReadProcesses("processes.txt"));

            Scheduler.RoundRobin(ReadProcesses("processes.txt"), 3);

            Console.WriteLine("All simulations completed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
    static List<Process> ReadProcesses(string fileName)
{
    List<Process> processes = new List<Process>();

    foreach (string line in File.ReadLines(fileName))
    {
        if (string.IsNullOrWhiteSpace(line))
            continue;

        if (line.TrimStart().StartsWith("process_id"))
            continue;

        string[] values = line.Split(
            new char[] { ',', ' ', '\t' },
            StringSplitOptions.RemoveEmptyEntries
        );

        if (values.Length != 3)
            throw new Exception("Invalid input format.");

        Process p = new Process();

        p.Id = int.Parse(values[0]);
        p.ArrivalTime = int.Parse(values[1]);
        p.BurstTime = int.Parse(values[2]);

        if (p.ArrivalTime < 0)
            throw new Exception("Arrival time cannot be negative.");

        if (p.BurstTime <= 0)
            throw new Exception("Burst time must be positive.");

        foreach (Process existing in processes)
        {
            if (existing.Id == p.Id)
                throw new Exception("Duplicate process ID.");
        }

        p.RemainingTime = p.BurstTime;

        processes.Add(p);
    }

    if (processes.Count == 0)
        throw new Exception("No processes found.");

    return processes;
    }
}