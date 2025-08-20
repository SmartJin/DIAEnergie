using System;

namespace Lib.Domain.MapModels;

public class DIAE_DIACloud_DisConnectionJobMapModel
{
	public int id { get; set; }

	public int eid { get; set; }

	public string eqnm { get; set; }

	public int tid { get; set; }

	public string tagnm { get; set; }

	public DateTime starttime { get; set; }

	public DateTime endtime { get; set; }

	public short status { get; set; }

	public float? startvalue { get; set; }

	public float? endvalue { get; set; }
}
