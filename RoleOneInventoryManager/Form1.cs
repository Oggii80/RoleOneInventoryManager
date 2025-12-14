using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace RoleOneInventoryManager
{
    public partial class Form1 : Form
    {
        // Master lists of all data
        private List<InventoryItem> inventory;
        private List<Product> products;

        public Form1()
        {
            InitializeComponent();

            // Load data when form opens
            this.Load += Form1_Load;

            // I decidede to wire these manually because I couldn't figure out why the heck they weren't working
            this.btnAddProduct.Click += btnAddProduct_Click;
            this.btnEditProduct.Click += btnEditProduct_Click;
            this.btnDeleteProduct.Click += btnDeleteProduct_Click;
        }
        /// Load all data from JSON files and populate grids
        private void Form1_Load(object sender, EventArgs e)
        {
            // Load data from files
            inventory = DataManager.LoadInventory();
            products = DataManager.LoadProducts();

            // Setup and populate the grids
            SetupInventoryGrid();
            SetupProductsGrid();

            // Load data into grids
            RefreshInventoryGrid();
            RefreshProductsGrid();
        }
        /// Configure the inventory DataGridView columns and appearance
        private void SetupInventoryGrid()
        {
            dgvInventory.AutoGenerateColumns = false;
            dgvInventory.AllowUserToAddRows = false;
            dgvInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventory.MultiSelect = false;

            /* Define columns manually just to make life a little easier
             * Even though it's a bit repetitive, doing it this way just helps to seat the process in my brain a little better
             */
            dgvInventory.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SKU",
                HeaderText = "SKU",
                Width = 120
            });

            dgvInventory.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Item Name",
                Width = 200
            });

            dgvInventory.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Category",
                HeaderText = "Category",
                Width = 100
            });

            dgvInventory.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CurrentStock",
                HeaderText = "In Stock",
                Width = 80
            });

            dgvInventory.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ReorderPoint",
                HeaderText = "Reorder At",
                Width = 80
            });

            dgvInventory.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UnitCost",
                HeaderText = "Unit Cost",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } // Currency format
            });

            dgvInventory.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Supplier",
                HeaderText = "Supplier",
                Width = 120
            });
        }
        /// Configure the products DataGridView columns and appearance
        private void SetupProductsGrid()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SKU",
                HeaderText = "SKU",
                Width = 150
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Product Name",
                Width = 300
            });

            // Add a column showing number of components in BOM
            var bomCountColumn = new DataGridViewTextBoxColumn
            {
                HeaderText = "Components",
                Width = 100,
                ReadOnly = true,
                Name = "Components"
            };
            dgvProducts.Columns.Add(bomCountColumn);
        }
        /// Reload inventory data into the grid and highlight low stock items
        private void RefreshInventoryGrid()
        {
            dgvInventory.DataSource = null;
            dgvInventory.DataSource = inventory;

            /*If the amount of a certain product drops below acceptable levels, this highlights that row in yellow
             */
            foreach (DataGridViewRow row in dgvInventory.Rows)
            {
                var item = row.DataBoundItem as InventoryItem;
                if (item != null && item.IsLowStock())
                {
                    row.DefaultCellStyle.BackColor = Color.Yellow;
                }
            }
        }
        /// Reload products data into the grid
        private void RefreshProductsGrid()
        {
            dgvProducts.DataSource = null;
            dgvProducts.DataSource = products;

            // Manually populate the BOM count column
            for (int i = 0; i < dgvProducts.Rows.Count; i++)
            {
                var product = products[i];
                dgvProducts.Rows[i].Cells["Components"].Value = product.BOM.Count;
            }
        }

        private void btnAddInventory_Click(object sender, EventArgs e)
        {
            /*If we want to add something to the inventory, this creates a new form for us to fill out
             */
            var addForm = new InventoryItemForm();

            if (addForm.ShowDialog() == DialogResult.OK)
            {
                // Get the new item from the dialog
                var newItem = addForm.InventoryItem;

                // Check for duplicate SKU
                if (inventory.Any(i => i.SKU == newItem.SKU))
                {
                    MessageBox.Show("An item with this SKU already exists!", "Duplicate SKU",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Add to list and save
                inventory.Add(newItem);
                DataManager.SaveInventory(inventory);
                RefreshInventoryGrid();

                MessageBox.Show("Item added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// Open dialog to edit the selected inventory item
        private void btnEditInventory_Click(object sender, EventArgs e)
        {
            // Make sure an item is selected
            if (dgvInventory.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an item to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Get the selected item
            var selectedItem = dgvInventory.SelectedRows[0].DataBoundItem as InventoryItem;

            if (selectedItem != null)
            {
                // Open edit dialog with existing item data
                var editForm = new InventoryItemForm(selectedItem);

                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    // Item is modified in-place, just save and refresh
                    DataManager.SaveInventory(inventory);
                    RefreshInventoryGrid();

                    MessageBox.Show("Item updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        /// Delete the selected inventory item after confirmation
        private void btnDeleteInventory_Click(object sender, EventArgs e)
        {
            // Make sure an item is selected
            if (dgvInventory.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an item to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Get the selected item
            var selectedItem = dgvInventory.SelectedRows[0].DataBoundItem as InventoryItem;

            if (selectedItem != null)
            {
                // Confirm deletion
                var result = MessageBox.Show(
                    $"Are you sure you want to delete '{selectedItem.Name}'?",
                    "Confirm Deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                //if deletion is confirmed, perform the actual deletion.
                if (result == DialogResult.Yes)
                {
                    inventory.Remove(selectedItem);
                    DataManager.SaveInventory(inventory);
                    RefreshInventoryGrid();

                    MessageBox.Show("Item deleted successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        /// Open Product Designer to create a new product
        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            var designerForm = new ProductDesignerForm(inventory);

            if (designerForm.ShowDialog() == DialogResult.OK)
            {
                var newProduct = designerForm.Product;

                // Check for duplicate SKU
                if (products.Any(p => p.SKU == newProduct.SKU))
                {
                    MessageBox.Show("A product with this SKU already exists!", "Duplicate SKU",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Add to list and save
                products.Add(newProduct);
                DataManager.SaveProducts(products);
                RefreshProductsGrid();

                MessageBox.Show("Product added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        /// Open Product Designer to edit selected product
        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedProduct = dgvProducts.SelectedRows[0].DataBoundItem as Product;

            if (selectedProduct != null)
            {
                var designerForm = new ProductDesignerForm(inventory, selectedProduct);

                if (designerForm.ShowDialog() == DialogResult.OK)
                {
                    DataManager.SaveProducts(products);
                    RefreshProductsGrid();

                    MessageBox.Show("Product updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        /// Delete selected product after confirmation
        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedProduct = dgvProducts.SelectedRows[0].DataBoundItem as Product;

            if (selectedProduct != null)
            {
                var result = MessageBox.Show(
                    $"Are you sure you want to delete '{selectedProduct.Name}'?",
                    "Confirm Deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    products.Remove(selectedProduct);
                    DataManager.SaveProducts(products);
                    RefreshProductsGrid();

                    MessageBox.Show("Product deleted successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        /// <summary>
        /// Open Shopping List Generator
        /// </summary>
        private void btnShoppingList_Click(object sender, EventArgs e)
        {
            if (products.Count == 0)
            {
                MessageBox.Show("Please create at least one product first.", "No Products",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var shoppingListForm = new ShoppingListForm(products, inventory);
            shoppingListForm.ShowDialog();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close(); //You could probably get away with this just having the 'X', but I like being able to manually close something.
        }
        /* Allows use to generate a shopping list based on what we need at a given time
         */
        private void shoppingListGeneratorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (products.Count == 0)
            {
                MessageBox.Show("Please create at least one product first.", "No Products",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var shoppingListForm = new ShoppingListForm(products, inventory);
            shoppingListForm.ShowDialog();
        }
    }
}
