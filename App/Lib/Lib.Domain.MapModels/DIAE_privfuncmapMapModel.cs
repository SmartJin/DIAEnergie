using System;

namespace Lib.Domain.MapModels;

public class DIAE_privfuncmapMapModel
{
	public int funcmap_id { get; set; }

	public short parent { get; set; }

	public short grp_id { get; set; }

	public string grp_name { get; set; }

	public short func_id { get; set; }

	public string func_name { get; set; }

	public string func_page { get; set; }

	public string kid { get; set; }

	public short lev_id { get; set; }

	public string lev_name { get; set; }

	public string levels { get; set; }

	public string func_icon { get; set; }

	public bool func_enabled { get; set; }

	public DateTime ts { get; set; }
}
