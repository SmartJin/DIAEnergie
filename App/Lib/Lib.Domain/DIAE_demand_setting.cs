using System;

namespace Lib.Domain;

public class DIAE_demand_setting
{
	public int dsid { get; set; }

	public string kid { get; set; }

	public short hier_id { get; set; }

	public short ds_type { get; set; }

	public double ds_value { get; set; }

	public DateTime ts { get; set; }

	public virtual DIAE_hierarchy DIAE_hierarchy { get; set; }

	public virtual DIAE_demand_setting DIAE_demand_setting1 { get; set; }

	public virtual DIAE_demand_setting DIAE_demand_setting2 { get; set; }
}
