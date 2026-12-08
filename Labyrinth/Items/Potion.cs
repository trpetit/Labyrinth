using System;
using System.Collections.Generic;
using System.Text;

namespace Labyrinth.Items
{

    /// <summary>
    /// The rarity of a treasure.
    /// </summary>
    public enum PotionKind
    {
        Healing,
        Strength,
        Speed,
        Poison
    }
    public class Potion : ICollectable
    {
        private int doses;

        /// <summary>
        /// Creates a potion.
        /// </summary>
        /// <param name="kind">The kind of potion.</param>
        /// <param name="power">Its power, from 1 to 10.</param>
        /// <param name="doses">Its initial number of doses  at least 1.</param>
        /// <exception cref="ArgumentException"><paramref name="kind"/> is invalid.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="power"/> is outside 1–10, or <paramref name="doses"/> is less than 1.</exception>
        public Potion(PotionKind kind, int power, int doses)
        {
            if (!Enum.IsDefined(typeof(PotionKind), kind))
            {
                throw new ArgumentException("Invalid potion kind.", nameof(kind));
            }

            if (power < 1 || power > 10)
            {
                throw new ArgumentOutOfRangeException(nameof(power), "Power must be between 1 and 10.");
            }

            if (doses < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(doses), "A potion must have at least one dose when created.");
            }

            Kind = kind;
            Power = power;
            this.doses = doses;
        }

        /// <summary>
        /// Gets the potion's kind.
        /// </summary>
        public PotionKind Kind { get; }

        /// <summary>
        /// Gets the potion's power.
        /// </summary>
        public int Power { get; }

        /// <summary>
        /// Gets or sets the number of remaining doses. Zero means the potion is empty.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">The value is negative.</exception>
        public int Doses
        {
            get => doses;
            set
            {
                ArgumentOutOfRangeException.ThrowIfNegative(value);
                doses = value;
            }
        }

        /// <summary>
        /// Gets whether this potion is harmful.
        /// </summary>
        public bool IsHarmful => Kind == PotionKind.Poison;

        /// <summary>
        /// Consumes one dose.
        /// </summary>
        /// <exception cref="InvalidOperationException">No doses remain.</exception>
        public void Drink()
        {
            if (Doses == 0)
            {
                throw new InvalidOperationException("The potion has no doses remaining.");
            }

            Doses--;
        }

        /// <inheritdoc />
        public override string ToString() => $"Potion {Kind} (Power {Power}, {Doses} doses)";
    }
}