using CommunityToolkit.Maui.Views;
using netflix2.Models;
namespace netflix2;

public partial class FilterPopup : Popup
{
	public Filters filters = new();
	public FilterPopup()
	{
		InitializeComponent();
		BindingContext = filters;
	}

    private void RoundValue(object sender, ValueChangedEventArgs e)
    {
		double rounded = Math.Round(e.NewValue * 2) / 2;

		if (rounded != RatingSlider.Value) 
			RatingSlider.Value = rounded;

		filters.Rating = rounded;
    }

    private async void SendFilters(object sender, EventArgs e)
    {
		await CloseAsync();
    }
}