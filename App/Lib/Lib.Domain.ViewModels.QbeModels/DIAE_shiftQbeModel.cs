using System;

namespace Lib.Domain.ViewModels.QbeModels;

public class DIAE_shiftQbeModel : GenericQbeModel
{
	public short sid { get; set; }

	public string shiftName { get; set; }

	public string startHour { get; set; }

	public string startMin { get; set; }

	public string endHour { get; set; }

	public string endMin { get; set; }

	public byte workDays { get; set; }

	public byte restDays { get; set; }

	public DateTime? startDate { get; set; }
}
