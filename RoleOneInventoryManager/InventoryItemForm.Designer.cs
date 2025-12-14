namespace RoleOneInventoryManager
{
    partial class InventoryItemForm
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtSKU = new TextBox();
            txtName = new TextBox();
            txtCategory = new TextBox();
            numCurrentStock = new NumericUpDown();
            numReorderPoint = new NumericUpDown();
            txtUnitCost = new TextBox();
            txtSupplier = new TextBox();
            btnOK = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numCurrentStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numReorderPoint).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(107, 63);
            label1.Name = "label1";
            label1.Size = new Size(31, 15);
            label1.TabIndex = 0;
            label1.Text = "SKU:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(96, 89);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 1;
            label2.Text = "Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(80, 121);
            label3.Name = "label3";
            label3.Size = new Size(58, 15);
            label3.TabIndex = 2;
            label3.Text = "Category:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(57, 149);
            label4.Name = "label4";
            label4.Size = new Size(82, 15);
            label4.TabIndex = 3;
            label4.Text = "Current Stock:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(57, 178);
            label5.Name = "label5";
            label5.Size = new Size(82, 15);
            label5.TabIndex = 4;
            label5.Text = "Reorder Point:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(80, 208);
            label6.Name = "label6";
            label6.Size = new Size(59, 15);
            label6.TabIndex = 5;
            label6.Text = "Unit Cost:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(86, 234);
            label7.Name = "label7";
            label7.Size = new Size(53, 15);
            label7.TabIndex = 6;
            label7.Text = "Supplier:";
            // 
            // txtSKU
            // 
            txtSKU.Location = new Point(145, 60);
            txtSKU.Name = "txtSKU";
            txtSKU.Size = new Size(100, 23);
            txtSKU.TabIndex = 7;
            // 
            // txtName
            // 
            txtName.Location = new Point(145, 89);
            txtName.Name = "txtName";
            txtName.Size = new Size(100, 23);
            txtName.TabIndex = 8;
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(145, 118);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(100, 23);
            txtCategory.TabIndex = 9;
            // 
            // numCurrentStock
            // 
            numCurrentStock.Location = new Point(145, 147);
            numCurrentStock.Name = "numCurrentStock";
            numCurrentStock.Size = new Size(120, 23);
            numCurrentStock.TabIndex = 10;
            // 
            // numReorderPoint
            // 
            numReorderPoint.Location = new Point(145, 176);
            numReorderPoint.Name = "numReorderPoint";
            numReorderPoint.Size = new Size(120, 23);
            numReorderPoint.TabIndex = 11;
            // 
            // txtUnitCost
            // 
            txtUnitCost.Location = new Point(145, 205);
            txtUnitCost.Name = "txtUnitCost";
            txtUnitCost.Size = new Size(100, 23);
            txtUnitCost.TabIndex = 12;
            // 
            // txtSupplier
            // 
            txtSupplier.Location = new Point(145, 234);
            txtSupplier.Name = "txtSupplier";
            txtSupplier.Size = new Size(100, 23);
            txtSupplier.TabIndex = 13;
            // 
            // btnOK
            // 
            btnOK.DialogResult = DialogResult.OK;
            btnOK.Location = new Point(86, 281);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(75, 23);
            btnOK.TabIndex = 14;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(170, 281);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 15;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // InventoryItemForm
            // 
            AcceptButton = btnOK;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(txtSupplier);
            Controls.Add(txtUnitCost);
            Controls.Add(numReorderPoint);
            Controls.Add(numCurrentStock);
            Controls.Add(txtCategory);
            Controls.Add(txtName);
            Controls.Add(txtSKU);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "InventoryItemForm";
            Text = "Inventory Item";
            ((System.ComponentModel.ISupportInitialize)numCurrentStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)numReorderPoint).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtSKU;
        private TextBox txtName;
        private TextBox txtCategory;
        private NumericUpDown numCurrentStock;
        private NumericUpDown numReorderPoint;
        private TextBox txtUnitCost;
        private TextBox txtSupplier;
        private Button btnOK;
        private Button btnCancel;
    }
}