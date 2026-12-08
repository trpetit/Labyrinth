using System.Linq;

namespace Labyrinth.Items
{
    /// <summary>
    /// Inventory of collectable items for rooms and players.
    /// </summary>
    /// <param name="item">Optional initial item in the inventory.</param>
    public abstract class Inventory(ICollectable? item = null)
    {
        protected List<ICollectable> _items = item is null
            ? new List<ICollectable>()
            : new List<ICollectable> { item };

        /// <summary>
        /// True if the inventory contains at least one item, false otherwise.
        /// </summary>
        public bool HasItems => _items.Count > 0;

        /// <summary>
        /// Gets the types of the items in the inventory.
        /// </summary>
        public IEnumerable<Type> ItemTypes =>
            _items.Select(item => item.GetType());

        /// <summary>
        /// Gets the items in the inventory.
        /// </summary>
        public IEnumerable<ICollectable> Items => _items;

        /// <summary>
        /// Moves the item at the specified index from another inventory into this one.
        /// </summary>
        /// <param name="from">The inventory from which the item is taken.</param>
        /// <param name="nth">The zero-based index of the item to move.</param>
        /// <exception cref="ArgumentNullException"><paramref name="from"/> is null.</exception>
        /// <exception cref="InvalidOperationException"><paramref name="from"/> is empty.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="nth"/> is not a valid item index.</exception>
        public void MoveItemFrom(Inventory from, int nth = 0)
        {
            ArgumentNullException.ThrowIfNull(from);

            if (from._items.Count == 0)
            {
                throw new InvalidOperationException("No item to take from the source inventory.");
            }

            if (nth < 0 || nth >= from._items.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(nth));
            }

            if (ReferenceEquals(this, from))
            {
                return;
            }

            _items.Add(from._items[nth]);
            from._items.RemoveAt(nth);
        }

        /// <summary>
        /// Swaps all items between this inventory and another one.
        /// </summary>
        /// <param name="other">The inventory to swap items with.</param>
        /// <exception cref="ArgumentNullException"><paramref name="other"/> is null.</exception>
        public void SwapItems(Inventory other)
        {
            ArgumentNullException.ThrowIfNull(other);

            if (ReferenceEquals(this, other))
            {
                return;
            }

            (_items, other._items) = (other._items, _items);
        }
    }
}