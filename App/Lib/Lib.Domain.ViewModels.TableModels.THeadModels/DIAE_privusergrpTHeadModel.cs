using Lib.Domain.ViewModels.TableModels.TSortModels;

namespace Lib.Domain.ViewModels.TableModels.THeadModels;

public class DIAE_privusergrpTHeadModel
{
	public DIAE_privusergrpTSortModel TSort { get; set; }

	public DIAE_privusergrpTSortModel THead { get; set; }

	public DIAE_privusergrpTHeadModel()
	{
		TSort = new DIAE_privusergrpTSortModel();
		THead = new DIAE_privusergrpTSortModel();
	}
}
