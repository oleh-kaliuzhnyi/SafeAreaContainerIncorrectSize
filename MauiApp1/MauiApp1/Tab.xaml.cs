using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp1;

public partial class Tab : ContentPage
{
    public Tab()
    {
        InitializeComponent();

#if WORKAROUND
        Content.SizeChanged += ContentOnSizeChanged;
#endif
    }

#if WORKAROUND
    private void ContentOnSizeChanged(object? sender, EventArgs e)
    {
        var value = GridWithNoneSafeAreaEdges.SafeAreaEdges;
        GridWithNoneSafeAreaEdges.SafeAreaEdges = SafeAreaEdges.All;
        GridWithNoneSafeAreaEdges.SafeAreaEdges = value;
    }
#endif

    private void Button_OnClicked(object? sender, EventArgs e)
    {
        Shell.Current.Navigation.PushAsync(new HiddenTabBarPage());
    }
}