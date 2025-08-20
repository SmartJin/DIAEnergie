using System;

namespace Lib.Domain.MapModels;

public class DIAE_hierarchyMapModel
{
	public short hier_id { get; set; }

	public short parent { get; set; }

	public string name { get; set; }

	public string kid { get; set; }

	public short fp_id { get; set; }

	public short cr_id { get; set; }

	public double contract { get; set; }

	public DateTime ts { get; set; }

	public string dmdctrl_en { get; set; }

	public string descr { get; set; }

	public string path_name { get; set; }

	public short id_cld { get; set; }

	public string hd_name { get; set; }

	public int leaf { get; set; }
}
