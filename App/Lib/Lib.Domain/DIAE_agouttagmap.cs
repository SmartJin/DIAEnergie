using System;

namespace Lib.Domain;

public class DIAE_agouttagmap
{
	public int tid { get; set; }

	public string tkid { get; set; }

	public string control_enable { get; set; }

	public double control_value { get; set; }

	public int agid { get; set; }

	public string kid { get; set; }

	public DateTime ts { get; set; }

	public int agouttid { get; set; }

	public virtual DIAE_alarmgroup DIAE_alarmgroup { get; set; }

	public virtual DIAE_tag DIAE_tag { get; set; }
}
