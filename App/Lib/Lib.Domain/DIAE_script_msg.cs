using System;

namespace Lib.Domain;

public class DIAE_script_msg
{
	public int tid { get; set; }

	public string msg { get; set; }

	public DateTime ts { get; set; }

	public byte status { get; set; }
}
