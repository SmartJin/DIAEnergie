using System;

namespace Lib.Domain.MapModels;

public class DIAE_alarmgroupLineMapModel
{
	public int id { get; set; }

	public int agid { get; set; }

	public string kid { get; set; }

	public int lineId { get; set; }

	public DateTime ts { get; set; }
}
