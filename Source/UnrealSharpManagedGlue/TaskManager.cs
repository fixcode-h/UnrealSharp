using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EpicGames.UHT.Utils;
using UnrealSharpManagedGlue.Utilities;

namespace UnrealSharpManagedGlue;

public static class TaskManager
{
	private static readonly List<Task> Tasks = new();

	public static void StartTask(UhtExportTaskDelegate action)
	{
		// Wrap the action so a failing export task prints its full stack trace:
		// UHT only reports the exception message ("Internal Compiler Error: ... not implemented"), which says nothing about where it failed
		Task? task = GeneratorStatics.Factory.CreateTask(factory =>
		{
			try
			{
				action(factory);
			}
			catch (Exception exception)
			{
				Console.WriteLine($"[UnrealSharp] Export task failed: {exception}");
				throw;
			}
		});
		
		if (task == null)
		{
			// Task execution was done synchronously
			return;
		}
		
		Tasks.Add(task);
	}
	
	public static void WaitForTasks()
	{
		try
		{
			Task.WaitAll(Tasks.ToArray());
		}
		finally
		{
			Tasks.Clear();
		}
	}
}