using System.Collections.Generic;

namespace Lib.Domain.ChartModels;

public class ChartPropertyModel
{
	public string sertp { get; set; }

	public IEnumerable<string> sertps { get; set; }

	public string txtclr { get; set; }

	public string bgclr { get; set; }

	public IEnumerable<string> dataclrs { get; set; }

	public int fsize { get; set; }

	public string fstyle { get; set; }

	public string title { get; set; }

	public string subtitle { get; set; }

	public int angle { get; set; }

	public string ddtype { get; set; }

	public string dtype { get; set; }

	public int upd { get; set; }

	public int tsize { get; set; }

	public string chk { get; set; }

	public IEnumerable<string> unit { get; set; }

	public string order { get; set; }

	public string ordertype { get; set; }

	public string eg { get; set; }

	public int prec { get; set; }

	public int vshw { get; set; }

	public IEnumerable<int> eccs { get; set; }

	public int tmpdist { get; set; }

	public string leglayout { get; set; }

	public int ecc { get; set; }

	public int islabel { get; set; }

	public int iscircle { get; set; }

	public IEnumerable<string> stacks { get; set; }

	public IEnumerable<string> grps { get; set; }

	public string master { get; set; }

	public string isw { get; set; }

	public int wnm { get; set; }

	public IEnumerable<int> eccs1 { get; set; }

	public IEnumerable<string> stacks1 { get; set; }

	public IEnumerable<string> grps1 { get; set; }

	public IEnumerable<int> fhiers { get; set; }

	public int ugrp { get; set; }

	public IEnumerable<int> ugrps { get; set; }

	public string timeEnable { get; set; }

	public int dval { get; set; }

	public IEnumerable<string> carbons { get; set; }

	public int FixedWidth { get; set; }

	public int chkFixed { get; set; }
}
