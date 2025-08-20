using Lib.Domain.ViewModels.TableModels.TSortModels;

namespace Lib.Domain.ViewModels.TableModels.THeadModels;

public class DIAE_privfuncTHeadModel
{
	public DIAE_privfuncTSortModel TSort { get; set; }

	public DIAE_privfuncTSortModel THead { get; set; }

	public DIAE_privfuncTHeadModel()
	{
		TSort = new DIAE_privfuncTSortModel();
		THead = new DIAE_privfuncTSortModel();
	}
}
