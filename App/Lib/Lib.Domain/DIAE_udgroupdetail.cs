using System;

namespace Lib.Domain;

public class DIAE_udgroupdetail
{
	public int id { get; set; }

	public int groupid { get; set; }

	public DateTime ts { get; set; }

	public string tid { get; set; }

	public string hl { get; set; }

	public string udtp { get; set; }

	public string html { get; set; }

	public string maphtml { get; set; }

	public string cm { get; set; }

	public virtual DIAE_udgroup DIAE_udgroup { get; set; }
}
