using System.Collections.Generic;

public class UIAFDD_Res<AFDDDataModel>
{
	public int current { get; set; }

	public int rowCount { get; set; }

	public List<AFDDDataModel> rows { get; set; }

	public int total { get; set; }
}
