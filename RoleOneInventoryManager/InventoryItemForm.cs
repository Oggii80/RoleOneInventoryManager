using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RoleOneInventoryManager
{
    public partial class InventoryItemForm : Form
    {
        /// The inventory item being created or edited
        public InventoryItem InventoryItem { get; private set; }
        /// Constructor for adding a new item
        public InventoryItemForm()
        {
            InitializeComponent();
            InventoryItem = new InventoryItem();
            this.Text = "Add Inventory Item";
        }

        /// Constructor for editing an existing item
        public InventoryItemForm(InventoryItem item)
        {
            InitializeComponent();
            InventoryItem = item;
            this.Text = "Edit Inventory Item";

            // Populate fields with existing data
            LoadItemData();
        }
        /// Load existing item data into form fields
        private void LoadItemData()
        {
            txtSKU.Text = InventoryItem.SKU;
            txtName.Text = InventoryItem.Name;
            txtCategory.Text = InventoryItem.Category;
            numCurrentStock.Value = InventoryItem.CurrentStock;
            numReorderPoint.Value = InventoryItem.ReorderPoint;
            txtUnitCost.Text = InventoryItem.UnitCost.ToString("F2");
            txtSupplier.Text = InventoryItem.Supplier;
        }
        /// Validate and save form data when OK is clicked
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (this.DialogResult == DialogResult.OK)
            {
                // Validate required fields
                if (string.IsNullOrWhiteSpace(txtSKU.Text))
                {
                    MessageBox.Show("SKU is required.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Name is required.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                    return;
                }

                // Validate unit cost
                if (!decimal.TryParse(txtUnitCost.Text, out decimal unitCost) || unitCost < 0)
                {
                    MessageBox.Show("Please enter a valid unit cost.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                    return;
                }

                // Save data to the InventoryItem object
                InventoryItem.SKU = txtSKU.Text.Trim();
                InventoryItem.Name = txtName.Text.Trim();
                InventoryItem.Category = txtCategory.Text.Trim();
                InventoryItem.CurrentStock = (int)numCurrentStock.Value;
                InventoryItem.ReorderPoint = (int)numReorderPoint.Value;
                InventoryItem.UnitCost = unitCost;
                InventoryItem.Supplier = txtSupplier.Text.Trim();
            }

            base.OnFormClosing(e);
        }
    }
}