using System.Collections.Generic;

namespace Lib.Domain;

public class DIAE_alarmgroup
{
	public int agid { get; set; }

	public string name { get; set; }

	public string email { get; set; }

	public string sms { get; set; }

	public string app { get; set; }

	public string whatsapp { get; set; }

	public string kid { get; set; }

	public short delay { get; set; }

	public short notificationEnable { get; set; }

	public virtual ICollection<DIAE_agusmap> DIAE_agusmap { get; set; }

	public virtual ICollection<DIAE_agouttagmap> DIAE_agouttagmap { get; set; }

	public virtual ICollection<DIAE_agtagmap> DIAE_agtagmap { get; set; }

	public DIAE_alarmgroup()
	{
		DIAE_agusmap = new HashSet<DIAE_agusmap>();
		DIAE_agouttagmap = new HashSet<DIAE_agouttagmap>();
		DIAE_agtagmap = new HashSet<DIAE_agtagmap>();
	}
}
