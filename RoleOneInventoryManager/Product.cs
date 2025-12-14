using System;
using System.Collections.Generic;
using System.Text;

namespace RoleOneInventoryManager
{
    /// Represents a finished product that can be manufactured
    /// Contains a Bill of Materials (BOM) listing all required components
    public class Product
    {
        /// Unique identifier for this product (e.g., "BB-08-BASIC")
        public string SKU { get; set; }
        /// Human-readable product name
        public string Name { get; set; }
        /// Bill of Materials - list of all components needed to build this product
        public List<ComponentRequirement> BOM { get; set; }
        /// Default constructor initializes empty BOM
        public Product()
        {
            SKU = string.Empty;
            Name = string.Empty;
            BOM = new List<ComponentRequirement>();
        }
        /// Calculate total materials needed to build a specified quantity of this product
        /// rreturns dictionary mapping each required item to total quantity needed
        public Dictionary<InventoryItem, int> CalculateMaterialsNeeded(int quantity, List<InventoryItem> inventory)
        {
            var materialsNeeded = new Dictionary<InventoryItem, int>();

            // Loop through each component in the BOM
            foreach (var requirement in BOM)
            {
                // Resolve the SKU to the actual inventory item
                var item = requirement.GetItem(inventory);

                if (item != null)
                {
                    // Calculate total needed: quantity per unit × number of units
                    int totalNeeded = requirement.QuantityNeeded * quantity;
                    materialsNeeded[item] = totalNeeded;
                }
            }

            return materialsNeeded;
        }
    }
}
