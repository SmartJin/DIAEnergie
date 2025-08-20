using System;

namespace Lib.Domain.MapModels;

public class DIAE_pgMapModel
{
	public int pgid { get; set; }

	public string kid { get; set; }

	public string pgnm { get; set; }

	public string cm { get; set; }

	public short hier { get; set; }

	public int pw { get; set; }

	public int ph { get; set; }

	public string tp { get; set; }

	public byte[] img { get; set; }

	public short hier_id { get; set; }

	public DateTime ts { get; set; }

	public int idx { get; set; }
}
