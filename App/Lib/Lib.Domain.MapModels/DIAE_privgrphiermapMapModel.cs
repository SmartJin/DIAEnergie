using System;

namespace Lib.Domain.MapModels;

public class DIAE_privgrphiermapMapModel
{
	public short grp_hier_id { get; set; }

	public short grp_id { get; set; }

	public string grp_name { get; set; }

	public short hier_id { get; set; }

	public string hier_name { get; set; }

	public string kid { get; set; }

	public DateTime ts { get; set; }
}
