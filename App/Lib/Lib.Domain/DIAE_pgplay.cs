namespace Lib.Domain;

public class DIAE_pgplay
{
	public int pgid { get; set; }

	public int uid { get; set; }

	public int idx { get; set; }

	public int itv { get; set; }

	public string kid { get; set; }

	public int upgid { get; set; }

	public virtual DIAE_pg DIAE_pg { get; set; }

	public virtual DIAE_us DIAE_us { get; set; }
}
