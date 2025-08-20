using Lib.Domain.ViewModels.TableModels.TSortModels;

namespace Lib.Domain.ViewModels.TableModels.THeadModels;

public class DIAE_privgrphiermapTHeadModel
{
	public DIAE_privgrphiermapTSortModel TSort { get; set; }

	public DIAE_privgrphiermapTSortModel THead { get; set; }

	public DIAE_privgrphiermapTHeadModel()
	{
		TSort = new DIAE_privgrphiermapTSortModel();
		THead = new DIAE_privgrphiermapTSortModel();
	}
}
