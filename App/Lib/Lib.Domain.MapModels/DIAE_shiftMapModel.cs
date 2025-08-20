using System;

namespace Lib.Domain.MapModels;

public class DIAE_shiftMapModel
{
	public short sid { get; set; }

	public string name { get; set; }

	public short start_time { get; set; }

	public short end_time { get; set; }

	public byte work_days { get; set; }

	public byte rest_days { get; set; }

	public DateTime? start_date { get; set; }
}
