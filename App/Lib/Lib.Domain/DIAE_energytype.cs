using System;
using System.Collections.Generic;

namespace Lib.Domain;

public class DIAE_energytype
{
	public short egy_id { get; set; }

	public short parent { get; set; }

	public string name { get; set; }

	public byte tp { get; set; }

	public string kid { get; set; }

	public string descr { get; set; }

	public DateTime ts { get; set; }

	public int? egy_order { get; set; }

	public virtual ICollection<DIAE_loopmap> DIAE_loopmap { get; set; }

	public virtual ICollection<DIAE_udloopmap> DIAE_udloopmap { get; set; }

	public DIAE_energytype()
	{
		DIAE_loopmap = new HashSet<DIAE_loopmap>();
		DIAE_udloopmap = new HashSet<DIAE_udloopmap>();
	}
}
