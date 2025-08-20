using System;

namespace Lib.Domain.ViewModels;

public class DIAE_carbonViewModel
{
	public int Id { get; set; }

	public int AreaId { get; set; }

	public string Name { get; set; }

	public string AreaName { get; set; }

	public string Reference { get; set; }

	public string Remark { get; set; }

	public DateTime ts { get; set; }

	public int Year { get; set; }

	public int UnitId { get; set; }

	public int RowId { get; set; }

	public int Class { get; set; }
}
