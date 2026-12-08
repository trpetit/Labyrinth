using System;
using System.Collections.Generic;
using System.Text;

namespace Labyrinth.Items
{

    /// <summary>
    /// The rarity of a treasure.
    /// </summary>
    public enum TreasureRarity
    {
        Common,
        Rare,
        Legendary
    }
    public class Treasure : ICollectable
    {
        public Treasure(string name, int value, TreasureRarity rarity)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("The treasure name cannot be null or empty.", nameof(name));
            }

            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);

            if (!Enum.IsDefined(typeof(TreasureRarity), rarity))
            {
                throw new ArgumentException("Invalid treasure rarity.", nameof(rarity));
            }

            Name = name;
            Value = value;
            Rarity = rarity;
        }

        /// <summary>
        /// Gets the treasure's name.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the treasure's value in gold coins.
        /// </summary>
        public int Value { get; }

        /// <summary>
        /// Gets the treasure's rarity.
        /// </summary>
        public TreasureRarity Rarity { get; }

        /// <inheritdoc />
        public override string ToString() => $"Treasure {Name} ({Rarity}, {Value} or)";
    }
}
