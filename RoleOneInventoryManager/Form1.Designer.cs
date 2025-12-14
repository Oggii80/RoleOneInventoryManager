namespace RoleOneInventoryManager
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            panel1 = new Panel();
            btnDeleteInventory = new Button();
            btnEditInventory = new Button();
            btnAddInventory = new Button();
            dgvInventory = new DataGridView();
            tabPage2 = new TabPage();
            panel2 = new Panel();
            btnDeleteProduct = new Button();
            btnEditProduct = new Button();
            btnAddProduct = new Button();
            dgvProducts = new DataGridView();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            toolsToolStripMenuItem = new ToolStripMenuItem();
            shoppingListGeneratorToolStripMenuItem = new ToolStripMenuItem();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventory).BeginInit();
            tabPage2.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 24);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(984, 537);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(panel1);
            tabPage1.Controls.Add(dgvInventory);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(976, 509);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Inventory";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnDeleteInventory);
            panel1.Controls.Add(btnEditInventory);
            panel1.Controls.Add(btnAddInventory);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(3, 456);
            panel1.Name = "panel1";
            panel1.Size = new Size(970, 50);
            panel1.TabIndex = 1;
            // 
            // btnDeleteInventory
            // 
            btnDeleteInventory.Location = new Point(189, 15);
            btnDeleteInventory.Name = "btnDeleteInventory";
            btnDeleteInventory.Size = new Size(75, 23);
            btnDeleteInventory.TabIndex = 2;
            btnDeleteInventory.Text = "Delete Item";
            btnDeleteInventory.UseVisualStyleBackColor = true;
            btnDeleteInventory.Click += btnDeleteInventory_Click;
            // 
            // btnEditInventory
            // 
            btnEditInventory.Location = new Point(108, 15);
            btnEditInventory.Name = "btnEditInventory";
            btnEditInventory.Size = new Size(75, 23);
            btnEditInventory.TabIndex = 1;
            btnEditInventory.Text = "Edit Item";
            btnEditInventory.UseVisualStyleBackColor = true;
            btnEditInventory.Click += btnEditInventory_Click;
            // 
            // btnAddInventory
            // 
            btnAddInventory.Location = new Point(27, 15);
            btnAddInventory.Name = "btnAddInventory";
            btnAddInventory.Size = new Size(75, 23);
            btnAddInventory.TabIndex = 0;
            btnAddInventory.Text = "Add Item";
            btnAddInventory.UseVisualStyleBackColor = true;
            btnAddInventory.Click += btnAddInventory_Click;
            // 
            // dgvInventory
            // 
            dgvInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInventory.Dock = DockStyle.Fill;
            dgvInventory.Location = new Point(3, 3);
            dgvInventory.Name = "dgvInventory";
            dgvInventory.Size = new Size(970, 503);
            dgvInventory.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(panel2);
            tabPage2.Controls.Add(dgvProducts);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(976, 509);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Products";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnDeleteProduct);
            panel2.Controls.Add(btnEditProduct);
            panel2.Controls.Add(btnAddProduct);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(3, 456);
            panel2.Name = "panel2";
            panel2.Size = new Size(970, 50);
            panel2.TabIndex = 1;
            // 
            // btnDeleteProduct
            // 
            btnDeleteProduct.Location = new Point(180, 17);
            btnDeleteProduct.Name = "btnDeleteProduct";
            btnDeleteProduct.Size = new Size(99, 23);
            btnDeleteProduct.TabIndex = 2;
            btnDeleteProduct.Text = "Delete Product";
            btnDeleteProduct.UseVisualStyleBackColor = true;
            // 
            // btnEditProduct
            // 
            btnEditProduct.Location = new Point(93, 17);
            btnEditProduct.Name = "btnEditProduct";
            btnEditProduct.Size = new Size(81, 23);
            btnEditProduct.TabIndex = 1;
            btnEditProduct.Text = "Edit Product";
            btnEditProduct.UseVisualStyleBackColor = true;
            // 
            // btnAddProduct
            // 
            btnAddProduct.Location = new Point(5, 17);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(82, 23);
            btnAddProduct.TabIndex = 0;
            btnAddProduct.Text = "Add Product";
            btnAddProduct.UseVisualStyleBackColor = true;
            // 
            // dgvProducts
            // 
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.Location = new Point(3, 3);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.Size = new Size(970, 503);
            dgvProducts.TabIndex = 0;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, toolsToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(984, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "File";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(180, 22);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // toolsToolStripMenuItem
            // 
            toolsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { shoppingListGeneratorToolStripMenuItem });
            toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            toolsToolStripMenuItem.Size = new Size(47, 20);
            toolsToolStripMenuItem.Text = "Tools";
            // 
            // shoppingListGeneratorToolStripMenuItem
            // 
            shoppingListGeneratorToolStripMenuItem.Name = "shoppingListGeneratorToolStripMenuItem";
            shoppingListGeneratorToolStripMenuItem.Size = new Size(201, 22);
            shoppingListGeneratorToolStripMenuItem.Text = "Shopping List Generator";
            shoppingListGeneratorToolStripMenuItem.Click += shoppingListGeneratorToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 561);
            Controls.Add(tabControl1);
            Controls.Add(menuStrip1);
            Name = "Form1";
            Text = "Role One Inventory Manager";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvInventory).EndInit();
            tabPage2.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Panel panel1;
        private Button btnEditInventory;
        private Button btnDeleteInventory;
        private Button btnAddInventory;
        private DataGridView dgvInventory;
        private Panel panel2;
        private Button btnDeleteProduct;
        private Button btnEditProduct;
        private Button btnAddProduct;
        private DataGridView dgvProducts;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem toolsToolStripMenuItem;
        private ToolStripMenuItem shoppingListGeneratorToolStripMenuItem;
    }
}
