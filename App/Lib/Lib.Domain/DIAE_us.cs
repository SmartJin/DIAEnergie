using System;
using System.Collections.Generic;

namespace Lib.Domain;

public class DIAE_us
{
	public int uid { get; set; }

	public string unm { get; set; }

	public string pw { get; set; }

	public string cnm { get; set; }

	public string mp { get; set; }

	public string em { get; set; }

	public DateTime ts { get; set; }

	public string dept { get; set; }

	public string cm { get; set; }

	public short log_pg { get; set; }

	public string kid { get; set; }

	public virtual ICollection<DIAE_agusmap> DIAE_agusmap { get; set; }

	public virtual ICollection<DIAE_privusergrp> DIAE_privusergrp { get; set; }

	public virtual ICollection<DIAE_uspgmap> DIAE_uspgmap { get; set; }

	public virtual ICollection<DIAE_pgplay> DIAE_pgplay { get; set; }

	public virtual DIAE_privfunc DIAE_privfunc { get; set; }

	public DIAE_us()
	{
		DIAE_agusmap = new HashSet<DIAE_agusmap>();
		DIAE_privusergrp = new HashSet<DIAE_privusergrp>();
		DIAE_uspgmap = new HashSet<DIAE_uspgmap>();
		DIAE_pgplay = new HashSet<DIAE_pgplay>();
	}
}
