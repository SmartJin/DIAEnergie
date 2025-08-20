using System;

namespace Lib.Domain.QueryModels;

public class DiaQueryTWBillConditionModel
{
	public DateTime Start { get; set; }

	public DateTime End { get; set; }

	public int Tid { get; set; }

	public int DemandTid { get; set; }

	public int PFType { get; set; }

	public int PFTid { get; set; }

	public decimal CustomPF { get; set; }

	public int EBType { get; set; }

	public int VolType { get; set; }
}
