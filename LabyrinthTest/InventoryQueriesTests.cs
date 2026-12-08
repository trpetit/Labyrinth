using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Labyrinth.Items;
using NUnit.Framework;

namespace LabyrinthTest
{
    [TestFixture]
    public class InventoryQueriesTests
    {
        private InventoryQueries _queries;

        [SetUp]
        public void SetUp()
        {
            _queries = new InventoryQueries();
        }

        #region Filtrage

        [Test]
        public void GetAllTreasures_ReturnsAllFiveTreasures()
        {
            var result = _queries.GetAllTreasures().ToList();

            Assert.That(result, Has.Count.EqualTo(5));
            Assert.That(result, Is.All.InstanceOf<Treasure>());
        }

        [Test]
        public void GetTreasuresWorthMoreThan_100_ReturnsRubisRareCouronneAndEmeraude()
        {
            var result = _queries.GetTreasuresWorthMoreThan(100).ToList();

            Assert.That(result, Has.Count.EqualTo(3));
            Assert.That(
                result.Select(t => t.Name),
                Is.EquivalentTo(new[] { "Rubis", "Couronne royale", "Émeraude ancienne" }));
            Assert.That(result.All(t => t.Value > 100), Is.True);
        }

        [Test]
        public void GetIntactWeaponsLighterThan_5Kg_ReturnsOnlyShortSword()
        {
            var result = _queries.GetIntactWeaponsLighterThan(5.0).ToList();

            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result[0].Name, Is.EqualTo("Épée courte"));
            Assert.That(result[0].IsBroken, Is.False);
            Assert.That(result[0].Weight, Is.LessThan(5.0));
        }

        [Test]
        public void GetBeneficialPotionsWithMinDoses_2_ReturnsHealingAndStrengthOnly()
        {
            var result = _queries.GetBeneficialPotionsWithMinDoses(2).ToList();

            Assert.That(result, Has.Count.EqualTo(2));
            Assert.That(
                result.Select(p => p.Kind),
                Is.EquivalentTo(new[] { PotionKind.Healing, PotionKind.Strength }));
            Assert.That(result.All(p => !p.IsHarmful && p.Doses >= 2), Is.True);
        }

        #endregion

        #region Projection

        [Test]
        public void GetTreasureNames_ReturnsAllFiveTreasureNamesIncludingDuplicate()
        {
            var result = _queries.GetTreasureNames().ToList();

            Assert.That(result, Has.Count.EqualTo(5));
            Assert.That(
                result,
                Is.EquivalentTo(new[] { "Rubis", "Rubis", "Pièce d'or", "Couronne royale", "Émeraude ancienne" }));
        }

        [Test]
        public void GetLegendaryTreasureSummaries_ReturnsOnlyRoyalCrown()
        {
            var result = _queries.GetLegendaryTreasureSummaries().ToList();

            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result[0], Is.EqualTo(("Couronne royale", 1200)));
        }

        [Test]
        public void FlattenInventories_CombinesAllItemsFromMultipleInventories()
        {
            var first = new MyInventory(new Key());
            var second = new MyInventory(new Treasure("Saphir", 250, TreasureRarity.Rare));
            var extra = new MyInventory(new Potion(PotionKind.Healing, 5, 1));
            second.MoveItemFrom(extra);

            var flattened = InventoryQueries.FlattenInventories([first, second]).ToList();

            Assert.That(flattened, Has.Count.EqualTo(3));
            Assert.That(flattened[0], Is.InstanceOf<Key>());
            Assert.That(flattened[1], Is.InstanceOf<Treasure>());
            Assert.That(flattened[2], Is.InstanceOf<Potion>());
        }

        [Test]
        public void GetDistinctItemTypeNames_ReturnsDistinctClassNames()
        {
            var result = _queries.GetDistinctItemTypeNames().ToList();

            Assert.That(
                result,
                Is.EquivalentTo(new[]
                {
                    nameof(Treasure),
                    nameof(Potion),
                    nameof(Weapon),
                    nameof(Key)
                }));
        }

        #endregion

        #region Tri

        [Test]
        public void GetTreasuresOrderedByValueDescending_OrdersFromMostToLeastValuable()
        {
            var result = _queries.GetTreasuresOrderedByValueDescending()
                .Select(t => t.Value)
                .ToList();

            Assert.That(result, Is.EqualTo(new[] { 1200, 350, 150, 40, 20 }));
        }

        [Test]
        public void GetTreasuresOrderedByRarityThenName_OrdersByRarityEnumThenName()
        {
            var result = _queries.GetTreasuresOrderedByRarityThenName()
                .Select(t => (t.Rarity, t.Name))
                .ToList();

            Assert.That(
                result,
                Is.EqualTo(new[]
                {
                    (TreasureRarity.Common, "Pièce d'or"),
                    (TreasureRarity.Common, "Rubis"),
                    (TreasureRarity.Rare, "Émeraude ancienne"),
                    (TreasureRarity.Rare, "Rubis"),
                    (TreasureRarity.Legendary, "Couronne royale")
                }));
        }

        [Test]
        public void GetWeaponsOrderedByDamageDescThenDurabilityAsc_OrdersCorrectly()
        {
            var result = _queries.GetWeaponsOrderedByDamageDescThenDurabilityAsc()
                .Select(w => w.Name)
                .ToList();

            Assert.That(
                result,
                Is.EqualTo(new[] { "Hache à deux mains", "Épée courte", "Dague rouillée" }));
        }

        [Test]
        public void GetTop3MostValuableTreasures_ReturnsThreeHighestValues()
        {
            var result = _queries.GetTop3MostValuableTreasures()
                .Select(t => t.Name)
                .ToList();

            Assert.That(
                result,
                Is.EqualTo(new[] { "Couronne royale", "Émeraude ancienne", "Rubis" }));
        }

        [Test]
        public void GetSecondLightestWeapon_ReturnsShortSword()
        {
            // Poids des armes : Dague rouillée (1.2), Épée courte (3.2), Hache à deux mains (8.5)
            var secondLightest = _queries.GetSecondLightestWeapon();

            Assert.That(secondLightest.Name, Is.EqualTo("Épée courte"));
        }

        #endregion

        #region Agrégation

        [Test]
        public void CountByCategory_ReturnsExpectedCountsForTreasuresPotionsAndWeapons()
        {
            var (treasures, potions, weapons) = _queries.CountByCategory();

            Assert.Multiple(() =>
            {
                Assert.That(treasures, Is.EqualTo(5));
                Assert.That(potions, Is.EqualTo(4));
                Assert.That(weapons, Is.EqualTo(3));
            });
        }

        [Test]
        public void GetTotalTreasureValue_ReturnsSumOfAllTreasures()
        {
            // 150 + 40 + 20 + 1200 + 350 = 1760
            var total = _queries.GetTotalTreasureValue();

            Assert.That(total, Is.EqualTo(1760));
        }

        [Test]
        public void GetAverageCommonTreasureValue_ReturnsAverageOfCommonTreasures()
        {
            // Trésors Common : "Rubis" (40) et "Pièce d'or" (20) -> moyenne = 30
            var average = _queries.GetAverageCommonTreasureValue();

            Assert.That(average, Is.EqualTo(30.0).Within(0.001));
        }

        [Test]
        public void GetWeaponExtremes_ReturnsHeaviestWeightAndHighestDurabilityWeaponName()
        {
            // Poids max : Hache à deux mains (8.5) ; Durabilité max : Épée courte (10)
            var (heaviestWeight, leastDamagedName) = _queries.GetWeaponExtremes();

            Assert.Multiple(() =>
            {
                Assert.That(heaviestWeight, Is.EqualTo(8.5).Within(0.001));
                Assert.That(leastDamagedName, Is.EqualTo("Épée courte"));
            });
        }

        [Test]
        public void GetTotalBeneficialPotionDoses_ExcludesPoisonAndSumsDoses()
        {
            // Healing (3) + Strength (2) + Speed (1) = 6 (Poison avec 2 doses exclu)
            var totalDoses = _queries.GetTotalBeneficialPotionDoses();

            Assert.That(totalDoses, Is.EqualTo(6));
        }

        [Test]
        public void ConcatenateTreasureNamesWithAggregate_MatchesStringJoin()
        {
            var (aggregated, joined, areEqual) = _queries.ConcatenateTreasureNamesWithAggregate();

            Assert.Multiple(() =>
            {
                Assert.That(areEqual, Is.True);
                Assert.That(aggregated, Is.EqualTo(joined));
                Assert.That(
                    aggregated,
                    Is.EqualTo("Rubis, Rubis, Pièce d'or, Couronne royale, Émeraude ancienne"));
            });
        }

        #endregion
        #region Groupement

        [Test]
        public void GroupTreasuresByRarityCount_ReturnsExpectedCountsPerRarity()
        {
            var result = _queries.GroupTreasuresByRarityCount().ToList();

            Assert.That(
                result,
                Is.EquivalentTo(new[]
                {
                    (TreasureRarity.Common, 2),
                    (TreasureRarity.Rare, 2),
                    (TreasureRarity.Legendary, 1)
                }));
        }

        [Test]
        public void GroupPotionsByKindMaxPower_ReturnsMaxPowerForEachPotionKind()
        {
            var result = _queries.GroupPotionsByKindMaxPower().ToList();

            Assert.That(
                result,
                Is.EquivalentTo(new[]
                {
                    (PotionKind.Healing, 6),
                    (PotionKind.Strength, 8),
                    (PotionKind.Speed, 5),
                    (PotionKind.Poison, 7)
                }));
        }

        [Test]
        public void CountItemsByTypeDictionary_ReturnsDictionaryWithCountsByConcreteType()
        {
            var dict = _queries.CountItemsByTypeDictionary();

            Assert.Multiple(() =>
            {
                Assert.That(dict[typeof(Treasure)], Is.EqualTo(5));
                Assert.That(dict[typeof(Potion)], Is.EqualTo(4));
                Assert.That(dict[typeof(Weapon)], Is.EqualTo(3));
                Assert.That(dict[typeof(Key)], Is.EqualTo(2));
            });
        }

        [Test]
        public void GetDuplicateNamedTreasures_ReturnsOnlyTreasuresWithSameNameRepeated()
        {
            var duplicates = _queries.GetDuplicateNamedTreasures().ToList();

            Assert.That(duplicates, Has.Count.EqualTo(1));
            Assert.That(duplicates[0].Key, Is.EqualTo("Rubis"));
            Assert.That(duplicates[0].Count(), Is.EqualTo(2));
        }

        [Test]
        public void GetTotalValueByRarityOrderedDesc_OrdersRaritiesByTotalValueDescending()
        {
            // Legendary: 1200 ; Rare: 150 + 350 = 500 ; Common: 40 + 20 = 60
            var result = _queries.GetTotalValueByRarityOrderedDesc().ToList();

            Assert.That(
                result,
                Is.EqualTo(new[]
                {
                    (TreasureRarity.Legendary, 1200),
                    (TreasureRarity.Rare, 500),
                    (TreasureRarity.Common, 60)
                }));
        }

        #endregion
    }
}