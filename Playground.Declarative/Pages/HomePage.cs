public partial class HomePage() : ViewBase()
{
    protected override object Build()
    {
        return new TextBox().Text("Home page");
    }
}