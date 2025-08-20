namespace Lib.Domain.ComboModels;

public class ComboItemModel<TValue, TText>
{
	public TValue Value { get; set; }

	public TText Text { get; set; }

	public ComboItemModel()
	{
	}

	public ComboItemModel(TValue pValue, TText pText)
	{
		Value = pValue;
		Text = pText;
	}
}
