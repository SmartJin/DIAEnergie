using System;
using System.Collections.Generic;

namespace Lib.Domain;

public class DIAE_pg
{
	public int pgid { get; set; }

	public string kid { get; set; }

	public string pgnm { get; set; }

	public byte[] img { get; set; }

	public int pw { get; set; }

	public int ph { get; set; }

	public string tp { get; set; }

	public string cm { get; set; }

	public DateTime ts { get; set; }

	public string del { get; set; }

	public short hier_id { get; set; }

	public virtual ICollection<DIAE_uspgmap> DIAE_uspgmap { get; set; }

	public virtual ICollection<DIAE_pgplay> DIAE_pgplay { get; set; }

	public virtual DIAE_hierarchy DIAE_hierarchy { get; set; }

	public virtual ICollection<DIAE_ud> DIAE_ud { get; set; }

	public DIAE_pg()
	{
		DIAE_uspgmap = new HashSet<DIAE_uspgmap>();
		DIAE_pgplay = new HashSet<DIAE_pgplay>();
		DIAE_ud = new HashSet<DIAE_ud>();
	}
}
