using System;

namespace Lib.Domain.MapModels;

public class DIAE_DIACloud_DisConnectionJobDetailMapModel
{
	public int id { get; set; }

	public int cid { get; set; }

	public string imputationData { get; set; }

	public DateTime ts { get; set; }

	public string eqnm { get; set; }

	public string tagnm { get; set; }
}
