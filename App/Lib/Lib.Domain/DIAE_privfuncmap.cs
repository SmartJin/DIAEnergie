using System;

namespace Lib.Domain;

public class DIAE_privfuncmap
{
	public int funcmap_id { get; set; }

	public short grp_id { get; set; }

	public short func_id { get; set; }

	public string kid { get; set; }

	public DateTime ts { get; set; }

	public short lev_id { get; set; }

	public virtual DIAE_privgrp DIAE_privgrp { get; set; }

	public virtual DIAE_privfunc DIAE_privfunc { get; set; }
}
