using System;

namespace Lib.Domain;

public class DIAE_agusmap
{
	public int uid { get; set; }

	public int agid { get; set; }

	public DateTime ts { get; set; }

	public int aguid { get; set; }

	public string kid { get; set; }

	public string ukid { get; set; }

	public virtual DIAE_alarmgroup DIAE_alarmgroup { get; set; }

	public virtual DIAE_us DIAE_us { get; set; }
}
