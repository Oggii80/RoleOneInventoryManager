using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace RoleOneInventoryManager
{
    /// Represents a single component requirement in a product's Bill of Materials
    /// Links a product to the inventory items it needs
    public class ComponentRequirement
    {
        /// SKU of the required inventory item
        public string ItemSKU { get; set; }

        /// How many units of this item are needed to build one unit of the product
        public int QuantityNeeded { get; set; }
        /// Resolve the SKU to an actual InventoryItem object
        /// returns the matching InventoryItem or null if not found
        public InventoryItem GetItem(List<InventoryItem> inventory)
        {
            return inventory.FirstOrDefault(i => i.SKU == ItemSKU);
        }
        /// Default constructor for JSON deserialization
        public ComponentRequirement()
        {
            ItemSKU = string.Empty;
        }
        /// Create a new component requirement with specified values
        public ComponentRequirement(string sku, int quantity)
        {
            ItemSKU = sku;
            QuantityNeeded = quantity;
        }
    }
}