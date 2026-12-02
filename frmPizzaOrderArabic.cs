using System.Windows.Forms;

namespace PizzaStudioDesign
{
    public partial class frmPizzaOrderArabic : Form
    {
        public frmPizzaOrderArabic()
        {
            InitializeComponent();
            ApplyVisualStyle();
        }

        // Appearance only. No event handlers or order logic.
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
    }
}
