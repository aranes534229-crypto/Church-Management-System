using ChurchMS1.Models;
using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ChurchMS1.Views.Dialogs
{
    public partial class AddEditServiceEventDialog : Form
    {
        public enum DialogMode { Add, Edit }

        public DialogMode Mode { get; private set; }
        public ServiceEventItem? ResultItem { get; private set; }
        private int _editId;

        // ✅ Parameterless constructor required for designer
        public AddEditServiceEventDialog()
        {
            InitializeComponent();
            Mode = DialogMode.Add;
            _editId = 0;

            InitializeDefaults();
            WireEvents();
            ApplyCategoryRules();
            ApplyPromoRules();
        }

        public AddEditServiceEventDialog(DialogMode mode, ServiceEventItem? item = null)
        {
            InitializeComponent();

            Mode = mode;
            _editId = (mode == DialogMode.Edit && item != null) ? item.Id : 0;

            InitializeDefaults();
            WireEvents();

            if (mode == DialogMode.Edit && item != null)
                LoadItem(item);
            else
                LoadAddDefaults();

            ApplyCategoryRules();
            ApplyPromoRules();
        }

        private void InitializeDefaults()
        {
            // placeholders
            txtBasePrice.PlaceholderText = "0.00";
            txtDiscountValue.PlaceholderText = "0.00";

            // default combo selections if empty
            if (cboDiscountType.Items.Count == 0)
                cboDiscountType.Items.AddRange(new object[] { "Percentage", "Fixed" });

            if (cboStatus.Items.Count == 0)
                cboStatus.Items.AddRange(new object[] { "Active", "Inactive" });

            if (cboDiscountType.Items.Count > 0 && cboDiscountType.SelectedIndex < 0)
                cboDiscountType.SelectedIndex = 0;

            if (cboStatus.Items.Count > 0 && cboStatus.SelectedIndex < 0)
                cboStatus.SelectedIndex = 0;

            // some styling (optional runtime tweaks)
            btnSave.FillColor = Color.FromArgb(140, 90, 255);
            btnSave.ForeColor = Color.White;

            btnCancel.FillColor = Color.FromArgb(45, 30, 70);
            btnCancel.ForeColor = Color.White;
        }

        private void LoadItem(ServiceEventItem item)
        {
            lblTitle.Text = "Edit Service / Event";
            btnSave.Text = "Save";

            txtName.Text = item.Name;

            if (item.Category.Equals("Event", StringComparison.OrdinalIgnoreCase))
                rdoEvent.Checked = true;
            else
                rdoService.Checked = true;

            txtBasePrice.Text = item.BasePrice.ToString("0.00", CultureInfo.InvariantCulture);

            if (item.EventDate.HasValue)
                dtpEventDate.Value = item.EventDate.Value;

            chkPromo.Checked = item.PromotionEnabled;

            cboDiscountType.SelectedItem = item.DiscountType ?? "Percentage";

            txtDiscountValue.Text = item.PromotionEnabled
                ? item.DiscountValue.ToString("0.##", CultureInfo.InvariantCulture)
                : "";

            if (item.PromoStartDate.HasValue) dtpStart.Value = item.PromoStartDate.Value;
            if (item.PromoEndDate.HasValue) dtpEnd.Value = item.PromoEndDate.Value;

            cboStatus.SelectedItem = item.Status ?? "Active";
        }

        private void LoadAddDefaults()
        {
            lblTitle.Text = "Add Service / Event";
            btnSave.Text = "Add";

            rdoService.Checked = true;

            txtBasePrice.Text = "";
            txtDiscountValue.Text = "";

            cboDiscountType.SelectedIndex = 0;
            cboStatus.SelectedIndex = 0;

            dtpStart.Value = DateTime.Today;
            dtpEnd.Value = DateTime.Today;
            dtpEventDate.Value = DateTime.Today;
        }

        private void WireEvents()
        {
            btnCancel.Click += BtnCancel_Click;
            btnSave.Click += BtnSave_Click;

            rdoService.CheckedChanged += Category_CheckedChanged;
            rdoEvent.CheckedChanged += Category_CheckedChanged;

            chkPromo.CheckedChanged += Promo_CheckedChanged;

            txtBasePrice.KeyPress += NumericWithDecimal_KeyPress;
            txtDiscountValue.KeyPress += NumericWithDecimal_KeyPress;
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void Category_CheckedChanged(object? sender, EventArgs e) => ApplyCategoryRules();
        private void Promo_CheckedChanged(object? sender, EventArgs e) => ApplyPromoRules();

        private void ApplyCategoryRules()
        {
            bool isEvent = rdoEvent.Checked;
            lblEventDate.Visible = isEvent;
            dtpEventDate.Visible = isEvent;
        }

        private void ApplyPromoRules()
        {
            bool enabled = chkPromo.Checked;
            cboDiscountType.Enabled = enabled;
            txtDiscountValue.Enabled = enabled;
            dtpStart.Enabled = enabled;
            dtpEnd.Enabled = enabled;

            if (!enabled)
                txtDiscountValue.Text = "";
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            var name = txtName.Text.Trim();
            if (name.Length == 0)
            {
                MessageBox.Show("Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var basePriceText = txtBasePrice.Text.Trim();
            if (string.IsNullOrWhiteSpace(basePriceText))
                basePriceText = "0.00";

            if (!decimal.TryParse(basePriceText, NumberStyles.Number, CultureInfo.InvariantCulture, out var basePrice))
            {
                MessageBox.Show("Base Price must be a valid number (example: 5000.00).", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool promoEnabled = chkPromo.Checked;

            decimal discountValue = 0m;
            if (promoEnabled)
            {
                var discountText = txtDiscountValue.Text.Trim();
                if (string.IsNullOrWhiteSpace(discountText))
                    discountText = "0.00";

                if (!decimal.TryParse(discountText, NumberStyles.Number, CultureInfo.InvariantCulture, out discountValue))
                {
                    MessageBox.Show("Discount Value must be a valid number.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var discountTypeTmp = (cboDiscountType.SelectedItem?.ToString() ?? "Percentage");
                if (string.Equals(discountTypeTmp, "Percentage", StringComparison.OrdinalIgnoreCase))
                {
                    if (discountValue < 0m || discountValue > 100m)
                    {
                        MessageBox.Show("Percentage discount must be between 0 and 100.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                else if (string.Equals(discountTypeTmp, "Fixed", StringComparison.OrdinalIgnoreCase))
                {
                    if (discountValue < 0m)
                    {
                        MessageBox.Show("Fixed discount cannot be negative.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (discountValue > basePrice)
                    {
                        MessageBox.Show("Fixed discount cannot be greater than the Base Price.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                if (dtpEnd.Value.Date < dtpStart.Value.Date)
                {
                    MessageBox.Show("End Date cannot be earlier than Start Date.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            var category = rdoEvent.Checked ? "Event" : "Service";
            var discountType = (cboDiscountType.SelectedItem?.ToString() ?? "Percentage");
            var status = (cboStatus.SelectedItem?.ToString() ?? "Active");

            ResultItem = new ServiceEventItem
            {
                Id = _editId,
                Name = name,
                Category = category,
                BasePrice = basePrice,
                EventDate = rdoEvent.Checked ? dtpEventDate.Value.Date : null,

                PromotionEnabled = promoEnabled,
                DiscountType = discountType,
                DiscountValue = promoEnabled ? discountValue : 0m,
                PromoStartDate = promoEnabled ? dtpStart.Value.Date : null,
                PromoEndDate = promoEnabled ? dtpEnd.Value.Date : null,

                Status = status
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        private static void NumericWithDecimal_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            if (sender is not TextBox tb) return;

            if (char.IsDigit(e.KeyChar)) return;

            if (e.KeyChar == '.' && !tb.Text.Contains(".")) return;

            e.Handled = true;
        }
    }
}