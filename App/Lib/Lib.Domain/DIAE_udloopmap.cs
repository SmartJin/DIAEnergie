using System;
using System.Collections.Generic;

namespace Lib.Domain;

public class DIAE_udloopmap
{
	public short udloopmapid { get; set; }

	public short hier_id { get; set; }

	public short egy_id { get; set; }

	public string kid { get; set; }

	public DateTime ts { get; set; }

	public virtual DIAE_energytype DIAE_energytype { get; set; }

	public virtual ICollection<DIAE_udlooptagmap> DIAE_udlooptagmap { get; set; }

	public virtual DIAE_hierarchy DIAE_hierarchy { get; set; }

	public DIAE_udloopmap()
	{
		DIAE_udlooptagmap = new HashSet<DIAE_udlooptagmap>();
	}
}
