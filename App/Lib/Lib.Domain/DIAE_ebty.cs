using System;
using System.Collections.Generic;

namespace Lib.Domain;

public class DIAE_ebty
{
	public int ebtyid { get; set; }

	public DateTime? ts { get; set; }

	public virtual ICollection<DIAE_ebmap> DIAE_ebmap { get; set; }

	public virtual ICollection<DIAE_ebty_lang> DIAE_ebty_lang { get; set; }

	public DIAE_ebty()
	{
		DIAE_ebmap = new HashSet<DIAE_ebmap>();
		DIAE_ebty_lang = new HashSet<DIAE_ebty_lang>();
	}
}
