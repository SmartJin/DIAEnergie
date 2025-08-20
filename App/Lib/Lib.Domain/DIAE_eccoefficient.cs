using System.Collections.Generic;

namespace Lib.Domain;

public class DIAE_eccoefficient
{
	public int eccid { get; set; }

	public string name { get; set; }

	public string unit { get; set; }

	public string ecc_reference { get; set; }

	public string kid { get; set; }

	public virtual ICollection<DIAE_ecchiermap> DIAE_ecchiermap { get; set; }

	public DIAE_eccoefficient()
	{
		DIAE_ecchiermap = new HashSet<DIAE_ecchiermap>();
	}
}
