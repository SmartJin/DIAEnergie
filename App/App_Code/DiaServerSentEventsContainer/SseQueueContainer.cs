using System.Collections.Generic;

namespace DiaServerSentEventsContainer;

public class SseQueueContainer
{
	public static Dictionary<string, Queue<string>> ImportExportStatusQueue = new Dictionary<string, Queue<string>>();

	private static readonly object ImportExportQueueLocker = new object();

	public static void EnqueueImportExport(string user, string msg)
	{
		lock (ImportExportQueueLocker)
		{
			if (!ImportExportStatusQueue.ContainsKey(user))
			{
				ImportExportStatusQueue.Add(user, new Queue<string>());
			}
			ImportExportStatusQueue[user].Enqueue(msg);
		}
	}

	public static string DequeueImportExport(string user)
	{
		lock (ImportExportQueueLocker)
		{
			string empty = string.Empty;
			if (!ImportExportStatusQueue.ContainsKey(user))
			{
				return empty;
			}
			empty = ImportExportStatusQueue[user].Dequeue();
			if (ImportExportStatusQueue[user].Count == 0)
			{
				ImportExportStatusQueue.Remove(user);
			}
			return empty;
		}
	}

	public static void RemoveImportExport(string user)
	{
		lock (ImportExportQueueLocker)
		{
			ImportExportStatusQueue.Remove(user);
		}
	}
}
