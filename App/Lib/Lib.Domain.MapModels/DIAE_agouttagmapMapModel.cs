using System;

namespace Lib.Domain.MapModels;

public class DIAE_agouttagmapMapModel
{
	public int tid { get; set; }

	public string tkid { get; set; }

	public string kid { get; set; }

	public string control_enable { get; set; }

	public string control_value { get; set; }

	public int agid { get; set; }

	public DateTime ts { get; set; }

	public int agouttid { get; set; }

	public int hier_id { get; set; }

	public int eid { get; set; }
}
