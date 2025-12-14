namespace RoleOneInventoryManager
{
    partial class ProductDesignerForm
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
            txtProductSKU = new TextBox();
            txtProductName = new TextBox();
            panel1 = new Panel();
            panel2 = new Panel();
            label3 = new Label();
            label4 = new Label();
            lstAvailableComponents = new ListBox();
            dgvBOM = new DataGridView();
            btnAddComponent = new Button();
            btnRemoveComponent = new Button();
            numQuantity = new NumericUpDown();
            btnSave = new Button();
            btnCancel = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBOM).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(280, 83);
            label1.Name = "label1";
            label1.Size = new Size(87, 15);
            label1.TabIndex = 0;
            label1.Text = "Product Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(280, 53);
            label2.Name = "label2";
            label2.Size = new Size(76, 15);
            label2.TabIndex = 1;
            label2.Text = "Product SKU:";
            // 
            // txtProductSKU
            // 
            txtProductSKU.Location = new Point(373, 53);
            txtProductSKU.Name = "txtProductSKU";
            txtProductSKU.Size = new Size(100, 23);
            txtProductSKU.TabIndex = 2;
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(373, 80);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(100, 23);
            txtProductName.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.Controls.Add(lstAvailableComponents);
            panel1.Location = new Point(31, 53);
            panel1.Name = "panel1";
            panel1.Size = new Size(231, 364);
            panel1.TabIndex = 4;
            // 
            // panel2
            // 
            panel2.Controls.Add(dgvBOM);
            panel2.Location = new Point(539, 53);
            panel2.Name = "panel2";
            panel2.Size = new Size(231, 364);
            panel2.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(81, 28);
            label3.Name = "label3";
            label3.Size = new Size(127, 15);
            label3.TabIndex = 6;
            label3.Text = "Available Components";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(621, 28);
            label4.Name = "label4";
            label4.Size = new Size(88, 15);
            label4.TabIndex = 7;
            label4.Text = "Bill of Materials";
            // 
            // lstAvailableComponents
            // 
            lstAvailableComponents.Dock = DockStyle.Fill;
            lstAvailableComponents.FormattingEnabled = true;
            lstAvailableComponents.Location = new Point(0, 0);
            lstAvailableComponents.Name = "lstAvailableComponents";
            lstAvailableComponents.Size = new Size(231, 364);
            lstAvailableComponents.TabIndex = 0;
            // 
            // dgvBOM
            // 
            dgvBOM.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBOM.Dock = DockStyle.Fill;
            dgvBOM.Location = new Point(0, 0);
            dgvBOM.Name = "dgvBOM";
            dgvBOM.Size = new Size(231, 364);
            dgvBOM.TabIndex = 0;
            // 
            // btnAddComponent
            // 
            btnAddComponent.Location = new Point(368, 139);
            btnAddComponent.Name = "btnAddComponent";
            btnAddComponent.Size = new Size(89, 23);
            btnAddComponent.TabIndex = 8;
            btnAddComponent.Text = "Add -->";
            btnAddComponent.UseVisualStyleBackColor = true;
            // 
            // btnRemoveComponent
            // 
            btnRemoveComponent.Location = new Point(368, 197);
            btnRemoveComponent.Name = "btnRemoveComponent";
            btnRemoveComponent.Size = new Size(84, 23);
            btnRemoveComponent.TabIndex = 9;
            btnRemoveComponent.Text = "<-- Remove";
            btnRemoveComponent.UseVisualStyleBackColor = true;
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(353, 168);
            numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(120, 23);
            numQuantity.TabIndex = 10;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnSave
            // 
            btnSave.DialogResult = DialogResult.OK;
            btnSave.Location = new Point(307, 396);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 11;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(415, 400);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // ProductDesignerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(numQuantity);
            Controls.Add(btnRemoveComponent);
            Controls.Add(btnAddComponent);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(txtProductName);
            Controls.Add(txtProductSKU);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ProductDesignerForm";
            Text = "ProductDesignerForm";
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBOM).EndInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtProductSKU;
        private TextBox txtProductName;
        private Panel panel1;
        private ListBox lstAvailableComponents;
        private Panel panel2;
        private Label label3;
        private Label label4;
        private DataGridView dgvBOM;
        private Button btnAddComponent;
        private Button btnRemoveComponent;
        private NumericUpDown numQuantity;
        private Button btnSave;
        private Button btnCancel;
    }
}