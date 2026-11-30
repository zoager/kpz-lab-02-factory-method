namespace KpzDemo;

public abstract record Bouquet(string Name, string Flowers);
public sealed record BirthdayBouquet() : Bouquet("День народження", "гербери, хризантеми, зелень");
public sealed record WeddingBouquet() : Bouquet("Весілля", "білі троянди, еустоми, гіпсофіла");
public sealed record ThanksBouquet() : Bouquet("Подяка", "альстромерії, тюльпани, евкаліпт");

public abstract class Florist
{
    public Bouquet PrepareOrder() => CreateBouquet();
    protected abstract Bouquet CreateBouquet();
}

public sealed class BirthdayFlorist : Florist
{
    protected override Bouquet CreateBouquet() => new BirthdayBouquet();
}

public sealed class WeddingFlorist : Florist
{
    protected override Bouquet CreateBouquet() => new WeddingBouquet();
}

public sealed class ThanksFlorist : Florist
{
    protected override Bouquet CreateBouquet() => new ThanksBouquet();
}
