using System;

namespace InventoryPro_Before
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inventoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();

            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbNew = new System.Windows.Forms.ToolStripButton();
            this.tsbOpen = new System.Windows.Forms.ToolStripButton();
            this.tsbSave = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbPrint = new System.Windows.Forms.ToolStripButton();

            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabInventory = new System.Windows.Forms.TabPage();
            this.tabOrders = new System.Windows.Forms.TabPage();
            this.tabSuppliers = new System.Windows.Forms.TabPage();
            this.tabReports = new System.Windows.Forms.TabPage();

            this.grpSearch = new System.Windows.Forms.GroupBox();
            this.lblItemName = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblStockLte = new System.Windows.Forms.Label();
            this.txtStockFilter = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();

            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSupplier = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpdated = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatusCol = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.btnFirst = new System.Windows.Forms.Button();
            this.btnPrev = new System.Windows.Forms.Button();
            this.lblPage = new System.Windows.Forms.Label();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnLast = new System.Windows.Forms.Button();

            this.grpDetails = new System.Windows.Forms.GroupBox();
            this.lblDtlName = new System.Windows.Forms.Label();
            this.txtDtlName = new System.Windows.Forms.TextBox();
            this.lblDtlCat = new System.Windows.Forms.Label();
            this.cmbDtlCat = new System.Windows.Forms.ComboBox();
            this.lblDtlQty = new System.Windows.Forms.Label();
            this.txtDtlQty = new System.Windows.Forms.TextBox();
            this.lblDtlPrice = new System.Windows.Forms.Label();
            this.txtDtlPrice = new System.Windows.Forms.TextBox();
            this.lblDtlSupplier = new System.Windows.Forms.Label();
            this.cmbDtlSupplier = new System.Windows.Forms.ComboBox();
            this.lblDtlNotes = new System.Windows.Forms.Label();
            this.txtDtlNotes = new System.Windows.Forms.TextBox();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.chkTaxable = new System.Windows.Forms.CheckBox();
            this.radWarehouseA = new System.Windows.Forms.RadioButton();
            this.radWarehouseB = new System.Windows.Forms.RadioButton();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            this.grpSummary = new System.Windows.Forms.GroupBox();
            this.lblTotalItems = new System.Windows.Forms.Label();
            this.lblLowStock = new System.Windows.Forms.Label();
            this.lblOutOfStock = new System.Windows.Forms.Label();
            this.lblTotalValue = new System.Windows.Forms.Label();

            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.tsslReady = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslDb = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslTime = new System.Windows.Forms.ToolStripStatusLabel();

            // ── MenuStrip ──────────────────────────────────────────────────
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                fileToolStripMenuItem, editToolStripMenuItem, viewToolStripMenuItem,
                inventoryToolStripMenuItem, reportsToolStripMenuItem,
                toolsToolStripMenuItem, helpToolStripMenuItem });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.fileToolStripMenuItem.Text = "File";
            this.editToolStripMenuItem.Text = "Edit";
            this.viewToolStripMenuItem.Text = "View";
            this.inventoryToolStripMenuItem.Text = "Inventory";
            this.reportsToolStripMenuItem.Text = "Reports";
            this.toolsToolStripMenuItem.Text = "Tools";
            this.helpToolStripMenuItem.Text = "Help";

            // ── ToolStrip ──────────────────────────────────────────────────
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                tsbNew, tsbOpen, tsbSave, toolStripSeparator1, tsbPrint });
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Size = new System.Drawing.Size(800, 25);
            this.tsbNew.Text = "New";
            this.tsbOpen.Text = "Open";
            this.tsbSave.Text = "Save";
            this.tsbPrint.Text = "Print";

            // ── TabControl ────────────────────────────────────────────────
            this.tabControl1.Location = new System.Drawing.Point(0, 52);
            this.tabControl1.Size = new System.Drawing.Size(800, 490);
            this.tabControl1.TabPages.Add(tabInventory);
            this.tabControl1.TabPages.Add(tabOrders);
            this.tabControl1.TabPages.Add(tabSuppliers);
            this.tabControl1.TabPages.Add(tabReports);
            this.tabInventory.Text = "Inventory";
            this.tabOrders.Text = "Purchase Orders";
            this.tabSuppliers.Text = "Suppliers";
            this.tabReports.Text = "Reports";

            // ── Search GroupBox ────────────────────────────────────────────
            this.grpSearch.Text = "Search & Filter";
            this.grpSearch.Location = new System.Drawing.Point(6, 6);
            this.grpSearch.Size = new System.Drawing.Size(780, 48);

            this.lblItemName.Text = "Item Name:";
            this.lblItemName.Location = new System.Drawing.Point(8, 20);
            this.lblItemName.AutoSize = true;

            this.txtSearch.Location = new System.Drawing.Point(72, 17);
            this.txtSearch.Size = new System.Drawing.Size(110, 20);

            this.lblCategory.Text = "Category:";
            this.lblCategory.Location = new System.Drawing.Point(195, 20);
            this.lblCategory.AutoSize = true;

            this.cmbCategory.Location = new System.Drawing.Point(248, 17);
            this.cmbCategory.Size = new System.Drawing.Size(90, 21);
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Items.AddRange(new object[] { "-- Select --", "Electronics", "Furniture", "Stationery", "Tools" });
            this.cmbCategory.SelectedIndex = 0;

            this.lblStatus.Text = "Status:";
            this.lblStatus.Location = new System.Drawing.Point(355, 20);
            this.lblStatus.AutoSize = true;

            this.cmbStatus.Location = new System.Drawing.Point(395, 17);
            this.cmbStatus.Size = new System.Drawing.Size(80, 21);
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Items.AddRange(new object[] { "All", "Active", "Inactive" });
            this.cmbStatus.SelectedIndex = 0;

            this.lblStockLte.Text = "Stock <=";
            this.lblStockLte.Location = new System.Drawing.Point(490, 20);
            this.lblStockLte.AutoSize = true;

            this.txtStockFilter.Text = "10";
            this.txtStockFilter.Location = new System.Drawing.Point(545, 17);
            this.txtStockFilter.Size = new System.Drawing.Size(40, 20);

            this.btnSearch.Text = "Search";
            this.btnSearch.Location = new System.Drawing.Point(598, 15);
            this.btnSearch.Size = new System.Drawing.Size(70, 23);

            this.btnClear.Text = "Clear";
            this.btnClear.Location = new System.Drawing.Point(672, 15);
            this.btnClear.Size = new System.Drawing.Size(55, 23);

            this.grpSearch.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblItemName, txtSearch, lblCategory, cmbCategory,
                lblStatus, cmbStatus, lblStockLte, txtStockFilter,
                btnSearch, btnClear });

            // ── DataGridView ───────────────────────────────────────────────
            this.dataGridView1.Location = new System.Drawing.Point(6, 62);
            this.dataGridView1.Size = new System.Drawing.Size(580, 340);
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.RowHeadersVisible = false;

            this.colId.HeaderText = "ID"; this.colId.Name = "colId"; this.colId.FillWeight = 50;
            this.colName.HeaderText = "Item Name"; this.colName.Name = "colName";
            this.colCat.HeaderText = "Category"; this.colCat.Name = "colCat"; this.colCat.FillWeight = 80;
            this.colQty.HeaderText = "Qty In Stock"; this.colQty.Name = "colQty"; this.colQty.FillWeight = 60;
            this.colPrice.HeaderText = "Unit Price"; this.colPrice.Name = "colPrice"; this.colPrice.FillWeight = 65;
            this.colSupplier.HeaderText = "Supplier"; this.colSupplier.Name = "colSupplier";
            this.colUpdated.HeaderText = "Last Updated"; this.colUpdated.Name = "colUpdated"; this.colUpdated.FillWeight = 75;
            this.colStatusCol.HeaderText = "Status"; this.colStatusCol.Name = "colStatusCol"; this.colStatusCol.FillWeight = 70;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                colId, colName, colCat, colQty, colPrice, colSupplier, colUpdated, colStatusCol });

            // ── Pagination ────────────────────────────────────────────────
            this.btnFirst.Text = "|<"; this.btnFirst.Location = new System.Drawing.Point(9, 408); this.btnFirst.Size = new System.Drawing.Size(30, 23);
            this.btnPrev.Text = "<";  this.btnPrev.Location  = new System.Drawing.Point(41, 408); this.btnPrev.Size  = new System.Drawing.Size(30, 23);
            this.lblPage.Text = "Page 1 of 4"; this.lblPage.Location = new System.Drawing.Point(76, 412); this.lblPage.AutoSize = true;
            this.btnNext.Text = ">";  this.btnNext.Location  = new System.Drawing.Point(148, 408); this.btnNext.Size  = new System.Drawing.Size(30, 23);
            this.btnLast.Text = ">|"; this.btnLast.Location  = new System.Drawing.Point(180, 408); this.btnLast.Size  = new System.Drawing.Size(30, 23);

            // ── Details GroupBox ──────────────────────────────────────────
            this.grpDetails.Text = "Item Details";
            this.grpDetails.Location = new System.Drawing.Point(594, 62);
            this.grpDetails.Size = new System.Drawing.Size(178, 310);

            this.lblDtlName.Text = "Item Name:"; this.lblDtlName.Location = new System.Drawing.Point(6, 18); this.lblDtlName.AutoSize = true;
            this.txtDtlName.Location = new System.Drawing.Point(6, 32); this.txtDtlName.Size = new System.Drawing.Size(162, 20);

            this.lblDtlCat.Text = "Category:"; this.lblDtlCat.Location = new System.Drawing.Point(6, 58); this.lblDtlCat.AutoSize = true;
            this.cmbDtlCat.Location = new System.Drawing.Point(6, 72); this.cmbDtlCat.Size = new System.Drawing.Size(162, 21);
            this.cmbDtlCat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDtlCat.Items.AddRange(new object[] { "Electronics", "Furniture", "Stationery", "Tools" });

            this.lblDtlQty.Text = "Qty:"; this.lblDtlQty.Location = new System.Drawing.Point(6, 100); this.lblDtlQty.AutoSize = true;
            this.txtDtlQty.Location = new System.Drawing.Point(6, 114); this.txtDtlQty.Size = new System.Drawing.Size(75, 20);

            this.lblDtlPrice.Text = "Price ($):"; this.lblDtlPrice.Location = new System.Drawing.Point(88, 100); this.lblDtlPrice.AutoSize = true;
            this.txtDtlPrice.Location = new System.Drawing.Point(88, 114); this.txtDtlPrice.Size = new System.Drawing.Size(80, 20);

            this.lblDtlSupplier.Text = "Supplier:"; this.lblDtlSupplier.Location = new System.Drawing.Point(6, 140); this.lblDtlSupplier.AutoSize = true;
            this.cmbDtlSupplier.Location = new System.Drawing.Point(6, 154); this.cmbDtlSupplier.Size = new System.Drawing.Size(162, 21);
            this.cmbDtlSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDtlSupplier.Items.AddRange(new object[] { "TechDist Inc", "FurnCo Ltd", "OfficeDepot" });

            this.lblDtlNotes.Text = "Notes:"; this.lblDtlNotes.Location = new System.Drawing.Point(6, 180); this.lblDtlNotes.AutoSize = true;
            this.txtDtlNotes.Location = new System.Drawing.Point(6, 194); this.txtDtlNotes.Size = new System.Drawing.Size(162, 42);
            this.txtDtlNotes.Multiline = true;

            this.chkActive.Text = "Active"; this.chkActive.Location = new System.Drawing.Point(6, 242); this.chkActive.AutoSize = true; this.chkActive.Checked = true;
            this.chkTaxable.Text = "Taxable"; this.chkTaxable.Location = new System.Drawing.Point(66, 242); this.chkTaxable.AutoSize = true;
            this.radWarehouseA.Text = "Warehouse A"; this.radWarehouseA.Location = new System.Drawing.Point(6, 260); this.radWarehouseA.AutoSize = true;
            this.radWarehouseB.Text = "Warehouse B"; this.radWarehouseB.Location = new System.Drawing.Point(80, 260); this.radWarehouseB.AutoSize = true; this.radWarehouseB.Checked = true;

            this.btnSave.Text = "Save";     this.btnSave.Location   = new System.Drawing.Point(6, 282);  this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnNew.Text = "New";       this.btnNew.Location    = new System.Drawing.Point(87, 282);  this.btnNew.Size  = new System.Drawing.Size(75, 23);
            this.btnDelete.Text = "Delete"; this.btnDelete.Location = new System.Drawing.Point(20, 308); this.btnDelete.Size = new System.Drawing.Size(60, 23);
            this.btnCancel.Text = "Cancel"; this.btnCancel.Location = new System.Drawing.Point(84, 308); this.btnCancel.Size = new System.Drawing.Size(60, 23);

            this.grpDetails.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblDtlName, txtDtlName, lblDtlCat, cmbDtlCat,
                lblDtlQty, txtDtlQty, lblDtlPrice, txtDtlPrice,
                lblDtlSupplier, cmbDtlSupplier, lblDtlNotes, txtDtlNotes,
                chkActive, chkTaxable, radWarehouseA, radWarehouseB,
                btnSave, btnNew, btnDelete, btnCancel });

            // ── Summary GroupBox ──────────────────────────────────────────
            this.grpSummary.Text = "Summary";
            this.grpSummary.Location = new System.Drawing.Point(594, 380);
            this.grpSummary.Size = new System.Drawing.Size(178, 80);

            this.lblTotalItems.Text  = "Total Items:  38";    this.lblTotalItems.Location  = new System.Drawing.Point(8, 18); this.lblTotalItems.AutoSize = true;
            this.lblLowStock.Text    = "Low Stock:    6";      this.lblLowStock.Location    = new System.Drawing.Point(8, 34); this.lblLowStock.AutoSize = true; this.lblLowStock.ForeColor = System.Drawing.Color.Red;
            this.lblOutOfStock.Text  = "Out of Stock: 2";      this.lblOutOfStock.Location  = new System.Drawing.Point(8, 50); this.lblOutOfStock.AutoSize = true; this.lblOutOfStock.ForeColor = System.Drawing.Color.Red;
            this.lblTotalValue.Text  = "Total Value:  $24,891"; this.lblTotalValue.Location = new System.Drawing.Point(8, 64); this.lblTotalValue.AutoSize = true;

            this.grpSummary.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblTotalItems, lblLowStock, lblOutOfStock, lblTotalValue });

            // ── Add everything to tab page ────────────────────────────────
            this.tabInventory.Controls.AddRange(new System.Windows.Forms.Control[] {
                grpSearch, dataGridView1,
                btnFirst, btnPrev, lblPage, btnNext, btnLast,
                grpDetails, grpSummary });

            // ── StatusStrip ───────────────────────────────────────────────
            this.tsslReady.Text = "Ready"; this.tsslReady.Spring = true; this.tsslReady.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tsslUser.Text  = "User: admin"; this.tsslUser.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.tsslDb.Text    = "DB: inventory.mdb"; this.tsslDb.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.tsslTime.Text  = DateTime.Now.ToString("dd/MM/yyyy HH:mm"); this.tsslTime.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { tsslReady, tsslUser, tsslDb, tsslTime });

            // ── Form ──────────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 570);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.statusStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Text = "InventoryPro v2.1 - [Main Database]";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        }

        // ── Control declarations ───────────────────────────────────────────
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem, editToolStripMenuItem,
            viewToolStripMenuItem, inventoryToolStripMenuItem, reportsToolStripMenuItem,
            toolsToolStripMenuItem, helpToolStripMenuItem;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbNew, tsbOpen, tsbSave, tsbPrint;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabInventory, tabOrders, tabSuppliers, tabReports;
        private System.Windows.Forms.GroupBox grpSearch, grpDetails, grpSummary;
        private System.Windows.Forms.Label lblItemName, lblCategory, lblStatus, lblStockLte,
            lblDtlName, lblDtlCat, lblDtlQty, lblDtlPrice, lblDtlSupplier, lblDtlNotes,
            lblPage, lblTotalItems, lblLowStock, lblOutOfStock, lblTotalValue;
        private System.Windows.Forms.TextBox txtSearch, txtStockFilter, txtDtlName,
            txtDtlQty, txtDtlPrice, txtDtlNotes;
        private System.Windows.Forms.ComboBox cmbCategory, cmbStatus, cmbDtlCat, cmbDtlSupplier;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId, colName, colCat,
            colQty, colPrice, colSupplier, colUpdated, colStatusCol;
        private System.Windows.Forms.Button btnSearch, btnClear, btnFirst, btnPrev,
            btnNext, btnLast, btnSave, btnNew, btnDelete, btnCancel;
        private System.Windows.Forms.CheckBox chkActive, chkTaxable;
        private System.Windows.Forms.RadioButton radWarehouseA, radWarehouseB;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel tsslReady, tsslUser, tsslDb, tsslTime;
    }
}
