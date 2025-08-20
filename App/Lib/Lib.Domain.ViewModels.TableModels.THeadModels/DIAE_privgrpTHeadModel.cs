using Lib.Domain.ViewModels.TableModels.TSortModels;

namespace Lib.Domain.ViewModels.TableModels.THeadModels;

public class DIAE_privgrpTHeadModel
{
	public DIAE_privgrpTSortModel TSort { get; set; }

	public DIAE_privgrpTSortModel THead { get; set; }

	public DIAE_privgrpTHeadModel()
	{
		TSort = new DIAE_privgrpTSortModel();
		THead = new DIAE_privgrpTSortModel();
	}
}
