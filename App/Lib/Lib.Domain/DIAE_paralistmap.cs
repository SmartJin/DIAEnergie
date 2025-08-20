namespace Lib.Domain;

public class DIAE_paralistmap
{
	public int index { get; set; }

	public int sn { get; set; }

	public int tid { get; set; }

	public short type { get; set; }

	public int target { get; set; }

	public short scantype { get; set; }

	public short interval { get; set; }

	public virtual DIAE_paralist DIAE_paralist { get; set; }
}
