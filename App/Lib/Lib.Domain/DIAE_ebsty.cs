using System;
using System.Collections.Generic;

namespace Lib.Domain;

public class DIAE_ebsty
{
	public int ebstyid { get; set; }

	public DateTime? ts { get; set; }

	public virtual ICollection<DIAE_ebmap> DIAE_ebmap { get; set; }

	public virtual ICollection<DIAE_ebsty_lang> DIAE_ebsty_lang { get; set; }

	public DIAE_ebsty()
	{
		DIAE_ebmap = new HashSet<DIAE_ebmap>();
		DIAE_ebsty_lang = new HashSet<DIAE_ebsty_lang>();
	}
}
