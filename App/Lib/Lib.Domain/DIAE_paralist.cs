using System.Collections.Generic;

namespace Lib.Domain;

public class DIAE_paralist
{
	public int sn { get; set; }

	public int scid { get; set; }

	public string name { get; set; }

	public string cm { get; set; }

	public string kid { get; set; }

	public virtual DIAE_script DIAE_script { get; set; }

	public virtual ICollection<DIAE_paralistmap> DIAE_paralistmap { get; set; }

	public DIAE_paralist()
	{
		DIAE_paralistmap = new HashSet<DIAE_paralistmap>();
	}
}
