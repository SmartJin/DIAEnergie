namespace Lib.Domain.MapModels;

public class DIAE_carbonDetailMapModel
{
	public int Id { get; set; }

	public int CarbonId { get; set; }

	public int Year { get; set; }

	public short Month { get; set; }

	public decimal Value { get; set; }

	public int YM { get; set; }
}
