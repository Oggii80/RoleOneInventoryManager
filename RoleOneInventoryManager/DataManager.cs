using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using Newtonsoft.Json;

namespace RoleOneInventoryManager
{
    /// Handles all data persistence operations for inventory and products
    /// Uses JSON files for simple, human-readable storage
    public static class DataManager
    {
        // File paths for data storage
        private static readonly string inventoryPath = "inventory.json";
        private static readonly string productsPath = "products.json";

        /// Load all inventory items from JSON file
        /// If file doesn't exist, creates it with seed data
        /// returns list of all inventory items
        public static List<InventoryItem> LoadInventory()
        {
            try
            {
                // Check if inventory file exists
                if (!File.Exists(inventoryPath))
                {
                    // Create seed data on first run
                    var seedData = CreateSeedInventory();
                    SaveInventory(seedData);
                    return seedData;
                }

                // Read and deserialize JSON file
                string json = File.ReadAllText(inventoryPath);
                var inventory = JsonConvert.DeserializeObject<List<InventoryItem>>(json);

                return inventory ?? new List<InventoryItem>();
            }
            catch (Exception ex)
            {
                // Log error and return empty list to prevent crash
                Console.WriteLine($"Error loading inventory: {ex.Message}");
                return new List<InventoryItem>();
            }
        }
        /// Save inventory items to JSON file
        public static void SaveInventory(List<InventoryItem> items)
        {
            try
            {
                // Serialize with indentation for readability
                string json = JsonConvert.SerializeObject(items, Formatting.Indented);
                File.WriteAllText(inventoryPath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving inventory: {ex.Message}");
                throw; // Re-throw so UI can handle it
            }
        }
        /// Load all products from JSON file
        /// If file doesn't exist, creates empty file
        /// returns a list of all products
        public static List<Product> LoadProducts()
        {
            try
            {
                // Check if products file exists
                if (!File.Exists(productsPath))
                {
                    // Create empty products list on first run
                    var emptyList = new List<Product>();
                    SaveProducts(emptyList);
                    return emptyList;
                }

                // Read and deserialize JSON file
                string json = File.ReadAllText(productsPath);
                var products = JsonConvert.DeserializeObject<List<Product>>(json);

                return products ?? new List<Product>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading products: {ex.Message}");
                return new List<Product>();
            }
        }
        /// Save products to JSON file
        public static void SaveProducts(List<Product> products)
        {
            try
            {
                // Serialize with indentation for readability
                string json = JsonConvert.SerializeObject(products, Formatting.Indented);
                File.WriteAllText(productsPath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving products: {ex.Message}");
                throw; // Re-throw so UI can handle it
            }
        }
        /// Create initial seed data for inventory on first run
        /// Includes common flight sim components
        /// returns a list of initial inventory items
        private static List<InventoryItem> CreateSeedInventory()
        {
            return new List<InventoryItem>
            {
                new InventoryItem
                {
                    SKU = "ACR-1212-125",
                    Name = "Acrylic Sheet 12x12x1/8\"",
                    CurrentStock = 10,
                    ReorderPoint = 3,
                    UnitCost = 8.50m,
                    Supplier = "TAP Plastics",
                    Category = "Materials"
                },
                new InventoryItem
                {
                    SKU = "SW-CHMX-RED",
                    Name = "Cherry MX Red Switch",
                    CurrentStock = 50,
                    ReorderPoint = 20,
                    UnitCost = 0.65m,
                    Supplier = "DigiKey",
                    Category = "Electronics"
                },
                new InventoryItem
                {
                    SKU = "BTN-LED-16MM",
                    Name = "LED Illuminated Push Button 16mm",
                    CurrentStock = 30,
                    ReorderPoint = 12,
                    UnitCost = 2.25m,
                    Supplier = "DigiKey",
                    Category = "Electronics"
                },
                new InventoryItem
                {
                    SKU = "MCU-LEONARDO",
                    Name = "Arduino Leonardo Compatible",
                    CurrentStock = 5,
                    ReorderPoint = 2,
                    UnitCost = 18.00m,
                    Supplier = "Amazon",
                    Category = "Electronics"
                },
                new InventoryItem
                {
                    SKU = "CABLE-USB-B",
                    Name = "USB Cable Type-B 6ft",
                    CurrentStock = 8,
                    ReorderPoint = 3,
                    UnitCost = 4.50m,
                    Supplier = "Amazon",
                    Category = "Cables"
                },
                new InventoryItem
                {
                    SKU = "HW-M3-10MM",
                    Name = "M3 Screw 10mm (Pack of 100)",
                    CurrentStock = 5,
                    ReorderPoint = 2,
                    UnitCost = 6.00m,
                    Supplier = "McMaster-Carr",
                    Category = "Hardware"
                },
                new InventoryItem
                {
                    SKU = "WIRE-22AWG-BK",
                    Name = "Wire 22AWG Black (per foot)",
                    CurrentStock = 100,
                    ReorderPoint = 25,
                    UnitCost = 0.15m,
                    Supplier = "DigiKey",
                    Category = "Cables"
                }
            };
        }
    }
}