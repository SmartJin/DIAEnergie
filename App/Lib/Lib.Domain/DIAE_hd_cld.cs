using System;
using System.Collections.Generic;

namespace Lib.Domain;

public class DIAE_hd_cld
{
	public short id { get; set; }

	public string name { get; set; }

	public string descri { get; set; }

	public string type { get; set; }

	public string def { get; set; }

	public DateTime ts { get; set; }

	public string uuser { get; set; }

	public virtual ICollection<DIAE_hd> DIAE_hd { get; set; }

	public virtual ICollection<DIAE_hierarchy> DIAE_hierarchy { get; set; }

	public DIAE_hd_cld()
	{
		DIAE_hd = new HashSet<DIAE_hd>();
		DIAE_hierarchy = new HashSet<DIAE_hierarchy>();
	}
}
