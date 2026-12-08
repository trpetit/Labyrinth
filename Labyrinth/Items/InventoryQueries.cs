using System;
using System.Collections.Generic;
using System.Text;

namespace Labyrinth.Items
{
    /// <summary>
    /// Provides sample inventory data and LINQ queries for Workshop 4, Step 4.
    /// </summary>
    public class InventoryQueries
    {
        /// <summary>
        /// Sample inventory containing varied collectables (treasures, potions, weapons, and keys).
        /// </summary>
        public MyInventory Inventory { get; }

        /// <summary>
        /// Initializes a new instance of <see cref="InventoryQueries"/> with a default sample inventory.
        /// </summary>
        public InventoryQueries()
        {
            Inventory = CreateSampleInventory();
        }

        /// <summary>
        /// Creates an inventory with at least 12 varied items:
        /// 5 treasures (varied rarities and values, two sharing the same name),
        /// 4 potions (varied kinds, including one Poison),
        /// 3 weapons (including one broken), and 2 keys.
        /// </summary>
        public static MyInventory CreateSampleInventory()
        {
            var inventory = new MyInventory();

            ICollectable[] items =
            [
            // 5 Treasures (raretés & valeurs différentes, dont 2 nommés "Rubis")
            new Treasure("Rubis", 150, TreasureRarity.Rare),
            new Treasure("Rubis", 40, TreasureRarity.Common),
            new Treasure("Pièce d'or", 20, TreasureRarity.Common),
            new Treasure("Couronne royale", 1200, TreasureRarity.Legendary),
            new Treasure("Émeraude ancienne", 350, TreasureRarity.Rare),

            // 4 Potions (types différents, dont 1 Poison)
            new Potion(PotionKind.Healing, 6, 3),
            new Potion(PotionKind.Strength, 8, 2),
            new Potion(PotionKind.Speed, 5, 1),
            new Potion(PotionKind.Poison, 7, 2),

            // 3 Weapons (dont 1 cassée : Durability == 0)
            new Weapon("Épée courte", 15, 10, 3.2),
            new Weapon("Hache à deux mains", 35, 5, 8.5),
            new Weapon("Dague rouillée", 8, 0, 1.2),

            // 2 Keys
            new Key(),
            new Key()
            ];

            foreach (var item in items)
            {
                var tempInventory = new MyInventory(item);
                inventory.MoveItemFrom(tempInventory);
            }

            return inventory;
        }

        // =========================================================================
        // 1. FILTRAGE (Where, OfType)
        // =========================================================================

        /// <summary>1. Récupère tous les Treasure de l'inventaire.</summary>
        public IEnumerable<Treasure> GetAllTreasures() =>
            Inventory.Items.OfType<Treasure>();

        /// <summary>2. Récupère les trésors dont la valeur dépasse 100 pièces.</summary>
        public IEnumerable<Treasure> GetTreasuresWorthMoreThan(int minValue = 100) =>
            Inventory.Items
                .OfType<Treasure>()
                .Where(t => t.Value > minValue);

        /// <summary>3. Récupère les armes non cassées dont le poids est inférieur à 5 kg.</summary>
        public IEnumerable<Weapon> GetIntactWeaponsLighterThan(double maxWeight = 5.0) =>
            Inventory.Items
                .OfType<Weapon>()
                .Where(w => !w.IsBroken && w.Weight < maxWeight);

        /// <summary>4. Récupère les potions bénéfiques (non nuisibles) avec au moins 2 doses.</summary>
        public IEnumerable<Potion> GetBeneficialPotionsWithMinDoses(int minDoses = 2) =>
            Inventory.Items
                .OfType<Potion>()
                .Where(p => !p.IsHarmful && p.Doses >= minDoses);

        // =========================================================================
        // 2. PROJECTION (Select, SelectMany)
        // =========================================================================

        /// <summary>1. Obtient la liste des noms de tous les trésors.</summary>
        public IEnumerable<string> GetTreasureNames() =>
            Inventory.Items
                .OfType<Treasure>()
                .Select(t => t.Name);

        /// <summary>2. Obtient une projection des trésors légendaires (nom et valeur).</summary>
        public IEnumerable<(string Name, int Value)> GetLegendaryTreasureSummaries() =>
            Inventory.Items
                .OfType<Treasure>()
                .Where(t => t.Rarity == TreasureRarity.Legendary)
                .Select(t => (t.Name, t.Value));

        /// <summary>3. Obtient, à partir de plusieurs inventaires, la liste à plat de tous leurs objets.</summary>
        public static IEnumerable<ICollectable> FlattenInventories(IEnumerable<MyInventory> inventories) =>
            inventories.SelectMany(inv => inv.Items);

        /// <summary>4. Obtient la liste de tous les types distincts présents dans l'inventaire sous forme de chaînes.</summary>
        public IEnumerable<string> GetDistinctItemTypeNames() =>
            Inventory.Items
                .Select(item => item.GetType().Name)
                .Distinct();

        // =========================================================================
        // 3. TRI (OrderBy, ThenBy, Take/Skip/First)
        // =========================================================================

        /// <summary>1. Trie les trésors par valeur décroissante.</summary>
        public IEnumerable<Treasure> GetTreasuresOrderedByValueDescending() =>
            Inventory.Items
                .OfType<Treasure>()
                .OrderByDescending(t => t.Value);

        /// <summary>2. Trie les trésors par rareté, puis par nom en cas d'égalité.</summary>
        public IEnumerable<Treasure> GetTreasuresOrderedByRarityThenName() =>
            Inventory.Items
                .OfType<Treasure>()
                .OrderBy(t => t.Rarity)
                .ThenBy(t => t.Name);

        /// <summary>3. Trie les armes par dégâts décroissants, puis par durabilité croissante.</summary>
        public IEnumerable<Weapon> GetWeaponsOrderedByDamageDescThenDurabilityAsc() =>
            Inventory.Items
                .OfType<Weapon>()
                .OrderByDescending(w => w.Damage)
                .ThenBy(w => w.Durability);

        /// <summary>4. Récupère les 3 trésors les plus précieux.</summary>
        public IEnumerable<Treasure> GetTop3MostValuableTreasures() =>
            Inventory.Items
                .OfType<Treasure>()
                .OrderByDescending(t => t.Value)
                .Take(3);

        /// <summary>5. Récupère la deuxième arme la plus légère.</summary>
        public Weapon GetSecondLightestWeapon() =>
            Inventory.Items
                .OfType<Weapon>()
                .OrderBy(w => w.Weight)
                .Skip(1)
                .First();

        // =========================================================================
        // 4. AGRÉGATION (Count, Sum, Min/Max, Average, Aggregate)
        // =========================================================================

        /// <summary>1. Compte le nombre d'objets de chaque catégorie (trésors, potions, armes).</summary>
        public (int Treasures, int Potions, int Weapons) CountByCategory()
        {
            var items = Inventory.Items.ToList();
            return (
                Treasures: items.OfType<Treasure>().Count(),
                Potions: items.OfType<Potion>().Count(),
                Weapons: items.OfType<Weapon>().Count()
            );
        }

        /// <summary>2. Calcule la valeur totale des trésors.</summary>
        public int GetTotalTreasureValue() =>
            Inventory.Items
                .OfType<Treasure>()
                .Sum(t => t.Value);

        /// <summary>3. Calcule la valeur moyenne des trésors communs (0 si aucun).</summary>
        public double GetAverageCommonTreasureValue()
        {
            var commonTreasures = Inventory.Items
                .OfType<Treasure>()
                .Where(t => t.Rarity == TreasureRarity.Common)
                .ToList();

            return commonTreasures.Count == 0
                ? 0.0
                : commonTreasures.Average(t => t.Value);
        }

        /// <summary>4. Trouve le poids de l'arme la plus lourde et le nom de l'arme la moins endommagée (durabilité max).</summary>
        public (double HeaviestWeight, string? LeastDamagedWeaponName) GetWeaponExtremes()
        {
            var weapons = Inventory.Items.OfType<Weapon>().ToList();
            if (weapons.Count == 0)
            {
                return (0.0, null);
            }

            var heaviestWeight = weapons.Max(w => w.Weight);
            var leastDamaged = weapons.MaxBy(w => w.Durability);

            return (heaviestWeight, leastDamaged?.Name);
        }

        /// <summary>5. Calcule le nombre total de doses de potions bénéfiques.</summary>
        public int GetTotalBeneficialPotionDoses() =>
            Inventory.Items
                .OfType<Potion>()
                .Where(p => !p.IsHarmful)
                .Sum(p => p.Doses);

        /// <summary>6. Concatène les noms des trésors séparés par des virgules via Aggregate, et compare avec string.Join.</summary>
        public (string Aggregated, string Joined, bool AreEqual) ConcatenateTreasureNamesWithAggregate()
        {
            var names = Inventory.Items
                .OfType<Treasure>()
                .Select(t => t.Name)
                .ToList();

            var aggregated = names.Count == 0
                ? string.Empty
                : names.Aggregate((acc, name) => $"{acc}, {name}");

            var joined = string.Join(", ", names);

            return (aggregated, joined, aggregated == joined);
        }

        // =========================================================================
        // 5. GROUPEMENT (GroupBy, ToLookup, ToDictionary)
        // =========================================================================

        /// <summary>1. Groupe les trésors par rareté et retourne la rareté et le nombre d'éléments.</summary>
        public IEnumerable<(TreasureRarity Rarity, int Count)> GroupTreasuresByRarityCount() =>
            Inventory.Items
                .OfType<Treasure>()
                .GroupBy(t => t.Rarity)
                .Select(g => (Rarity: g.Key, Count: g.Count()));

        /// <summary>2. Groupe les potions par type et calcule la puissance maximale pour chaque groupe.</summary>
        public IEnumerable<(PotionKind Kind, int MaxPower)> GroupPotionsByKindMaxPower() =>
            Inventory.Items
                .OfType<Potion>()
                .GroupBy(p => p.Kind)
                .Select(g => (Kind: g.Key, MaxPower: g.Max(p => p.Power)));

        /// <summary>3. Groupe tous les objets par type et retourne un Dictionary<Type, int> du nombre d'objets par type.</summary>
        public Dictionary<Type, int> CountItemsByTypeDictionary() =>
            Inventory.Items
                .GroupBy(item => item.GetType())
                .ToDictionary(g => g.Key, g => g.Count());

        /// <summary>4. Groupe les trésors par nom et ne garde que ceux apparaissant plusieurs fois.</summary>
        public IEnumerable<IGrouping<string, Treasure>> GetDuplicateNamedTreasures() =>
            Inventory.Items
                .OfType<Treasure>()
                .GroupBy(t => t.Name)
                .Where(g => g.Count() > 1);

        /// <summary>5. Obtient, pour chaque rareté, la valeur totale des trésors triée par valeur totale décroissante.</summary>
        public IEnumerable<(TreasureRarity Rarity, int TotalValue)> GetTotalValueByRarityOrderedDesc() =>
            Inventory.Items
                .OfType<Treasure>()
                .GroupBy(t => t.Rarity)
                .Select(g => (Rarity: g.Key, TotalValue: g.Sum(t => t.Value)))
                .OrderByDescending(x => x.TotalValue);
    }
}
