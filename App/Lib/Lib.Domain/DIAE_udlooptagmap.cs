namespace Lib.Domain;

public class DIAE_udlooptagmap
{
	public short udloopmapid { get; set; }

	public int tid { get; set; }

	public string kid { get; set; }

	public int udlooptagmapid { get; set; }

	public byte tp { get; set; }

	public virtual DIAE_tag DIAE_tag { get; set; }

	public virtual DIAE_udloopmap DIAE_udloopmap { get; set; }
}
