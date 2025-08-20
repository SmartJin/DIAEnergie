using System.Collections.Generic;
using Lib.Domain.ViewModels;

public class DIAE_carbon_Res<DIAE_carbonMapModel>
{
	public int current { get; set; }

	public int rowCount { get; set; }

	public List<DIAE_carbonViewModel> rows { get; set; }

	public int total { get; set; }
}
