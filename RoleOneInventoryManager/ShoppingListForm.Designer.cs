namespace RoleOneInventoryManager
{
    partial class ShoppingListForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label1 = new Label();
            cmbProducts = new ComboBox();
            label2 = new Label();
            numQuantityToBuild = new NumericUpDown();
            btnCalculate = new Button();
            dgvShoppingList = new DataGridView();
            lblTotalCost = new Label();
            btnExport = new Button();
            btnClose = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantityToBuild).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvShoppingList).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(dgvShoppingList);
            panel1.Location = new Point(17, 68);
            panel1.Name = "panel1";
            panel1.Size = new Size(847, 425);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 19);
            label1.Name = "label1";
            label1.Size = new Size(86, 15);
            label1.TabIndex = 1;
            label1.Text = "Select Product:";
            // 
            // cmbProducts
            // 
            cmbProducts.FormattingEnabled = true;
            cmbProducts.Location = new Point(123, 16);
            cmbProducts.Name = "cmbProducts";
            cmbProducts.Size = new Size(121, 23);
            cmbProducts.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(248, 19);
            label2.Name = "label2";
            label2.Size = new Size(100, 15);
            label2.TabIndex = 3;
            label2.Text = "Quantity to Build:";
            // 
            // numQuantityToBuild
            // 
            numQuantityToBuild.Location = new Point(345, 20);
            numQuantityToBuild.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantityToBuild.Name = "numQuantityToBuild";
            numQuantityToBuild.Size = new Size(120, 23);
            numQuantityToBuild.TabIndex = 4;
            numQuantityToBuild.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(483, 20);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(163, 23);
            btnCalculate.TabIndex = 5;
            btnCalculate.Text = "Calculate Materials Needed";
            btnCalculate.UseVisualStyleBackColor = true;
            // 
            // dgvShoppingList
            // 
            dgvShoppingList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvShoppingList.Dock = DockStyle.Fill;
            dgvShoppingList.Location = new Point(0, 0);
            dgvShoppingList.Name = "dgvShoppingList";
            dgvShoppingList.Size = new Size(847, 425);
            dgvShoppingList.TabIndex = 0;
            // 
            // lblTotalCost
            // 
            lblTotalCost.AutoSize = true;
            lblTotalCost.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalCost.Location = new Point(649, 496);
            lblTotalCost.Name = "lblTotalCost";
            lblTotalCost.Size = new Size(215, 25);
            lblTotalCost.TabIndex = 6;
            lblTotalCost.Text = "Total Order Cost: $0.00";
            // 
            // btnExport
            // 
            btnExport.Location = new Point(37, 520);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(116, 23);
            btnExport.TabIndex = 7;
            btnExport.Text = "Export to Text File";
            btnExport.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(169, 520);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 23);
            btnClose.TabIndex = 8;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // ShoppingListForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 561);
            Controls.Add(btnClose);
            Controls.Add(btnExport);
            Controls.Add(lblTotalCost);
            Controls.Add(btnCalculate);
            Controls.Add(numQuantityToBuild);
            Controls.Add(label2);
            Controls.Add(cmbProducts);
            Controls.Add(label1);
            Controls.Add(panel1);
            Name = "ShoppingListForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Shopping List Generator";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numQuantityToBuild).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvShoppingList).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private ComboBox cmbProducts;
        private Label label2;
        private NumericUpDown numQuantityToBuild;
        private Button btnCalculate;
        private DataGridView dgvShoppingList;
        private Label lblTotalCost;
        private Button btnExport;
        private Button btnClose;
    }
}