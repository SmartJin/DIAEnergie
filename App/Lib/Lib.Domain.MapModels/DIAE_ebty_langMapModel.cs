using System;

namespace Lib.Domain.MapModels;

public class DIAE_ebty_langMapModel
{
	public int ebty_id { get; set; }

	public string lang_id { get; set; }

	public DateTime ts { get; set; }

	public string name { get; set; }

	public int ebsty_id { get; set; }

	public int ebmapid { get; set; }
}
