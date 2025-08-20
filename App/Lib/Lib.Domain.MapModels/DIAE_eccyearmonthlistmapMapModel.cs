using System;

namespace Lib.Domain.MapModels;

public class DIAE_eccyearmonthlistmapMapModel
{
	public int ecchid { get; set; }

	public int ecceid { get; set; }

	public int year { get; set; }

	public DateTime ts { get; set; }

	public short month { get; set; }

	public double? val { get; set; }

	public string kid { get; set; }

	public DateTime eccdate { get; set; }
}
