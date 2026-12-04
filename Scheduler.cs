using System;
using System.Collections.Generic;
using System.IO;
namespace Project;

public class Scheduler
{
    public static void FCFS(List<Process> processes)
    {
        Queue<Process> readyQueue = new Queue<Process>();

        Process? currentProcess = null;

        int time = 0;
        int completed = 0;
        int busyTime = 0;

        using StreamWriter writer =
            new StreamWriter("MehemmedTeam_FCRS.txt");

        while (completed < processes.Count)
        {
            foreach (Process p in processes)
            {
                if (p.ArrivalTime == time)
                {
                    readyQueue.Enqueue(p);
                }
            }

            if (currentProcess == null && readyQueue.Count > 0)
            {
                currentProcess = readyQueue.Dequeue();
            }

            if (currentProcess != null)
            {
                writer.WriteLine(
                    $"time {time}: running process: {currentProcess.Id}"
                );

                currentProcess.RemainingTime--;
                busyTime++;

                if (currentProcess.RemainingTime == 0)
                {
                    currentProcess.CompletionTime = time + 1;

                    completed++;
                    currentProcess = null;
                }
            }
            else
            {
                writer.WriteLine($"time {time}: idle");
            }

            time++;
        }

        CalculateStatistics(processes, time, busyTime, writer);
    }
    public static void SRTF(List<Process> processes)
    {
        int time = 0;
        int completed = 0;
        int busyTime = 0;

        using StreamWriter writer =
            new StreamWriter("MehemmedTeam_SRTF.txt");

        while (completed < processes.Count)
        {
            Process? currentProcess = null;
            foreach (Process p in processes)
            {
                if (p.ArrivalTime <= time && p.RemainingTime > 0)
                {
                    if (currentProcess == null ||
                        p.RemainingTime < currentProcess.RemainingTime)
                    {
                        currentProcess = p;
                    }
                }
            }

            if (currentProcess != null)
            {
                writer.WriteLine(
                    $"time {time}: running process: {currentProcess.Id}"
                );

                currentProcess.RemainingTime--;
                busyTime++;

                if (currentProcess.RemainingTime == 0)
                {
                    currentProcess.CompletionTime = time + 1;
                    completed++;
                }
            }
            else
            {
                writer.WriteLine($"time {time}: idle");
            }

            time++;
        }

        CalculateStatistics(processes, time, busyTime, writer);
    }
    public static void RoundRobin(List<Process> processes, int quantum)
    {
        if (quantum <= 0)
            throw new ArgumentException("Quantum must be positive.");

        Queue<Process> readyQueue = new Queue<Process>();

        Process? currentProcess = null;

        int time = 0;
        int completed = 0;
        int busyTime = 0;
        int quantumUsed = 0;

        using StreamWriter writer =
            new StreamWriter("MehemmedTeam_RR.txt");

        while (completed < processes.Count)
        {

            foreach (Process p in processes)
            {
                if (p.ArrivalTime == time)
                {
                    readyQueue.Enqueue(p);
                }
            }


            if (currentProcess != null && quantumUsed == quantum)
            {
                readyQueue.Enqueue(currentProcess);
                currentProcess = null;
            }


            if (currentProcess == null && readyQueue.Count > 0)
            {
                currentProcess = readyQueue.Dequeue();
                quantumUsed = 0;
            }


            if (currentProcess != null)
            {
                writer.WriteLine(
                    $"time {time}: running process: {currentProcess.Id}"
                );

                currentProcess.RemainingTime--;
                busyTime++;
                quantumUsed++;


                if (currentProcess.RemainingTime == 0)
                {
                    currentProcess.CompletionTime = time + 1;

                    completed++;
                    currentProcess = null;
                    quantumUsed = 0;
                }
            }
            else
            {
                writer.WriteLine($"time {time}: idle");
            }

            time++;
        }

        CalculateStatistics(processes, time, busyTime, writer);
    }
    public static void CalculateStatistics(
        List<Process> processes,
        int totalTime,
        int busyTime,
        StreamWriter writer)
    {
        double totalWaitingTime = 0;
        double totalTurnaroundTime = 0;

        foreach (Process p in processes)
        {
            p.TurnaroundTime = p.CompletionTime - p.ArrivalTime;

            p.WaitingTime = p.TurnaroundTime - p.BurstTime;

            totalWaitingTime += p.WaitingTime;
            totalTurnaroundTime += p.TurnaroundTime;
        }

        double averageWaitingTime =
            totalWaitingTime / processes.Count;

        double averageTurnaroundTime =
            totalTurnaroundTime / processes.Count;

        double cpuUsage = (double)busyTime / totalTime * 100;

        writer.WriteLine();

        writer.WriteLine(
            $"Average waiting time: {averageWaitingTime:F2}"
        );

        writer.WriteLine(
            $"Average turnaround time: {averageTurnaroundTime:F2}"
        );

        writer.WriteLine(
            $"Average CPU usage: {cpuUsage:F2} %"
        );
    }
}