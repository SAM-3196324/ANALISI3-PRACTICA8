namespace ANALISI3_3196324;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }
}

public sealed class ProductPage : ContentPage
{
    private static readonly Color DarkGreen = Color.FromArgb("#0B2F24");
    private static readonly Color PanelGreen = Color.FromArgb("#123D31");
    private static readonly Color Gold = Color.FromArgb("#D6B45A");

    public ProductPage()
    {
        Title = "Producto";
        BackgroundColor = DarkGreen;
        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = new Thickness(28),
                Spacing = 16,
                Children =
                {
                    new Label { Text = "Cafe Premium Volcanico", TextColor = Gold, FontSize = 32, FontAttributes = FontAttributes.Bold },
                    new Label { Text = "Producto personalizado mostrado desde un ContentPage propio.", TextColor = Gold, FontSize = 16 },
                    ProductRow("Codigo", "CAF-3196324"),
                    ProductRow("Precio", "$12.50"),
                    ProductRow("Categoria", "Bebidas artesanales"),
                    ProductRow("Existencias", "34 unidades"),
                    ProductRow("Descripcion", "Cafe de tueste medio, aroma intenso y empaque sellado para conservar frescura."),
                    new Button
                    {
                        Text = "Agregar a favoritos",
                        TextColor = Gold,
                        BackgroundColor = PanelGreen,
                        BorderColor = Gold,
                        BorderWidth = 1,
                        CornerRadius = 6
                    }
                }
            }
        };
    }

    private static Border ProductRow(string name, string value)
    {
        var grid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = new GridLength(130) },
                new ColumnDefinition { Width = GridLength.Star }
            }
        };
        grid.Add(new Label { Text = name, TextColor = Gold, FontAttributes = FontAttributes.Bold }, 0, 0);
        grid.Add(new Label { Text = value, TextColor = Gold, FontSize = 16, LineBreakMode = LineBreakMode.WordWrap }, 1, 0);

        return new Border
        {
            Stroke = Gold,
            StrokeThickness = 1,
            BackgroundColor = PanelGreen,
            Padding = new Thickness(14),
            Content = grid
        };
    }
}
