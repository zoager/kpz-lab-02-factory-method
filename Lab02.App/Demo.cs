namespace KpzDemo;

internal static class Demo
{
    public static void Setup(TabControl tabs)
    {
        var view = new PanelView(tabs, "Квітковий магазин", "Виберіть подію, для якої потрібен букет.");
        var eventType = view.Choose("День народження", "Весілля", "Подяка");
        Florist[] florists = [new BirthdayFlorist(), new WeddingFlorist(), new ThanksFlorist()];
        view.Button("Підібрати букет", () =>
        {
            var bouquet = florists[eventType.SelectedIndex].PrepareOrder();
            view.Output.Text = $"Подія — {bouquet.Name}\r\nСклад букета — {bouquet.Flowers}.";
        });
    }

    public static void Check()
    {
        PanelView.Expect(new BirthdayFlorist().PrepareOrder() is BirthdayBouquet, "Букет на день народження");
        PanelView.Expect(new WeddingFlorist().PrepareOrder() is WeddingBouquet, "Весільний букет");
        PanelView.Expect(new ThanksFlorist().PrepareOrder() is ThanksBouquet, "Букет для подяки");
    }
}
