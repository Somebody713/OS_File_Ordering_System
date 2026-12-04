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