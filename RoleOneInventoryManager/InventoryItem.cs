using System;
using System.Collections.Generic;
using System.Text;

namespace RoleOneInventoryManager
{
   
    /// Represents a raw material or component in inventory
    /// Used for tracking stock levels and costs of individual items
    public class InventoryItem
    {
      
        /// Unique identifier for this inventory item (e.g., "ACR-1212-125")
       public string SKU { get; set; }

       
        /// Human-readable name of the item
       public string Name { get; set; }

        
        /// Current quantity in stock
        public int CurrentStock { get; set; }

        /// Minimum stock level before reorder warning appears
        public int ReorderPoint { get; set; }

        
        /// Cost per unit in USD
        public decimal UnitCost { get; set; }


        /// Where this item is purchased from
        public string Supplier { get; set; }

        /// Category for organization (Electronics, Hardware, Materials, etc.)
        public string Category { get; set; }

        /// Check if current stock is at or below reorder point
        /// returns "True" if stock is low and needs reordering
        public bool IsLowStock()
        {
            return CurrentStock <= ReorderPoint;
        }

        /// Default constructor for JSON deserialization
        public InventoryItem()
        {
            SKU = string.Empty;
            Name = string.Empty;
            Supplier = string.Empty;
            Category = string.Empty;
        }
    }
}