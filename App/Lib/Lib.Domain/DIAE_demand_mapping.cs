using System;

namespace Lib.Domain;

public class DIAE_demand_mapping
{
	public int dmid { get; set; }

	public string kid { get; set; }

	public short hier_id { get; set; }

	public int demand_tag { get; set; }

	public short seq { get; set; }

	public int control_tag { get; set; }

	public double alarm_value { get; set; }

	public short load_type { get; set; }

	public string action_type { get; set; }

	public double action_value { get; set; }

	public int interval { get; set; }

	public string control_enable { get; set; }

	public DateTime ts { get; set; }

	public string del { get; set; }

	public virtual DIAE_tag DIAE_tag { get; set; }

	public virtual DIAE_hierarchy DIAE_hierarchy { get; set; }
}
