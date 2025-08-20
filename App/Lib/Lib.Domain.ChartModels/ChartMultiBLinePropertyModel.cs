using System.Collections.Generic;

namespace Lib.Domain.ChartModels;

public class ChartMultiBLinePropertyModel
{
	public IEnumerable<string> sertps { get; set; }

	public string txtclr { get; set; }

	public string bgclr { get; set; }

	public string hdclr { get; set; }

	public IEnumerable<string> dataclrs { get; set; }

	public int fsize { get; set; }

	public string fstyle { get; set; }

	public string title { get; set; }

	public string subtitle { get; set; }

	public int tsize { get; set; }

	public int angle { get; set; }

	public string dtype { get; set; }

	public int upd { get; set; }

	public string chk { get; set; }

	public IEnumerable<string> unit { get; set; }

	public string ddtype { get; set; }

	public string eg { get; set; }

	public IEnumerable<int> eccs { get; set; }

	public int islabel { get; set; }

	public int iscircle { get; set; }

	public int decm { get; set; }

	public int expbtnshow { get; set; }

	public string bounding { get; set; }

	public string lb { get; set; }

	public string ub { get; set; }

	public IEnumerable<string> fhiers { get; set; }

	public string chkhc { get; set; }
}
