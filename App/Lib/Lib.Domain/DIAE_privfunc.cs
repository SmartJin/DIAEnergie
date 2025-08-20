using System;
using System.Collections.Generic;

namespace Lib.Domain;

public class DIAE_privfunc
{
	public string kid { get; set; }

	public short func_id { get; set; }

	public short parent { get; set; }

	public string func_sort { get; set; }

	public string func_icon { get; set; }

	public string levels { get; set; }

	public string func_page { get; set; }

	public DateTime ts { get; set; }

	public byte en { get; set; }

	public virtual ICollection<DIAE_privfunc_lang> DIAE_privfunc_lang { get; set; }

	public virtual ICollection<DIAE_privfuncmap> DIAE_privfuncmap { get; set; }

	public virtual ICollection<DIAE_us> DIAE_us { get; set; }

	public DIAE_privfunc()
	{
		DIAE_privfunc_lang = new HashSet<DIAE_privfunc_lang>();
		DIAE_privfuncmap = new HashSet<DIAE_privfuncmap>();
		DIAE_us = new HashSet<DIAE_us>();
	}
}
