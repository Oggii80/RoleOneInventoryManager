using RoleOneInventoryManager;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace RoleOneInventoryManager
{
    /// Form for generating shopping lists based on production requirements
    /// Calculates material needs and shows what must be ordered
    public partial class ShoppingListForm : Form
    {
        private List<Product> products;
        private List<InventoryItem> inventory;
        private List<ShoppingListItem> currentShoppingList;
        /// Constructor - receives current products and inventory
        public ShoppingListForm(List<Product> productList, List<InventoryItem> inventoryList)
        {
            InitializeComponent();
            products = productList;
            inventory = inventoryList;
            currentShoppingList = new List<ShoppingListItem>();

            this.Load += ShoppingListForm_Load;
            //I couldn't figure out why my button wasn't working, so I just manually wired it up.
            this.btnCalculate.Click += btnCalculate_Click; 
            this.btnExport.Click += btnExport_Click;       
            this.btnClose.Click += btnClose_Click;
        }
        /// Initialize form when loaded
        private void ShoppingListForm_Load(object sender, EventArgs e)
        {
            SetupShoppingListGrid();
            LoadProducts();
        }
        /// Configure the shopping list DataGridView
        private void SetupShoppingListGrid()
        {
            dgvShoppingList.AutoGenerateColumns = false;
            dgvShoppingList.AllowUserToAddRows = false;
            dgvShoppingList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvShoppingList.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Component",
                Width = 200,
                ReadOnly = true,
                Name = "Component"
            });

            dgvShoppingList.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Qty Needed",
                Width = 100,
                ReadOnly = true,
                Name = "QtyNeeded"
            });

            dgvShoppingList.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "In Stock",
                Width = 100,
                ReadOnly = true,
                Name = "InStock"
            });

            dgvShoppingList.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "To Order",
                Width = 100,
                ReadOnly = true,
                Name = "ToOrder"
            });

            dgvShoppingList.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Unit Cost",
                Width = 100,
                ReadOnly = true,
                Name = "UnitCost",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });

            dgvShoppingList.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Total Cost",
                Width = 120,
                ReadOnly = true,
                Name = "TotalCost",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });

            dgvShoppingList.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Supplier",
                Width = 150,
                ReadOnly = true,
                Name = "Supplier"
            });
        }
        /// Populate the products dropdown
        private void LoadProducts()
        {
            cmbProducts.DisplayMember = "Name";
            cmbProducts.ValueMember = "SKU";
            cmbProducts.DataSource = products;

            if (products.Count > 0)
            {
                cmbProducts.SelectedIndex = 0;
            }
        }
        /// Calculate materials needed when button is clicked
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (cmbProducts.SelectedItem == null)
            {
                MessageBox.Show("Please select a product.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedProduct = cmbProducts.SelectedItem as Product;
            int quantity = (int)numQuantityToBuild.Value;

            // Calculate materials needed
            var materialsNeeded = selectedProduct.CalculateMaterialsNeeded(quantity, inventory);

            // Build shopping list
            currentShoppingList.Clear();
            foreach (var kvp in materialsNeeded)
            {
                var item = kvp.Key;
                var needed = kvp.Value;

                currentShoppingList.Add(new ShoppingListItem(item, needed));
            }

            // Display results
            RefreshShoppingListGrid();
            UpdateTotalCost();
        }
        /// Refresh the shopping list grid display
        private void RefreshShoppingListGrid()
        {
            dgvShoppingList.Rows.Clear();

            foreach (var listItem in currentShoppingList)
            {
                int rowIndex = dgvShoppingList.Rows.Add(
                    listItem.Item.Name,
                    listItem.QuantityNeeded,
                    listItem.CurrentStock,
                    listItem.QuantityToOrder,
                    listItem.Item.UnitCost,
                    listItem.TotalCost,
                    listItem.Item.Supplier
                );

                // Color code rows based on stock status
                var row = dgvShoppingList.Rows[rowIndex];
                if (listItem.QuantityToOrder == 0)
                {
                    // Have enough stock - green
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                }
                else if (listItem.CurrentStock > 0)
                {
                    // Partial stock - yellow
                    row.DefaultCellStyle.BackColor = Color.Yellow;
                }
                else
                {
                    // No stock - red
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                }
            }
        }

        /// Update the total cost label
        private void UpdateTotalCost()
        {
            decimal totalCost = currentShoppingList.Sum(item => item.TotalCost);
            lblTotalCost.Text = $"Total Order Cost: {totalCost:C2}";
        }
        /// Export shopping list to text file
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (currentShoppingList.Count == 0) //First, we ensure that something is actually in the shopping list
            {
                MessageBox.Show("Please calculate a shopping list first.", "No Data",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var saveDialog = new SaveFileDialog //opens up the save file dialog
            {
                Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                DefaultExt = "txt",
                FileName = $"ShoppingList_{DateTime.Now:yyyyMMdd_HHmmss}.txt" //Gives a structured file-name format so that files in the save-directory are consistent and easy to look up in case of audits
            };

            if (saveDialog.ShowDialog() == DialogResult.OK) //Once the user selects okay, this creates the actual text file
            {
                try
                {
                    using (StreamWriter writer = new StreamWriter(saveDialog.FileName))
                    {
                        var product = cmbProducts.SelectedItem as Product;
                        writer.WriteLine("ROLE ONE FLIGHT SIMULATION");
                        writer.WriteLine("Shopping List");
                        writer.WriteLine("=" + new string('=', 60));
                        writer.WriteLine($"Product: {product.Name}");
                        writer.WriteLine($"Quantity to Build: {numQuantityToBuild.Value}");
                        writer.WriteLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                        writer.WriteLine("=" + new string('=', 60));
                        writer.WriteLine();

                        writer.WriteLine($"{"Component",-30} {"Needed",8} {"Stock",8} {"Order",8} {"Unit $",10} {"Total $",12} {"Supplier",-20}");
                        writer.WriteLine(new string('-', 110));

                        foreach (var item in currentShoppingList)
                        {
                            writer.WriteLine($"{item.Item.Name,-30} {item.QuantityNeeded,8} {item.CurrentStock,8} {item.QuantityToOrder,8} {item.Item.UnitCost,10:C2} {item.TotalCost,12:C2} {item.Item.Supplier,-20}");
                        }

                        writer.WriteLine(new string('-', 110));
                        writer.WriteLine($"{"TOTAL ORDER COST:",82} {currentShoppingList.Sum(i => i.TotalCost),12:C2}");
                    }

                    //Gives a nice little confirmation to the user
                    MessageBox.Show($"Shopping list saved to:\n{saveDialog.FileName}", "Export Successful",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving file: {ex.Message}", "Export Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close(); //closes the form
        }
    }
}
