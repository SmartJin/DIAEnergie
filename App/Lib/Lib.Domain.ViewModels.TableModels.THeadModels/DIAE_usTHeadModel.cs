using Lib.Domain.ViewModels.TableModels.TSortModels;

namespace Lib.Domain.ViewModels.TableModels.THeadModels;

public class DIAE_usTHeadModel
{
	public DIAE_usTSortModel TSort { get; set; }

	public DIAE_usTSortModel THead { get; set; }

	public DIAE_usTHeadModel()
	{
		TSort = new DIAE_usTSortModel();
		THead = new DIAE_usTSortModel();
	}
}
