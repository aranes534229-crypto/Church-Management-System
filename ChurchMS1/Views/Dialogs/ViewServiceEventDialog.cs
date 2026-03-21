using ChurchMS1.Models;
using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace ChurchMS1.Views.Dialogs
{
    public partial class ViewServiceEventDialog : Form
    {
        public ViewServiceEventDialog(ServiceEventItem item)
        {
            InitializeComponent();

            // Match ViewStaffDialog button styling
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.BackColor = Color.Transparent;
            btnClose.ForeColor = Color.White;
            btnClose.FlatAppearance.BorderColor = Color.White;
            btnClose.FlatAppearance.BorderSize = 2;
            btnClose.Click += (s, e) => this.Close();

            Bind(item);
        }

        private void Bind(ServiceEventItem item)
        {
            var today = DateTime.Today;
            var effective = item.GetEffectivePrice(today);

            lblIdValue.Text = item.Id.ToString(CultureInfo.InvariantCulture);
            lblNameValue.Text = item.Name ?? "-";
            lblCategoryValue.Text = item.Category ?? "-";
            lblStatusValue.Text = item.Status ?? "-";

            lblBasePriceValue.Text = item.BasePrice.ToString("0.00", CultureInfo.InvariantCulture);
            lblEffectivePriceValue.Text = effective.ToString("0.00", CultureInfo.InvariantCulture);

            lblEventDateValue.Text = item.EventDate.HasValue
                ? item.EventDate.Value.ToString("MM/dd/yyyy")
                : "N/A";

            lblPromoEnabledValue.Text = item.PromotionEnabled ? "Yes" : "No";
            lblDiscountTypeValue.Text = string.IsNullOrWhiteSpace(item.DiscountType) ? "-" : item.DiscountType;
            lblDiscountValueValue.Text = item.DiscountValue.ToString(CultureInfo.InvariantCulture);

            lblPromoStartValue.Text = item.PromoStartDate.HasValue
                ? item.PromoStartDate.Value.ToString("MM/dd/yyyy")
                : "N/A";

            lblPromoEndValue.Text = item.PromoEndDate.HasValue
                ? item.PromoEndDate.Value.ToString("MM/dd/yyyy")
                : "N/A";

            lblPromoActiveValue.Text = item.IsPromotionActive(today) ? "Yes" : "No";
        }

        private void ViewServiceEventDialog_Load(object sender, EventArgs e)
        {

        }

        private void ViewServiceEventDialog_Load_1(object sender, EventArgs e)
        {

        }
    }
}
