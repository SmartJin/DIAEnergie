using System;

namespace Lib.Domain.MapModels;

public class DIAE_demand_mappingMapModel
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

	public int control_enable { get; set; }

	public DateTime ts { get; set; }

	public int del { get; set; }
}
