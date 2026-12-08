using System;
using System.Collections.Generic;
using System.Text;

namespace Labyrinth.Items
{
    public class Weapon : ICollectable
    {
        /// <summary>
        /// Creates a weapon.
        /// </summary>
        /// <param name="name">The weapon's name.</param>
        /// <param name="damage">Its damage; must be positive.</param>
        /// <param name="durability">Its remaining durability; must be zero or more.</param>
        /// <param name="weight">Its weight in kilograms; must be finite and positive.</param>
        /// <exception cref="ArgumentException"><paramref name="name"/> is null or empty.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A numeric value is outside its valid range.</exception>
        public Weapon(string name, int damage, int durability, double weight)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("The weapon name cannot be null or empty.", nameof(name));
            }

            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(damage);
            ArgumentOutOfRangeException.ThrowIfNegative(durability);

            if (!double.IsFinite(weight) || weight <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(weight), "Weight must be finite and positive.");
            }

            Name = name;
            Damage = damage;
            Durability = durability;
            Weight = weight;
        }

        /// <summary>
        /// Gets the weapon's name.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the weapon's damage.
        /// </summary>
        public int Damage { get; }

        /// <summary>
        /// Gets the weapon's remaining durability.
        /// </summary>
        public int Durability { get; private set; }

        /// <summary>
        /// Gets the weapon's weight in kilograms.
        /// </summary>
        public double Weight { get; }

        /// <summary>
        /// Gets whether the weapon is broken.
        /// </summary>
        public bool IsBroken => Durability == 0;

        /// <summary>
        /// Uses the weapon, reducing its durability by one.
        /// </summary>
        /// <exception cref="InvalidOperationException">The weapon is broken.</exception>
        public void Use()
        {
            if (IsBroken)
            {
                throw new InvalidOperationException("The weapon is broken.");
            }

            Durability--;
        }

        /// <inheritdoc />
        public override string ToString() =>
            $"Weapon {Name} (Damage {Damage}, Durability {Durability}, {Weight} kg)";
    }
}
