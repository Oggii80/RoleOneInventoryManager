using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;


namespace RoleOneInventoryManager
{
    /// Dialog form for creating or editing products with their Bill of Materials
    public partial class ProductDesignerForm : Form
    {
        /// This populates available components based on the master list
        private List<InventoryItem> inventory;

        /// The product being created or edited
        public Product Product { get; private set; }
        /// Constructor for adding a new product
        public ProductDesignerForm(List<InventoryItem> inventoryItems)
        {
            InitializeComponent();
            inventory = inventoryItems;
            Product = new Product();
            this.Text = "Add Product";

            this.Load += ProductDesignerForm_Load;
            this.btnAddComponent.Click += btnAddComponent_Click;      
            this.btnRemoveComponent.Click += btnRemoveComponent_Click;
        }

        /// Constructor for editing an existing product
        public ProductDesignerForm(List<InventoryItem> inventoryItems, Product product)
        {
            InitializeComponent();
            inventory = inventoryItems;
            Product = product;
            this.Text = "Edit Product";

            this.Load += ProductDesignerForm_Load;
            this.btnAddComponent.Click += btnAddComponent_Click;      // ADD THIS
            this.btnRemoveComponent.Click += btnRemoveComponent_Click;
        }
        /// Initialize form when it loads
        private void ProductDesignerForm_Load(object sender, EventArgs e)
        {
            SetupBOMGrid();
            LoadAvailableComponents();
            LoadProductData();
        }
        /// Configure the BOM DataGridView
        private void SetupBOMGrid()
        {
            dgvBOM.AutoGenerateColumns = false;
            dgvBOM.AllowUserToAddRows = false;
            dgvBOM.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvBOM.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "SKU",
                Width = 120,
                ReadOnly = true,
                Name = "SKU"
            });

            dgvBOM.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Component Name",
                Width = 250,
                ReadOnly = true,
                Name = "Name"
            });

            dgvBOM.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Quantity",
                Width = 80,
                ReadOnly = true,
                Name = "Quantity"
            });
        }

        /// Populate the available components list
        private void LoadAvailableComponents()
        {
            lstAvailableComponents.DisplayMember = "Name";
            lstAvailableComponents.ValueMember = "SKU";
            lstAvailableComponents.DataSource = inventory;
        }
        /// Load existing product data if editing
        private void LoadProductData()
        {
            txtProductSKU.Text = Product.SKU;
            txtProductName.Text = Product.Name;
            RefreshBOMGrid();
        }
        /// Refresh the BOM grid display
        private void RefreshBOMGrid()
        {
            dgvBOM.Rows.Clear();

            foreach (var requirement in Product.BOM)
            {
                var item = requirement.GetItem(inventory);
                if (item != null)
                {
                    dgvBOM.Rows.Add(item.SKU, item.Name, requirement.QuantityNeeded);
                }
            }
        }
        /// Add selected component to BOM
        private void btnAddComponent_Click(object sender, EventArgs e)
        {
            if (lstAvailableComponents.SelectedItem == null)
            {
                MessageBox.Show("Please select a component to add.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedItem = lstAvailableComponents.SelectedItem as InventoryItem;
            int quantity = (int)numQuantity.Value;

            // Check if component already exists in BOM
            var existing = Product.BOM.FirstOrDefault(r => r.ItemSKU == selectedItem.SKU);

            if (existing != null)
            {
                // Update quantity if already exists
                existing.QuantityNeeded += quantity;
                MessageBox.Show($"Updated quantity for {selectedItem.Name}", "Quantity Updated",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                // Add new component requirement
                Product.BOM.Add(new ComponentRequirement(selectedItem.SKU, quantity));
            }

            RefreshBOMGrid();
        }
        /// Remove selected component from BOM
        private void btnRemoveComponent_Click(object sender, EventArgs e)
        {
            if (dgvBOM.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a component to remove.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int selectedIndex = dgvBOM.SelectedRows[0].Index;
            Product.BOM.RemoveAt(selectedIndex);
            RefreshBOMGrid();
        }
        /// Validate and save product when form closes
        protected override void OnFormClosing(FormClosingEventArgs e) //Using protected override makes sure that 
                                                                      //we can validate data -BEFORE- closing the actual
                                                                      //form.  It's a sort of protective mechanism that 
                                                                      //allows us to avoid any errors that might be made
                                                                      //by simply cancelling instead of saving the data
        {
            if (this.DialogResult == DialogResult.OK)
            {
                // Validate required fields
                if (string.IsNullOrWhiteSpace(txtProductSKU.Text))
                {
                    MessageBox.Show("Product SKU is required.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtProductName.Text))
                {
                    MessageBox.Show("Product Name is required.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                    return;
                }

                if (Product.BOM.Count == 0)
                {
                    MessageBox.Show("Product must have at least one component in the BOM.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                    return;
                }

                // Save product data
                Product.SKU = txtProductSKU.Text.Trim();
                Product.Name = txtProductName.Text.Trim();
            }

            base.OnFormClosing(e);
        }
    }
}