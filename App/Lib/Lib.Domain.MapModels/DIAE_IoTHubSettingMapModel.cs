using System;

namespace Lib.Domain.MapModels;

public class DIAE_IoTHubSettingMapModel
{
	public int sid { get; set; }

	public string name { get; set; }

	public string connKey { get; set; }

	public string deviceId { get; set; }

	public byte def { get; set; }

	public byte certEnable { get; set; }

	public string certPath { get; set; }

	public DateTime ts { get; set; }

	public string userId { get; set; }

	public string url { get; set; }

	public string certPassword { get; set; }
}
