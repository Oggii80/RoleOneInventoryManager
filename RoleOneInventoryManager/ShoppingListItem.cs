using System;
using System.Collections.Generic;
using System.Text;

namespace RoleOneInventoryManager
{
    /// Represents a single line item in a shopping list
    /// Calculates the gap between what's needed and what's in stock
    public class ShoppingListItem
    {
        /// The inventory item that needs to be ordered
        public InventoryItem Item { get; set; }

        /// Total quantity needed for the production run
        public int QuantityNeeded { get; set; }
        /// How much is currently in stock
        public int CurrentStock { get; set; }
        /// How much needs to be ordered (Needed - Stock, minimum 0)
        public int QuantityToOrder { get; set; }
        /// Total cost to purchase the required quantity (QuantityToOrder × UnitCost)
        public decimal TotalCost { get; set; }
        /// Default constructor
        public ShoppingListItem()
        {
        }
        /// Create a shopping list item with automatic calculations
        public ShoppingListItem(InventoryItem item, int quantityNeeded)
        {
            Item = item;
            QuantityNeeded = quantityNeeded;
            CurrentStock = item.CurrentStock;

            // Calculate deficit - can't order negative quantities
            QuantityToOrder = quantityNeeded > CurrentStock ? quantityNeeded - CurrentStock : 0;

            // Calculate total cost for what needs to be ordered
            TotalCost = QuantityToOrder * item.UnitCost;
        }
    }
}