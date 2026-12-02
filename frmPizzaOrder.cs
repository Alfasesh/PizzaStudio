using System;
using System.Drawing;
using System.Windows.Forms;

namespace PizzaStudioDesign
{
    public partial class frmPizzaOrder : Form
    {
        private bool _IsArabic = false;

        public frmPizzaOrder()
        {
            InitializeComponent();
            ApplyVisualStyle();

            UpDateSize();
            UpDateToppings();
            UpDateCrust();
            UpdateTotalPrice();
        }


        // ==================== Appearance ====================

        private void ApplyVisualStyle()
        {
            UiStyle.Round(pnlHeader, 15);
            UiStyle.Round(btnCreatePizza, 8);
            UiStyle.Round(pnlIndicator, 2);
            UiStyle.Round(btnMenu, 8);
            UiStyle.Round(pnlLanguage, 20);
            UiStyle.Round(btnEnglish, 16);
            UiStyle.Round(btnArabic, 16);
            UiStyle.Round(btnCart, 8);
            UiStyle.Round(pnlPreview, 15);
            UiStyle.Round(picPizza, 12);
            UiStyle.Round(lblCustom, 20);
            UiStyle.Round(pnlCustomization, 15);
            UiStyle.Round(rbSmall, 9);
            UiStyle.Round(rbMedium, 9);
            UiStyle.Round(rbLarge, 9);
            UiStyle.Round(chkCheese, 9);
            UiStyle.Round(chkMushrooms, 9);
            UiStyle.Round(chkTomatoes, 9);
            UiStyle.Round(chkOnions, 9);
            UiStyle.Round(chkOlives, 9);
            UiStyle.Round(chkPeppers, 9);
            UiStyle.Round(rbThin, 9);
            UiStyle.Round(rbThick, 9);
            UiStyle.Round(pnlSummary, 15);
            UiStyle.Round(rbEatIn, 9);
            UiStyle.Round(rbTakeOut, 9);
            UiStyle.Round(btnPlaceOrder, 12);
            UiStyle.Round(btnReset, 8);
        }


        // ==================== Languages ====================

        void SetArabicLanguage()
        {
            _IsArabic = true;

            btnCreatePizza.Text = "اصنع البيتزا";
            btnMenu.Text = "القائمة";
            btnCart.Text = "السلة";

            lblCustom.Text = "بيتزا مخصصة";

            rbSmall.Text = "صغير";
            rbMedium.Text = "متوسط";
            rbLarge.Text = "كبير";

            chkCheese.Text = "جبن";
            chkMushrooms.Text = "فطر";
            chkTomatoes.Text = "طماطم";
            chkOnions.Text = "بصل";
            chkOlives.Text = "زيتون";
            chkPeppers.Text = "فلفل";

            rbThin.Text = "عجينة رقيقة";
            rbThick.Text = "عجينة سميكة";

            rbEatIn.Text = "داخل المطعم";
            rbTakeOut.Text = "سفري";

            btnPlaceOrder.Text = "تأكيد الطلب";
            btnReset.Text = "إعادة ضبط";
            lblLogo.Text = "بيتزا تيك";

            // Group Titles
            lblCustom.Text = "تخصيص البيتزا";
            lblSizeTitle.Text = "حجم البيتزا";
            lblToppingsTitle.Text = "الإضافات";
            lblCrustTitle.Text = "نوع العجينة";
            lblDiningTitle.Text = "مكان تناول الطعام";

            // Order Summary
            lblSummaryTitle.Text = "ملخص الطلب";
            lblSizeCaption.Text = "الحجم";
            lblToppingsCaption.Text = "الإضافات";
            lblCrustCaption.Text = "العجينة";
            lblTotalCaption.Text = "السعر الإجمالي";


            UpDateSize();
            UpDateToppings();
            UpDateCrust();
            UpdateTotalPrice();
        }

        void SetEnglishLanguage()
        {
            _IsArabic = false;

            btnCreatePizza.Text = "Create Pizza";
            btnMenu.Text = "Menu";
            btnCart.Text = "Cart";

            lblCustom.Text = "Custom";

            rbSmall.Text = "Small";
            rbMedium.Text = "Medium";
            rbLarge.Text = "Large";

            chkCheese.Text = "Cheese";
            chkMushrooms.Text = "Mushrooms";
            chkTomatoes.Text = "Tomatoes";
            chkOnions.Text = "Onions";
            chkOlives.Text = "Olives";
            chkPeppers.Text = "Peppers";

            rbThin.Text = "Thin";
            rbThick.Text = "Thick";

            rbEatIn.Text = "Eat In";
            rbTakeOut.Text = "Take Out";

            btnPlaceOrder.Text = "Place Order";
            btnReset.Text = "Reset";

            lblLogo.Text = "Pizza Tik";

            // Group Titles
            lblCustom.Text = "Customize Your Pizza";
            lblSizeTitle.Text = "Pizza Size";
            lblToppingsTitle.Text = "Toppings";
            lblCrustTitle.Text = "Crust Type";
            lblDiningTitle.Text = "Where To Eat";

            // Order Summary
            lblSummaryTitle.Text = "Order Summary";
            lblSizeCaption.Text = "Size";
            lblToppingsCaption.Text = "Toppings";
            lblCrustCaption.Text = "Crust";
            lblTotalCaption.Text = "Total Price";
            lblPreviewTitle.Text = "Your Pizza, Your way!";

            btnEnglish.BackColor = Color.FromArgb(22, 163, 74);
            btnEnglish.ForeColor = Color.White;

            
            UpDateSize();
            UpDateToppings();
            UpDateCrust();
            UpdateTotalPrice();
        }


        // ==================== Update Order ====================

        void UpDateSize()
        {
            UpdateTotalPrice();

            if (rbSmall.Checked)
            {
                lblSizeValue.Text = _IsArabic ? "صغير" : "Small";
                return;
            }
            else if (rbMedium.Checked)
            {
                lblSizeValue.Text = _IsArabic ? "متوسط" : "Medium";
                return;
            }
            else if (rbLarge.Checked)
            {
                lblSizeValue.Text = _IsArabic ? "كبير" : "Large";
                return;
            }
        }

        void UpDateToppings()
        {
            UpdateTotalPrice();

            string toppings = "";

            if (chkCheese.Checked)
            {
                toppings += _IsArabic ? "جبن" : "Cheese";
            }

            if (chkMushrooms.Checked)
            {
                toppings += _IsArabic ? ", فطر" : ", Mushrooms";
            }

            if (chkOlives.Checked)
            {
                toppings += _IsArabic ? ", زيتون" : ", Olives";
            }

            if (chkOnions.Checked)
            {
                toppings += _IsArabic ? ", بصل" : ", Onions";
            }

            if (chkPeppers.Checked)
            {
                toppings += _IsArabic ? ", فلفل" : ", Peppers";
            }

            if (chkTomatoes.Checked)
            {
                toppings += _IsArabic ? ", طماطم" : ", Tomatoes";
            }

            if (toppings.StartsWith(","))
            {
                toppings = toppings.Substring(1, toppings.Length - 1).Trim();
            }

            if (toppings == "")
            {
                lblToppingsDetails.Text =
                    _IsArabic ? "بدون إضافات" : "No Toppings";
            }
            else
            {
                lblToppingsDetails.Text = toppings;
            }
        }

        void UpDateCrust()
        {
            UpdateTotalPrice();

            if (rbThin.Checked)
            {
                lblCrustValue.Text = _IsArabic ? "رقيقة" : "Thin";
                return;
            }
            else if (rbThick.Checked)
            {
                lblCrustValue.Text = _IsArabic ? "سميكة" : "Thick";
                return;
            }
        }


        // ==================== Prices ====================

        float getSelectedSizePrice()
        {
            if (rbSmall.Checked)
            {
                return Convert.ToSingle(rbSmall.Tag);
            }
            else if (rbMedium.Checked)
            {
                return Convert.ToSingle(rbMedium.Tag);
            }
            else if (rbLarge.Checked)
            {
                return Convert.ToSingle(rbLarge.Tag);
            }

            return 0.0f;
        }

        float GetSelectedToppingsPrice()
        {
            float Total = 0.0f;

            if (chkCheese.Checked)
                Total += Convert.ToSingle(chkCheese.Tag);

            if (chkMushrooms.Checked)
                Total += Convert.ToSingle(chkMushrooms.Tag);

            if (chkOlives.Checked)
                Total += Convert.ToSingle(chkOlives.Tag);

            if (chkOnions.Checked)
                Total += Convert.ToSingle(chkOnions.Tag);
                
            if (chkPeppers.Checked)
                Total += Convert.ToSingle(chkPeppers.Tag);

            if (chkTomatoes.Checked)
                Total += Convert.ToSingle(chkTomatoes.Tag);

            return Total;
        }

        float GetSelectedCrustPrice()
        {
            if (rbThin.Checked)
            {
                return Convert.ToSingle(rbThin.Tag);
            }

            if (rbThick.Checked)
            {
                return Convert.ToSingle(rbThick.Tag);
            }

            return 0.0f;
        }

        float CalculateTotalPrice()
        {
            return getSelectedSizePrice() +
                   GetSelectedToppingsPrice() +
                   GetSelectedCrustPrice();
        }

        void UpdateTotalPrice()
        {
            if (CalculateTotalPrice() >= 10)
            {

            }

            lblTotalPrice.Text =
                CalculateTotalPrice().ToString("N0") +
                (_IsArabic ? " د.ع" : " IQD");
        }


        // ==================== Size Events ====================

        private void rbSmall_CheckedChanged(object sender, System.EventArgs e)
        {
            UpDateSize();
        }

        private void rbMedium_CheckedChanged(object sender, System.EventArgs e)
        {
            UpDateSize();
        }

        private void rbLarge_CheckedChanged(object sender, System.EventArgs e)
        {
            UpDateSize();
        }


        // ==================== Toppings Events ====================

        private void chkCheese_CheckedChanged(object sender, System.EventArgs e)
        {
            UpDateToppings();
        }

        private void chkMushrooms_CheckedChanged(object sender, System.EventArgs e)
        {
            UpDateToppings();
        }

        private void chkTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            UpDateToppings();
        }

        private void chkOnions_CheckedChanged(object sender, EventArgs e)
        {
            UpDateToppings();
        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpDateToppings();
        }

        private void chkPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpDateToppings();
        }


        // ==================== Crust Events ====================

        private void rbThin_CheckedChanged(object sender, EventArgs e)
        {
            UpDateCrust();
        }

        private void rbThick_CheckedChanged(object sender, EventArgs e)
        {
            UpDateCrust();
        }


        // ==================== Order Events ====================

        private void btnPlaceOrder_Click(object sender, System.EventArgs e)
        {
            if (MessageBox.Show(
                _IsArabic
                    ? "هل أنت متأكد من تأكيد الطلب؟"
                    : "Are you sure you want to place the order?",

                _IsArabic ? "تأكيد" : "Confirmation",

                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question) == DialogResult.OK)
            {
                pnlSizes.Enabled = false;
                pnlToppings.Enabled = false;
                pnlCrust.Enabled = false;
                pnlDining.Enabled = false;
                btnPlaceOrder.Enabled = false;

                MessageBox.Show(
                    _IsArabic
                        ? "تم تأكيد الطلب بنجاح!"
                        : "Order placed successfully!",

                    _IsArabic ? "نجاح" : "Success",

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void btnReset_Click(object sender, System.EventArgs e)
        {
            pnlSizes.Enabled = true;
            pnlToppings.Enabled = true;
            pnlCrust.Enabled = true;
            pnlDining.Enabled = true;
            btnPlaceOrder.Enabled = true;

            rbMedium.Checked = true;
            rbThin.Checked = true;
            rbEatIn.Checked = true;

            chkCheese.Checked = false;
            chkMushrooms.Checked = false;
            chkOlives.Checked = false;
            chkOnions.Checked = false;
            chkPeppers.Checked = false;
            chkTomatoes.Checked = false;

            UpDateSize();
            UpDateToppings();
            UpDateCrust();
            UpdateTotalPrice();
        }


        // ==================== Language Events ====================

        private void btnArabic_Click(object sender, EventArgs e)
        {
            SetArabicLanguage();
            _IsArabic = true;
            UpdateLanguageColors();
        }

        

        private void btnEnglish_Click_1(object sender, EventArgs e)
        {
            SetEnglishLanguage();
            _IsArabic = false;
            UpdateLanguageColors();
        }

        void UpdateLanguageColors()
        {
            Color Green = Color.FromArgb(22, 163, 74);

            btnArabic.BackColor = _IsArabic ? Green : Color.White;
            btnArabic.ForeColor = _IsArabic ? Color.White : Color.Black;

            btnEnglish.BackColor = _IsArabic ? Color.White : Green;
            btnEnglish.ForeColor = _IsArabic ? Color.Black : Color.White;

            btnArabic.FlatAppearance.MouseOverBackColor = btnArabic.BackColor;
            btnArabic.FlatAppearance.MouseDownBackColor = btnArabic.BackColor;

            btnEnglish.FlatAppearance.MouseOverBackColor = btnEnglish.BackColor;
            btnEnglish.FlatAppearance.MouseDownBackColor = btnEnglish.BackColor;
        }

        
    }
}