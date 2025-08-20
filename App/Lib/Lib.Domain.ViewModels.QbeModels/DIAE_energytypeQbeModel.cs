namespace Lib.Domain.ViewModels.QbeModels;

public class DIAE_energytypeQbeModel : GenericQbeModel
{
	public short egy_id { get; set; }

	public short parent { get; set; }

	public string name { get; set; }

	public byte tp { get; set; }

	public string kid { get; set; }
}
