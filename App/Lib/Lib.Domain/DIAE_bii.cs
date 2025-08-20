using System.Collections.Generic;

namespace Lib.Domain;

public class DIAE_bii
{
	public int bii_id { get; set; }

	public int bii_type { get; set; }

	public string kid { get; set; }

	public string name { get; set; }

	public string unit { get; set; }

	public int v_append { get; set; }

	public virtual ICollection<DIAE_bi> DIAE_bi { get; set; }

	public virtual ICollection<DIAE_biimap> DIAE_biimap { get; set; }

	public DIAE_bii()
	{
		DIAE_bi = new HashSet<DIAE_bi>();
		DIAE_biimap = new HashSet<DIAE_biimap>();
	}
}
