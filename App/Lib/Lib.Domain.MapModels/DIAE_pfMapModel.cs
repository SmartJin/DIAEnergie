using System;

namespace Lib.Domain.MapModels;

public class DIAE_pfMapModel
{
	public int sn { get; set; }

	public string name { get; set; }

	public string sdate { get; set; }

	public string edate { get; set; }

	public int reg_id { get; set; }

	public DateTime ts { get; set; }

	public string alarm_ck { get; set; }

	public int? alarm_val { get; set; }
}
