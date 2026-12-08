using Labyrinth.Items;

namespace LabyrinthTest;

[TestFixture]
public class CollectableTests
{
    [TestCase("Rubis", 250, TreasureRarity.Rare)]
    [TestCase("Couronne", 1000, TreasureRarity.Legendary)]
    public void TreasureConstructorAcceptsValidValues(
        string name,
        int value,
        TreasureRarity rarity)
    {
        var treasure = new Treasure(name, value, rarity);

        using var all = Assert.EnterMultipleScope();
        Assert.That(treasure.Name, Is.EqualTo(name));
        Assert.That(treasure.Value, Is.EqualTo(value));
        Assert.That(treasure.Rarity, Is.EqualTo(rarity));
    }

    [TestCase(null)]
    [TestCase("")]
    public void TreasureConstructorRejectsEmptyName(string? name)
    {
        Assert.Throws<ArgumentException>(
            () => new Treasure(name!, 10, TreasureRarity.Common));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void TreasureConstructorRejectsNonPositiveValue(int value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Treasure("Rubis", value, TreasureRarity.Common));
    }

    [Test]
    public void TreasureConstructorRejectsUndefinedRarity()
    {
        Assert.Throws<ArgumentException>(
            () => new Treasure("Rubis", 10, (TreasureRarity)99));
    }

    [TestCase(PotionKind.Healing, 1, 1, false)]
    [TestCase(PotionKind.Poison, 10, 3, true)]
    public void PotionConstructorAcceptsValidValues(
        PotionKind kind,
        int power,
        int doses,
        bool isHarmful)
    {
        var potion = new Potion(kind, power, doses);

        using var all = Assert.EnterMultipleScope();
        Assert.That(potion.Kind, Is.EqualTo(kind));
        Assert.That(potion.Power, Is.EqualTo(power));
        Assert.That(potion.Doses, Is.EqualTo(doses));
        Assert.That(potion.IsHarmful, Is.EqualTo(isHarmful));
    }

    [TestCase(0)]
    [TestCase(11)]
    public void PotionConstructorRejectsPowerOutsideRange(int power)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Potion(PotionKind.Healing, power, 1));
    }

    [Test]
    public void PotionConstructorRejectsZeroInitialDoses()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Potion(PotionKind.Healing, 1, 0));
    }

    [Test]
    public void PotionConstructorRejectsUndefinedKind()
    {
        Assert.Throws<ArgumentException>(
            () => new Potion((PotionKind)99, 1, 1));
    }

    [Test]
    public void DrinkConsumesDosesUntilEmptyThenThrows()
    {
        var potion = new Potion(PotionKind.Healing, 5, 2);

        potion.Drink();
        Assert.That(potion.Doses, Is.EqualTo(1));

        potion.Drink();
        Assert.That(potion.Doses, Is.Zero);

        Assert.Throws<InvalidOperationException>(() => potion.Drink());
        Assert.That(potion.Doses, Is.Zero);
    }

    [Test]
    public void PotionRejectsNegativeDoseCountWhenSet()
    {
        var potion = new Potion(PotionKind.Speed, 1, 1);

        Assert.Throws<ArgumentOutOfRangeException>(() => potion.Doses = -1);
        Assert.That(potion.Doses, Is.EqualTo(1));
    }

    [TestCase(0)]
    [TestCase(10)]
    public void WeaponConstructorAcceptsValidDurability(int durability)
    {
        var weapon = new Weapon("Dague", 5, durability, 1.5);

        using var all = Assert.EnterMultipleScope();
        Assert.That(weapon.Durability, Is.EqualTo(durability));
        Assert.That(weapon.IsBroken, Is.EqualTo(durability == 0));
    }

    [TestCase(null)]
    [TestCase("")]
    public void WeaponConstructorRejectsEmptyName(string? name)
    {
        Assert.Throws<ArgumentException>(
            () => new Weapon(name!, 5, 1, 1.5));
    }

    [Test]
    public void WeaponConstructorRejectsNonPositiveDamage()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Weapon("Dague", 0, 1, 1.5));
    }

    [Test]
    public void WeaponConstructorRejectsNegativeDurability()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Weapon("Dague", 5, -1, 1.5));
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(double.NaN)]
    [TestCase(double.PositiveInfinity)]
    public void WeaponConstructorRejectsInvalidWeight(double weight)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Weapon("Dague", 5, 1, weight));
    }

    [Test]
    public void UseReducesDurabilityUntilBrokenThenThrows()
    {
        var weapon = new Weapon("Dague", 5, 1, 1.5);

        weapon.Use();

        using var all = Assert.EnterMultipleScope();
        Assert.That(weapon.Durability, Is.Zero);
        Assert.That(weapon.IsBroken, Is.True);
        Assert.Throws<InvalidOperationException>(() => weapon.Use());
        Assert.That(weapon.Durability, Is.Zero);
    }
}