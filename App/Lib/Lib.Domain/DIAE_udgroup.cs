using System.Collections.Generic;

namespace Lib.Domain;

public class DIAE_udgroup
{
	public int groupid { get; set; }

	public string groupname { get; set; }

	public virtual ICollection<DIAE_udgroupdetail> DIAE_udgroupdetail { get; set; }

	public virtual ICollection<DIAE_udgroupmap> DIAE_udgroupmap { get; set; }

	public DIAE_udgroup()
	{
		DIAE_udgroupdetail = new HashSet<DIAE_udgroupdetail>();
		DIAE_udgroupmap = new HashSet<DIAE_udgroupmap>();
	}
}
