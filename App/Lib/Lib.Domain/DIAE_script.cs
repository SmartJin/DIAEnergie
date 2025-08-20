using System.Collections.Generic;

namespace Lib.Domain;

public class DIAE_script
{
	public int scid { get; set; }

	public string name { get; set; }

	public string script { get; set; }

	public string kid { get; set; }

	public string cm { get; set; }

	public virtual ICollection<DIAE_paralist> DIAE_paralist { get; set; }

	public DIAE_script()
	{
		DIAE_paralist = new HashSet<DIAE_paralist>();
	}
}
