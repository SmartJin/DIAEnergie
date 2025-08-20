using System;

namespace Lib.Domain.MapModels;

public class DIAE_carbonMapModel
{
	public int Id { get; set; }

	public int AreaId { get; set; }

	public string Name { get; set; }

	public string Reference { get; set; }

	public string Remark { get; set; }

	public int UnitId { get; set; }

	public DateTime ts { get; set; }

	public int Class { get; set; }

	public string Unm { get; set; }
}
