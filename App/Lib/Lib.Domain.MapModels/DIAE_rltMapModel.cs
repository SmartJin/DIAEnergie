namespace Lib.Domain.MapModels;

public class DIAE_rltMapModel : DIAE_rlt
{
	public string dispText { get; set; }

	public bool isError { get; set; }

	public int tagSts { get; set; }

	public byte recalculateSts { get; set; }

	public string type { get; set; }
}
