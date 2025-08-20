using System;

namespace Lib.Domain.ViewModels.QbeModels;

public class DIAE_DmdAnalysisQbeModel : GenericQbeModel
{
	public string KID { get; set; }

	public string TagId { get; set; }

	public string Period { get; set; }

	public DateTime StartDate { get; set; }

	public DateTime EndDate { get; set; }
}
