using System;

namespace Lib.Domain;

public class DIAE_agtagmap
{
	public int tid { get; set; }

	public string tkid { get; set; }

	public int agid { get; set; }

	public string kid { get; set; }

	public DateTime ts { get; set; }

	public int agtid { get; set; }

	public string almlv { get; set; }

	public virtual DIAE_alarmgroup DIAE_alarmgroup { get; set; }

	public virtual DIAE_tag DIAE_tag { get; set; }
}
