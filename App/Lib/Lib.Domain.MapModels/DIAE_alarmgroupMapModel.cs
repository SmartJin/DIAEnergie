namespace Lib.Domain.MapModels;

public class DIAE_alarmgroupMapModel
{
	public int agid { get; set; }

	public string name { get; set; }

	public string control_enable { get; set; }

	public string email { get; set; }

	public string sms { get; set; }

	public string app { get; set; }

	public string whatsapp { get; set; }

	public short line { get; set; }

	public string kid { get; set; }

	public short delay { get; set; }

	public byte notificationEnable { get; set; }
}
