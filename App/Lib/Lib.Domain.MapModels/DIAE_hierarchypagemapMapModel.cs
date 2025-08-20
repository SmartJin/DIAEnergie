using System;

namespace Lib.Domain.MapModels;

public class DIAE_hierarchypagemapMapModel
{
	public short hierpgmapid { get; set; }

	public short hier_id { get; set; }

	public string hier_name { get; set; }

	public int pgid { get; set; }

	public string pgnm { get; set; }

	public string kid { get; set; }

	public DateTime ts { get; set; }
}
