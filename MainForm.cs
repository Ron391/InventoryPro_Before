using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace InventoryPro_Before
{
    public partial class MainForm : Form
    {
        private List<InventoryItem> _allItems;
        private List<InventoryItem> _filteredItems;
        private int _currentPage = 1;
        private const int PageSize = 10;

        public MainForm()
        {
            InitializeComponent();
            LoadSampleData();
            BindGrid(_allItems);

            dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;
            btnSearch.Click += BtnSearch_Click;
            btnClear.Click  += BtnClear_Click;
            btnFirst.Click  += (s, e) => GoToPage(1);
            btnPrev.Click   += (s, e) => GoToPage(_currentPage - 1);
            btnNext.Click   += (s, e) => GoToPage(_currentPage + 1);
            btnLast.Click   += (s, e) => GoToPage((int)Math.Ceiling(_filteredItems.Count / (double)PageSize));
            btnSave.Click   += BtnSave_Click;
            btnNew.Click    += BtnNew_Click;
            btnDelete.Click += BtnDelete_Click;
            btnCancel.Click += (s, e) => ClearDetails();
        }

        private void LoadSampleData()
        {
            _allItems = new List<InventoryItem>
            {
                new InventoryItem(1001, "Dell Monitor 24\"",     "Electronics", 12,  249.99m, "TechDist Inc",  new DateTime(2024,3,11), "Active"),
                new InventoryItem(1002, "Office Chair (Black)",  "Furniture",    5,  189.00m, "FurnCo Ltd",    new DateTime(2024,3,9),  "Active"),
                new InventoryItem(1003, "A4 Paper (500 sheets)", "Stationery", 142,    6.50m, "OfficeDepot",   new DateTime(2024,3,10), "Active"),
                new InventoryItem(1004, "USB-C Hub 7-port",      "Electronics",  3,   39.99m, "TechDist Inc",  new DateTime(2024,3,8),  "Low Stock"),
                new InventoryItem(1005, "Standing Desk",         "Furniture",    0,  549.00m, "FurnCo Ltd",    new DateTime(2024,3,7),  "Out of Stock"),
                new InventoryItem(1006, "Stapler (Heavy Duty)",  "Stationery",  28,   12.00m, "OfficeDepot",   new DateTime(2024,3,6),  "Active"),
                new InventoryItem(1007, "Logitech MX Keys",      "Electronics",  7,   99.99m, "TechDist Inc",  new DateTime(2024,3,5),  "Active"),
                new InventoryItem(1008, "Filing Cabinet (3-draw)","Furniture",   2,  210.00m, "FurnCo Ltd",    new DateTime(2024,3,4),  "Low Stock"),
                new InventoryItem(1009, "Whiteboard Markers",    "Stationery",  55,    3.20m, "OfficeDepot",   new DateTime(2024,3,3),  "Active"),
                new InventoryItem(1010, "Power Strip (6-outlet)","Electronics",  9,   22.50m, "TechDist Inc",  new DateTime(2024,3,2),  "Active"),
            };
            _filteredItems = new List<InventoryItem>(_allItems);
        }

        private void BindGrid(List<InventoryItem> items)
        {
            _filteredItems = items;
            _currentPage = 1;
            RefreshGrid();
            UpdateSummary();
        }

        private void RefreshGrid()
        {
            dataGridView1.Rows.Clear();
            int totalPages = Math.Max(1, (int)Math.Ceiling(_filteredItems.Count / (double)PageSize));
            _currentPage = Math.Max(1, Math.Min(_currentPage, totalPages));

            var page = _filteredItems
                .Skip((_currentPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            foreach (var item in page)
            {
                int rowIdx = dataGridView1.Rows.Add(
                    item.Id, item.Name, item.Category,
                    item.Qty, item.Price.ToString("C"),
                    item.Supplier, item.LastUpdated.ToString("dd/MM/yyyy"),
                    item.Status);

                // Colour status cell red if problematic
                if (item.Status == "Low Stock" || item.Status == "Out of Stock")
                    dataGridView1.Rows[rowIdx].Cells["colStatusCol"].Style.ForeColor = Color.Red;
            }

            lblPage.Text = $"Page {_currentPage} of {totalPages}";
        }

        private void GoToPage(int page)
        {
            _currentPage = page;
            RefreshGrid();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            var results = _allItems.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                results = results.Where(i => i.Name.IndexOf(txtSearch.Text, StringComparison.OrdinalIgnoreCase) >= 0);
            if (cmbCategory.SelectedIndex > 0)
                results = results.Where(i => i.Category == cmbCategory.SelectedItem.ToString());
            if (cmbStatus.SelectedIndex > 0)
                results = results.Where(i => i.Status == cmbStatus.SelectedItem.ToString());
            if (int.TryParse(txtStockFilter.Text, out int stockMax))
                results = results.Where(i => i.Qty <= stockMax);
            BindGrid(results.ToList());
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            cmbCategory.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            txtStockFilter.Text = "10";
            BindGrid(new List<InventoryItem>(_allItems));
        }

        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;
            var row = dataGridView1.SelectedRows[0];
            if (!int.TryParse(row.Cells["colId"].Value?.ToString(), out int id)) return;
            var item = _allItems.FirstOrDefault(i => i.Id == id);
            if (item == null) return;
            txtDtlName.Text    = item.Name;
            cmbDtlCat.Text     = item.Category;
            txtDtlQty.Text     = item.Qty.ToString();
            txtDtlPrice.Text   = item.Price.ToString("F2");
            cmbDtlSupplier.Text = item.Supplier;
            chkActive.Checked  = item.Status != "Inactive";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Item saved successfully.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnNew_Click(object sender, EventArgs e) => ClearDetails();

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Delete this item?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                MessageBox.Show("Item deleted.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ClearDetails()
        {
            txtDtlName.Text = "";
            cmbDtlCat.SelectedIndex = -1;
            txtDtlQty.Text = "";
            txtDtlPrice.Text = "";
            cmbDtlSupplier.SelectedIndex = -1;
            txtDtlNotes.Text = "";
            chkActive.Checked = true;
        }

        private void UpdateSummary()
        {
            lblTotalItems.Text  = $"Total Items:  {_allItems.Count}";
            lblLowStock.Text    = $"Low Stock:    {_allItems.Count(i => i.Status == "Low Stock")}";
            lblOutOfStock.Text  = $"Out of Stock: {_allItems.Count(i => i.Status == "Out of Stock")}";
            lblTotalValue.Text  = $"Total Value:  {_allItems.Sum(i => i.Price * i.Qty):C}";
        }
    }
}
