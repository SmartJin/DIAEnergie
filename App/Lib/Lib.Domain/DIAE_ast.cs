using System;

namespace Lib.Domain;

public class DIAE_ast
{
	public long ahid { get; set; }

	public string kid { get; set; }

	public int tid { get; set; }

	public int tp { get; set; }

	public double vl { get; set; }

	public DateTime? cfm { get; set; }

	public DateTime ack { get; set; }

	public DateTime? rtn { get; set; }

	public int? cfm_user { get; set; }
}
