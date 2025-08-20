using System.Collections.Generic;

public class UIAlarmModel
{
	public string unm { get; set; }

	public string lang { get; set; }

	public string hiers { get; set; }

	public IEnumerable<UIAlarmDetailModel> details { get; set; }
}
