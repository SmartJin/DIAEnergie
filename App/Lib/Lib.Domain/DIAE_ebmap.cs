namespace Lib.Domain;

public class DIAE_ebmap
{
	public int ebtyid { get; set; }

	public int ebstyid { get; set; }

	public int ebmapid { get; set; }

	public virtual DIAE_ebsty DIAE_ebsty { get; set; }

	public virtual DIAE_ebty DIAE_ebty { get; set; }
}
