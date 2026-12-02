namespace PizzaStudioDesign
{
    partial class frmPizzaOrder
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPizzaOrder));
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.pnlSeparator = new System.Windows.Forms.Panel();
            this.btnCreatePizza = new System.Windows.Forms.Button();
            this.pnlIndicator = new System.Windows.Forms.Panel();
            this.btnMenu = new System.Windows.Forms.Button();
            this.pnlLanguage = new System.Windows.Forms.Panel();
            this.btnEnglish = new System.Windows.Forms.Button();
            this.btnArabic = new System.Windows.Forms.Button();
            this.btnCart = new System.Windows.Forms.Button();
            this.pnlPreview = new System.Windows.Forms.Panel();
            this.picPizza = new System.Windows.Forms.PictureBox();
            this.lblPreviewTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblFeatures = new System.Windows.Forms.Label();
            this.lblCustom = new System.Windows.Forms.Label();
            this.pnlCustomization = new System.Windows.Forms.Panel();
            this.lblSizeTitle = new System.Windows.Forms.Label();
            this.pnlSizes = new System.Windows.Forms.Panel();
            this.rbSmall = new System.Windows.Forms.RadioButton();
            this.rbMedium = new System.Windows.Forms.RadioButton();
            this.rbLarge = new System.Windows.Forms.RadioButton();
            this.sepSize = new System.Windows.Forms.Panel();
            this.lblToppingsTitle = new System.Windows.Forms.Label();
            this.pnlToppings = new System.Windows.Forms.Panel();
            this.chkCheese = new System.Windows.Forms.CheckBox();
            this.chkMushrooms = new System.Windows.Forms.CheckBox();
            this.chkTomatoes = new System.Windows.Forms.CheckBox();
            this.chkOnions = new System.Windows.Forms.CheckBox();
            this.chkOlives = new System.Windows.Forms.CheckBox();
            this.chkPeppers = new System.Windows.Forms.CheckBox();
            this.sepToppings = new System.Windows.Forms.Panel();
            this.lblCrustTitle = new System.Windows.Forms.Label();
            this.pnlCrust = new System.Windows.Forms.Panel();
            this.rbThin = new System.Windows.Forms.RadioButton();
            this.rbThick = new System.Windows.Forms.RadioButton();
            this.pnlSummary = new System.Windows.Forms.Panel();
            this.lblSummaryTitle = new System.Windows.Forms.Label();
            this.sepSummary = new System.Windows.Forms.Panel();
            this.lblSizeCaption = new System.Windows.Forms.Label();
            this.lblSizeValue = new System.Windows.Forms.Label();
            this.lblCrustCaption = new System.Windows.Forms.Label();
            this.lblCrustValue = new System.Windows.Forms.Label();
            this.lblToppingsCaption = new System.Windows.Forms.Label();
            this.lblToppingsValue = new System.Windows.Forms.Label();
            this.lblToppingsDetails = new System.Windows.Forms.Label();
            this.sepDining = new System.Windows.Forms.Panel();
            this.lblDiningTitle = new System.Windows.Forms.Label();
            this.pnlDining = new System.Windows.Forms.Panel();
            this.rbEatIn = new System.Windows.Forms.RadioButton();
            this.rbTakeOut = new System.Windows.Forms.RadioButton();
            this.sepTotal = new System.Windows.Forms.Panel();
            this.lblTotalCaption = new System.Windows.Forms.Label();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.btnPlaceOrder = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlLanguage.SuspendLayout();
            this.pnlPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPizza)).BeginInit();
            this.pnlCustomization.SuspendLayout();
            this.pnlSizes.SuspendLayout();
            this.pnlToppings.SuspendLayout();
            this.pnlCrust.SuspendLayout();
            this.pnlSummary.SuspendLayout();
            this.pnlDining.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlHeader.Controls.Add(this.lblLogo);
            this.pnlHeader.Controls.Add(this.pnlSeparator);
            this.pnlHeader.Controls.Add(this.btnCreatePizza);
            this.pnlHeader.Controls.Add(this.pnlIndicator);
            this.pnlHeader.Controls.Add(this.btnMenu);
            this.pnlHeader.Controls.Add(this.pnlLanguage);
            this.pnlHeader.Controls.Add(this.btnCart);
            this.pnlHeader.Location = new System.Drawing.Point(21, 18);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(4);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1758, 108);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblLogo
            // 
            this.lblLogo.BackColor = System.Drawing.Color.Transparent;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(168)))), ((int)(((byte)(143)))));
            this.lblLogo.Location = new System.Drawing.Point(24, 12);
            this.lblLogo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(277, 84);
            this.lblLogo.TabIndex = 1;
            this.lblLogo.Text = "pizzaTik";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlSeparator
            // 
            this.pnlSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.pnlSeparator.Location = new System.Drawing.Point(370, 27);
            this.pnlSeparator.Margin = new System.Windows.Forms.Padding(4);
            this.pnlSeparator.Name = "pnlSeparator";
            this.pnlSeparator.Size = new System.Drawing.Size(2, 52);
            this.pnlSeparator.TabIndex = 2;
            // 
            // btnCreatePizza
            // 
            this.btnCreatePizza.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnCreatePizza.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreatePizza.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.btnCreatePizza.FlatAppearance.BorderSize = 0;
            this.btnCreatePizza.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.btnCreatePizza.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreatePizza.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCreatePizza.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(168)))), ((int)(((byte)(143)))));
            this.btnCreatePizza.Image = ((System.Drawing.Image)(resources.GetObject("btnCreatePizza.Image")));
            this.btnCreatePizza.Location = new System.Drawing.Point(380, 14);
            this.btnCreatePizza.Margin = new System.Windows.Forms.Padding(4);
            this.btnCreatePizza.Name = "btnCreatePizza";
            this.btnCreatePizza.Size = new System.Drawing.Size(288, 72);
            this.btnCreatePizza.TabIndex = 3;
            this.btnCreatePizza.Text = "Create your pizza";
            this.btnCreatePizza.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCreatePizza.UseVisualStyleBackColor = false;
            // 
            // pnlIndicator
            // 
            this.pnlIndicator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(168)))), ((int)(((byte)(143)))));
            this.pnlIndicator.Location = new System.Drawing.Point(380, 90);
            this.pnlIndicator.Margin = new System.Windows.Forms.Padding(4);
            this.pnlIndicator.Name = "pnlIndicator";
            this.pnlIndicator.Size = new System.Drawing.Size(273, 6);
            this.pnlIndicator.TabIndex = 4;
            // 
            // btnMenu
            // 
            this.btnMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenu.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.btnMenu.FlatAppearance.BorderSize = 0;
            this.btnMenu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.btnMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnMenu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(120)))));
            this.btnMenu.Image = ((System.Drawing.Image)(resources.GetObject("btnMenu.Image")));
            this.btnMenu.Location = new System.Drawing.Point(711, 15);
            this.btnMenu.Margin = new System.Windows.Forms.Padding(4);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(170, 72);
            this.btnMenu.TabIndex = 5;
            this.btnMenu.Text = "Menu";
            this.btnMenu.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnMenu.UseVisualStyleBackColor = false;
            // 
            // pnlLanguage
            // 
            this.pnlLanguage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnlLanguage.Controls.Add(this.btnEnglish);
            this.pnlLanguage.Controls.Add(this.btnArabic);
            this.pnlLanguage.Location = new System.Drawing.Point(1089, 24);
            this.pnlLanguage.Margin = new System.Windows.Forms.Padding(4);
            this.pnlLanguage.Name = "pnlLanguage";
            this.pnlLanguage.Size = new System.Drawing.Size(368, 60);
            this.pnlLanguage.TabIndex = 6;
            // 
            // btnEnglish
            // 
            this.btnEnglish.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(168)))), ((int)(((byte)(143)))));
            this.btnEnglish.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEnglish.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.btnEnglish.FlatAppearance.BorderSize = 0;
            this.btnEnglish.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(128)))));
            this.btnEnglish.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnglish.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEnglish.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnEnglish.Location = new System.Drawing.Point(4, 4);
            this.btnEnglish.Margin = new System.Windows.Forms.Padding(4);
            this.btnEnglish.Name = "btnEnglish";
            this.btnEnglish.Size = new System.Drawing.Size(177, 51);
            this.btnEnglish.TabIndex = 7;
            this.btnEnglish.Text = "English";
            this.btnEnglish.UseVisualStyleBackColor = false;
            this.btnEnglish.Click += new System.EventHandler(this.btnEnglish_Click_1);
            // 
            // btnArabic
            // 
            this.btnArabic.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.btnArabic.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnArabic.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.btnArabic.FlatAppearance.BorderSize = 0;
            this.btnArabic.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.btnArabic.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnArabic.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnArabic.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(120)))));
            this.btnArabic.Location = new System.Drawing.Point(186, 4);
            this.btnArabic.Margin = new System.Windows.Forms.Padding(4);
            this.btnArabic.Name = "btnArabic";
            this.btnArabic.Size = new System.Drawing.Size(177, 51);
            this.btnArabic.TabIndex = 8;
            this.btnArabic.Text = "العربية";
            this.btnArabic.UseVisualStyleBackColor = false;
            this.btnArabic.Click += new System.EventHandler(this.btnArabic_Click);
            // 
            // btnCart
            // 
            this.btnCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCart.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.btnCart.FlatAppearance.BorderSize = 0;
            this.btnCart.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.btnCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCart.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(168)))), ((int)(((byte)(143)))));
            this.btnCart.Image = ((System.Drawing.Image)(resources.GetObject("btnCart.Image")));
            this.btnCart.Location = new System.Drawing.Point(1500, 15);
            this.btnCart.Margin = new System.Windows.Forms.Padding(4);
            this.btnCart.Name = "btnCart";
            this.btnCart.Size = new System.Drawing.Size(231, 72);
            this.btnCart.TabIndex = 9;
            this.btnCart.Text = "Cart (0)";
            this.btnCart.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCart.UseVisualStyleBackColor = false;
            // 
            // pnlPreview
            // 
            this.pnlPreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlPreview.Controls.Add(this.picPizza);
            this.pnlPreview.Controls.Add(this.lblPreviewTitle);
            this.pnlPreview.Controls.Add(this.lblSubtitle);
            this.pnlPreview.Controls.Add(this.lblFeatures);
            this.pnlPreview.Controls.Add(this.lblCustom);
            this.pnlPreview.Location = new System.Drawing.Point(21, 144);
            this.pnlPreview.Margin = new System.Windows.Forms.Padding(4);
            this.pnlPreview.Name = "pnlPreview";
            this.pnlPreview.Size = new System.Drawing.Size(495, 810);
            this.pnlPreview.TabIndex = 10;
            // 
            // picPizza
            // 
            this.picPizza.Image = ((System.Drawing.Image)(resources.GetObject("picPizza.Image")));
            this.picPizza.Location = new System.Drawing.Point(20, 21);
            this.picPizza.Margin = new System.Windows.Forms.Padding(4);
            this.picPizza.Name = "picPizza";
            this.picPizza.Size = new System.Drawing.Size(456, 456);
            this.picPizza.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPizza.TabIndex = 11;
            this.picPizza.TabStop = false;
            // 
            // lblPreviewTitle
            // 
            this.lblPreviewTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPreviewTitle.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblPreviewTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(168)))), ((int)(((byte)(143)))));
            this.lblPreviewTitle.Location = new System.Drawing.Point(24, 496);
            this.lblPreviewTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPreviewTitle.Name = "lblPreviewTitle";
            this.lblPreviewTitle.Size = new System.Drawing.Size(447, 60);
            this.lblPreviewTitle.TabIndex = 12;
            this.lblPreviewTitle.Text = "Your Pizza, Your way!";
            this.lblPreviewTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(120)))));
            this.lblSubtitle.Location = new System.Drawing.Point(24, 562);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(447, 69);
            this.lblSubtitle.TabIndex = 13;
            this.lblSubtitle.Text = "Fresh ingredients, made your way.";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblFeatures
            // 
            this.lblFeatures.BackColor = System.Drawing.Color.Transparent;
            this.lblFeatures.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblFeatures.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(168)))), ((int)(((byte)(143)))));
            this.lblFeatures.Location = new System.Drawing.Point(24, 642);
            this.lblFeatures.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFeatures.Name = "lblFeatures";
            this.lblFeatures.Size = new System.Drawing.Size(447, 51);
            this.lblFeatures.TabIndex = 14;
            this.lblFeatures.Text = "Fresh  •  Fast  •  Delicious";
            this.lblFeatures.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCustom
            // 
            this.lblCustom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.lblCustom.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCustom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(168)))), ((int)(((byte)(143)))));
            this.lblCustom.Location = new System.Drawing.Point(24, 717);
            this.lblCustom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCustom.Name = "lblCustom";
            this.lblCustom.Size = new System.Drawing.Size(261, 63);
            this.lblCustom.TabIndex = 15;
            this.lblCustom.Text = "Custom pizza";
            this.lblCustom.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlCustomization
            // 
            this.pnlCustomization.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlCustomization.Controls.Add(this.lblSizeTitle);
            this.pnlCustomization.Controls.Add(this.pnlSizes);
            this.pnlCustomization.Controls.Add(this.sepSize);
            this.pnlCustomization.Controls.Add(this.lblToppingsTitle);
            this.pnlCustomization.Controls.Add(this.pnlToppings);
            this.pnlCustomization.Controls.Add(this.sepToppings);
            this.pnlCustomization.Controls.Add(this.lblCrustTitle);
            this.pnlCustomization.Controls.Add(this.pnlCrust);
            this.pnlCustomization.Location = new System.Drawing.Point(534, 144);
            this.pnlCustomization.Margin = new System.Windows.Forms.Padding(4);
            this.pnlCustomization.Name = "pnlCustomization";
            this.pnlCustomization.Size = new System.Drawing.Size(717, 810);
            this.pnlCustomization.TabIndex = 16;
            // 
            // lblSizeTitle
            // 
            this.lblSizeTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSizeTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblSizeTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(43)))), ((int)(((byte)(41)))));
            this.lblSizeTitle.Location = new System.Drawing.Point(24, 18);
            this.lblSizeTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSizeTitle.Name = "lblSizeTitle";
            this.lblSizeTitle.Size = new System.Drawing.Size(669, 52);
            this.lblSizeTitle.TabIndex = 17;
            this.lblSizeTitle.Text = "Choose your size";
            this.lblSizeTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlSizes
            // 
            this.pnlSizes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlSizes.Controls.Add(this.rbSmall);
            this.pnlSizes.Controls.Add(this.rbMedium);
            this.pnlSizes.Controls.Add(this.rbLarge);
            this.pnlSizes.Location = new System.Drawing.Point(24, 78);
            this.pnlSizes.Margin = new System.Windows.Forms.Padding(4);
            this.pnlSizes.Name = "pnlSizes";
            this.pnlSizes.Size = new System.Drawing.Size(669, 136);
            this.pnlSizes.TabIndex = 18;
            // 
            // rbSmall
            // 
            this.rbSmall.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbSmall.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.rbSmall.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbSmall.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.rbSmall.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.rbSmall.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.rbSmall.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbSmall.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.rbSmall.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(43)))), ((int)(((byte)(41)))));
            this.rbSmall.Image = ((System.Drawing.Image)(resources.GetObject("rbSmall.Image")));
            this.rbSmall.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.rbSmall.Location = new System.Drawing.Point(0, 0);
            this.rbSmall.Margin = new System.Windows.Forms.Padding(4);
            this.rbSmall.Name = "rbSmall";
            this.rbSmall.Size = new System.Drawing.Size(216, 132);
            this.rbSmall.TabIndex = 19;
            this.rbSmall.Tag = "5000";
            this.rbSmall.Text = "Small\r\n5,000 IQD";
            this.rbSmall.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rbSmall.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.rbSmall.UseVisualStyleBackColor = false;
            this.rbSmall.CheckedChanged += new System.EventHandler(this.rbSmall_CheckedChanged);
            // 
            // rbMedium
            // 
            this.rbMedium.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbMedium.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.rbMedium.Checked = true;
            this.rbMedium.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbMedium.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.rbMedium.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.rbMedium.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.rbMedium.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbMedium.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.rbMedium.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(43)))), ((int)(((byte)(41)))));
            this.rbMedium.Image = ((System.Drawing.Image)(resources.GetObject("rbMedium.Image")));
            this.rbMedium.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.rbMedium.Location = new System.Drawing.Point(225, 0);
            this.rbMedium.Margin = new System.Windows.Forms.Padding(4);
            this.rbMedium.Name = "rbMedium";
            this.rbMedium.Size = new System.Drawing.Size(216, 132);
            this.rbMedium.TabIndex = 20;
            this.rbMedium.TabStop = true;
            this.rbMedium.Tag = "7500";
            this.rbMedium.Text = "Medium\r\n7,500 IQD";
            this.rbMedium.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rbMedium.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.rbMedium.UseVisualStyleBackColor = false;
            this.rbMedium.CheckedChanged += new System.EventHandler(this.rbMedium_CheckedChanged);
            // 
            // rbLarge
            // 
            this.rbLarge.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbLarge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.rbLarge.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbLarge.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.rbLarge.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.rbLarge.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.rbLarge.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbLarge.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.rbLarge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(43)))), ((int)(((byte)(41)))));
            this.rbLarge.Image = ((System.Drawing.Image)(resources.GetObject("rbLarge.Image")));
            this.rbLarge.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.rbLarge.Location = new System.Drawing.Point(450, 0);
            this.rbLarge.Margin = new System.Windows.Forms.Padding(4);
            this.rbLarge.Name = "rbLarge";
            this.rbLarge.Size = new System.Drawing.Size(216, 132);
            this.rbLarge.TabIndex = 21;
            this.rbLarge.Tag = "10000";
            this.rbLarge.Text = "Large\r\n10,000 IQD";
            this.rbLarge.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rbLarge.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.rbLarge.UseVisualStyleBackColor = false;
            this.rbLarge.CheckedChanged += new System.EventHandler(this.rbLarge_CheckedChanged);
            // 
            // sepSize
            // 
            this.sepSize.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.sepSize.Location = new System.Drawing.Point(24, 226);
            this.sepSize.Margin = new System.Windows.Forms.Padding(4);
            this.sepSize.Name = "sepSize";
            this.sepSize.Size = new System.Drawing.Size(669, 2);
            this.sepSize.TabIndex = 22;
            // 
            // lblToppingsTitle
            // 
            this.lblToppingsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblToppingsTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblToppingsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(43)))), ((int)(((byte)(41)))));
            this.lblToppingsTitle.Location = new System.Drawing.Point(24, 242);
            this.lblToppingsTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblToppingsTitle.Name = "lblToppingsTitle";
            this.lblToppingsTitle.Size = new System.Drawing.Size(669, 51);
            this.lblToppingsTitle.TabIndex = 23;
            this.lblToppingsTitle.Text = "Select toppings";
            this.lblToppingsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlToppings
            // 
            this.pnlToppings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlToppings.Controls.Add(this.chkCheese);
            this.pnlToppings.Controls.Add(this.chkMushrooms);
            this.pnlToppings.Controls.Add(this.chkTomatoes);
            this.pnlToppings.Controls.Add(this.chkOnions);
            this.pnlToppings.Controls.Add(this.chkOlives);
            this.pnlToppings.Controls.Add(this.chkPeppers);
            this.pnlToppings.Location = new System.Drawing.Point(24, 303);
            this.pnlToppings.Margin = new System.Windows.Forms.Padding(4);
            this.pnlToppings.Name = "pnlToppings";
            this.pnlToppings.Size = new System.Drawing.Size(669, 264);
            this.pnlToppings.TabIndex = 24;
            // 
            // chkCheese
            // 
            this.chkCheese.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkCheese.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.chkCheese.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkCheese.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.chkCheese.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.chkCheese.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.chkCheese.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkCheese.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.chkCheese.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(43)))), ((int)(((byte)(41)))));
            this.chkCheese.Image = ((System.Drawing.Image)(resources.GetObject("chkCheese.Image")));
            this.chkCheese.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.chkCheese.Location = new System.Drawing.Point(0, 1);
            this.chkCheese.Margin = new System.Windows.Forms.Padding(4);
            this.chkCheese.Name = "chkCheese";
            this.chkCheese.Size = new System.Drawing.Size(216, 123);
            this.chkCheese.TabIndex = 25;
            this.chkCheese.Tag = "500";
            this.chkCheese.Text = "Extra cheese\r\n+500 IQD";
            this.chkCheese.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.chkCheese.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.chkCheese.UseVisualStyleBackColor = false;
            this.chkCheese.CheckedChanged += new System.EventHandler(this.chkCheese_CheckedChanged);
            // 
            // chkMushrooms
            // 
            this.chkMushrooms.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkMushrooms.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.chkMushrooms.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkMushrooms.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.chkMushrooms.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.chkMushrooms.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.chkMushrooms.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkMushrooms.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.chkMushrooms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(43)))), ((int)(((byte)(41)))));
            this.chkMushrooms.Image = ((System.Drawing.Image)(resources.GetObject("chkMushrooms.Image")));
            this.chkMushrooms.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.chkMushrooms.Location = new System.Drawing.Point(225, 0);
            this.chkMushrooms.Margin = new System.Windows.Forms.Padding(4);
            this.chkMushrooms.Name = "chkMushrooms";
            this.chkMushrooms.Size = new System.Drawing.Size(216, 123);
            this.chkMushrooms.TabIndex = 26;
            this.chkMushrooms.Tag = "500";
            this.chkMushrooms.Text = "Mushrooms\r\n+500 IQD";
            this.chkMushrooms.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.chkMushrooms.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.chkMushrooms.UseVisualStyleBackColor = false;
            this.chkMushrooms.CheckedChanged += new System.EventHandler(this.chkMushrooms_CheckedChanged);
            // 
            // chkTomatoes
            // 
            this.chkTomatoes.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkTomatoes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.chkTomatoes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkTomatoes.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.chkTomatoes.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.chkTomatoes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.chkTomatoes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkTomatoes.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.chkTomatoes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(43)))), ((int)(((byte)(41)))));
            this.chkTomatoes.Image = ((System.Drawing.Image)(resources.GetObject("chkTomatoes.Image")));
            this.chkTomatoes.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.chkTomatoes.Location = new System.Drawing.Point(450, 0);
            this.chkTomatoes.Margin = new System.Windows.Forms.Padding(4);
            this.chkTomatoes.Name = "chkTomatoes";
            this.chkTomatoes.Size = new System.Drawing.Size(216, 123);
            this.chkTomatoes.TabIndex = 27;
            this.chkTomatoes.Tag = "500";
            this.chkTomatoes.Text = "Tomatoes\r\n+500 IQD";
            this.chkTomatoes.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.chkTomatoes.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.chkTomatoes.UseVisualStyleBackColor = false;
            this.chkTomatoes.CheckedChanged += new System.EventHandler(this.chkTomatoes_CheckedChanged);
            // 
            // chkOnions
            // 
            this.chkOnions.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkOnions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.chkOnions.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkOnions.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.chkOnions.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.chkOnions.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.chkOnions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkOnions.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.chkOnions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(43)))), ((int)(((byte)(41)))));
            this.chkOnions.Image = ((System.Drawing.Image)(resources.GetObject("chkOnions.Image")));
            this.chkOnions.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.chkOnions.Location = new System.Drawing.Point(0, 132);
            this.chkOnions.Margin = new System.Windows.Forms.Padding(4);
            this.chkOnions.Name = "chkOnions";
            this.chkOnions.Size = new System.Drawing.Size(216, 123);
            this.chkOnions.TabIndex = 28;
            this.chkOnions.Tag = "500";
            this.chkOnions.Text = "Onions\r\n+500 IQD";
            this.chkOnions.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.chkOnions.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.chkOnions.UseVisualStyleBackColor = false;
            this.chkOnions.CheckedChanged += new System.EventHandler(this.chkOnions_CheckedChanged);
            // 
            // chkOlives
            // 
            this.chkOlives.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkOlives.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.chkOlives.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkOlives.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.chkOlives.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.chkOlives.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.chkOlives.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkOlives.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.chkOlives.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(43)))), ((int)(((byte)(41)))));
            this.chkOlives.Image = ((System.Drawing.Image)(resources.GetObject("chkOlives.Image")));
            this.chkOlives.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.chkOlives.Location = new System.Drawing.Point(225, 132);
            this.chkOlives.Margin = new System.Windows.Forms.Padding(4);
            this.chkOlives.Name = "chkOlives";
            this.chkOlives.Size = new System.Drawing.Size(216, 123);
            this.chkOlives.TabIndex = 29;
            this.chkOlives.Tag = "500";
            this.chkOlives.Text = "Olives\r\n+500 IQD";
            this.chkOlives.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.chkOlives.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.chkOlives.UseVisualStyleBackColor = false;
            this.chkOlives.CheckedChanged += new System.EventHandler(this.chkOlives_CheckedChanged);
            // 
            // chkPeppers
            // 
            this.chkPeppers.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkPeppers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.chkPeppers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkPeppers.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.chkPeppers.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.chkPeppers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.chkPeppers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkPeppers.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.chkPeppers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(43)))), ((int)(((byte)(41)))));
            this.chkPeppers.Image = ((System.Drawing.Image)(resources.GetObject("chkPeppers.Image")));
            this.chkPeppers.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.chkPeppers.Location = new System.Drawing.Point(450, 132);
            this.chkPeppers.Margin = new System.Windows.Forms.Padding(4);
            this.chkPeppers.Name = "chkPeppers";
            this.chkPeppers.Size = new System.Drawing.Size(216, 123);
            this.chkPeppers.TabIndex = 30;
            this.chkPeppers.Tag = "500";
            this.chkPeppers.Text = "Green peppers\r\n+500 IQD";
            this.chkPeppers.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.chkPeppers.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.chkPeppers.UseVisualStyleBackColor = false;
            this.chkPeppers.CheckedChanged += new System.EventHandler(this.chkPeppers_CheckedChanged);
            // 
            // sepToppings
            // 
            this.sepToppings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.sepToppings.Location = new System.Drawing.Point(24, 584);
            this.sepToppings.Margin = new System.Windows.Forms.Padding(4);
            this.sepToppings.Name = "sepToppings";
            this.sepToppings.Size = new System.Drawing.Size(669, 2);
            this.sepToppings.TabIndex = 31;
            // 
            // lblCrustTitle
            // 
            this.lblCrustTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblCrustTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblCrustTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(43)))), ((int)(((byte)(41)))));
            this.lblCrustTitle.Location = new System.Drawing.Point(24, 597);
            this.lblCrustTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCrustTitle.Name = "lblCrustTitle";
            this.lblCrustTitle.Size = new System.Drawing.Size(669, 51);
            this.lblCrustTitle.TabIndex = 32;
            this.lblCrustTitle.Text = "Crust type";
            this.lblCrustTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCrust
            // 
            this.pnlCrust.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlCrust.Controls.Add(this.rbThin);
            this.pnlCrust.Controls.Add(this.rbThick);
            this.pnlCrust.Location = new System.Drawing.Point(24, 660);
            this.pnlCrust.Margin = new System.Windows.Forms.Padding(4);
            this.pnlCrust.Name = "pnlCrust";
            this.pnlCrust.Size = new System.Drawing.Size(669, 120);
            this.pnlCrust.TabIndex = 33;
            // 
            // rbThin
            // 
            this.rbThin.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbThin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.rbThin.Checked = true;
            this.rbThin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbThin.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.rbThin.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.rbThin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.rbThin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbThin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.rbThin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(43)))), ((int)(((byte)(41)))));
            this.rbThin.Image = ((System.Drawing.Image)(resources.GetObject("rbThin.Image")));
            this.rbThin.Location = new System.Drawing.Point(0, 0);
            this.rbThin.Margin = new System.Windows.Forms.Padding(4);
            this.rbThin.Name = "rbThin";
            this.rbThin.Size = new System.Drawing.Size(327, 114);
            this.rbThin.TabIndex = 34;
            this.rbThin.TabStop = true;
            this.rbThin.Tag = "0";
            this.rbThin.Text = "Thin crust";
            this.rbThin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbThin.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.rbThin.UseVisualStyleBackColor = false;
            this.rbThin.CheckedChanged += new System.EventHandler(this.rbThin_CheckedChanged);
            // 
            // rbThick
            // 
            this.rbThick.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbThick.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.rbThick.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbThick.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.rbThick.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.rbThick.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.rbThick.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbThick.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.rbThick.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(43)))), ((int)(((byte)(41)))));
            this.rbThick.Image = ((System.Drawing.Image)(resources.GetObject("rbThick.Image")));
            this.rbThick.Location = new System.Drawing.Point(342, 0);
            this.rbThick.Margin = new System.Windows.Forms.Padding(4);
            this.rbThick.Name = "rbThick";
            this.rbThick.Size = new System.Drawing.Size(327, 114);
            this.rbThick.TabIndex = 35;
            this.rbThick.Tag = "1000";
            this.rbThick.Text = "Thick crust";
            this.rbThick.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbThick.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.rbThick.UseVisualStyleBackColor = false;
            this.rbThick.CheckedChanged += new System.EventHandler(this.rbThick_CheckedChanged);
            // 
            // pnlSummary
            // 
            this.pnlSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlSummary.Controls.Add(this.lblSummaryTitle);
            this.pnlSummary.Controls.Add(this.sepSummary);
            this.pnlSummary.Controls.Add(this.lblSizeCaption);
            this.pnlSummary.Controls.Add(this.lblSizeValue);
            this.pnlSummary.Controls.Add(this.lblCrustCaption);
            this.pnlSummary.Controls.Add(this.lblCrustValue);
            this.pnlSummary.Controls.Add(this.lblToppingsCaption);
            this.pnlSummary.Controls.Add(this.lblToppingsValue);
            this.pnlSummary.Controls.Add(this.lblToppingsDetails);
            this.pnlSummary.Controls.Add(this.sepDining);
            this.pnlSummary.Controls.Add(this.lblDiningTitle);
            this.pnlSummary.Controls.Add(this.pnlDining);
            this.pnlSummary.Controls.Add(this.sepTotal);
            this.pnlSummary.Controls.Add(this.lblTotalCaption);
            this.pnlSummary.Controls.Add(this.lblTotalPrice);
            this.pnlSummary.Controls.Add(this.btnPlaceOrder);
            this.pnlSummary.Controls.Add(this.btnReset);
            this.pnlSummary.Location = new System.Drawing.Point(1269, 144);
            this.pnlSummary.Margin = new System.Windows.Forms.Padding(4);
            this.pnlSummary.Name = "pnlSummary";
            this.pnlSummary.Size = new System.Drawing.Size(510, 810);
            this.pnlSummary.TabIndex = 36;
            // 
            // lblSummaryTitle
            // 
            this.lblSummaryTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSummaryTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblSummaryTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(43)))), ((int)(((byte)(41)))));
            this.lblSummaryTitle.Location = new System.Drawing.Point(24, 18);
            this.lblSummaryTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSummaryTitle.Name = "lblSummaryTitle";
            this.lblSummaryTitle.Size = new System.Drawing.Size(462, 52);
            this.lblSummaryTitle.TabIndex = 37;
            this.lblSummaryTitle.Text = "Order summary";
            this.lblSummaryTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // sepSummary
            // 
            this.sepSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.sepSummary.Location = new System.Drawing.Point(24, 81);
            this.sepSummary.Margin = new System.Windows.Forms.Padding(4);
            this.sepSummary.Name = "sepSummary";
            this.sepSummary.Size = new System.Drawing.Size(462, 2);
            this.sepSummary.TabIndex = 38;
            // 
            // lblSizeCaption
            // 
            this.lblSizeCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblSizeCaption.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSizeCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(120)))));
            this.lblSizeCaption.Location = new System.Drawing.Point(24, 96);
            this.lblSizeCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSizeCaption.Name = "lblSizeCaption";
            this.lblSizeCaption.Size = new System.Drawing.Size(153, 42);
            this.lblSizeCaption.TabIndex = 39;
            this.lblSizeCaption.Text = "Size";
            this.lblSizeCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSizeValue
            // 
            this.lblSizeValue.BackColor = System.Drawing.Color.Transparent;
            this.lblSizeValue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSizeValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(43)))), ((int)(((byte)(41)))));
            this.lblSizeValue.Location = new System.Drawing.Point(186, 96);
            this.lblSizeValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSizeValue.Name = "lblSizeValue";
            this.lblSizeValue.Size = new System.Drawing.Size(300, 42);
            this.lblSizeValue.TabIndex = 40;
            this.lblSizeValue.Text = "Medium";
            this.lblSizeValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCrustCaption
            // 
            this.lblCrustCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblCrustCaption.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblCrustCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(120)))));
            this.lblCrustCaption.Location = new System.Drawing.Point(24, 147);
            this.lblCrustCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCrustCaption.Name = "lblCrustCaption";
            this.lblCrustCaption.Size = new System.Drawing.Size(153, 42);
            this.lblCrustCaption.TabIndex = 41;
            this.lblCrustCaption.Text = "Crust";
            this.lblCrustCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCrustValue
            // 
            this.lblCrustValue.BackColor = System.Drawing.Color.Transparent;
            this.lblCrustValue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCrustValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(43)))), ((int)(((byte)(41)))));
            this.lblCrustValue.Location = new System.Drawing.Point(186, 147);
            this.lblCrustValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCrustValue.Name = "lblCrustValue";
            this.lblCrustValue.Size = new System.Drawing.Size(300, 42);
            this.lblCrustValue.TabIndex = 42;
            this.lblCrustValue.Text = "Thin crust";
            this.lblCrustValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblToppingsCaption
            // 
            this.lblToppingsCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblToppingsCaption.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblToppingsCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(120)))));
            this.lblToppingsCaption.Location = new System.Drawing.Point(24, 198);
            this.lblToppingsCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblToppingsCaption.Name = "lblToppingsCaption";
            this.lblToppingsCaption.Size = new System.Drawing.Size(153, 42);
            this.lblToppingsCaption.TabIndex = 43;
            this.lblToppingsCaption.Text = "Toppings";
            this.lblToppingsCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblToppingsValue
            // 
            this.lblToppingsValue.BackColor = System.Drawing.Color.Transparent;
            this.lblToppingsValue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblToppingsValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(43)))), ((int)(((byte)(41)))));
            this.lblToppingsValue.Location = new System.Drawing.Point(186, 198);
            this.lblToppingsValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblToppingsValue.Name = "lblToppingsValue";
            this.lblToppingsValue.Size = new System.Drawing.Size(300, 42);
            this.lblToppingsValue.TabIndex = 44;
            this.lblToppingsValue.Text = "None";
            this.lblToppingsValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblToppingsDetails
            // 
            this.lblToppingsDetails.BackColor = System.Drawing.Color.Transparent;
            this.lblToppingsDetails.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblToppingsDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(120)))));
            this.lblToppingsDetails.Location = new System.Drawing.Point(24, 252);
            this.lblToppingsDetails.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblToppingsDetails.Name = "lblToppingsDetails";
            this.lblToppingsDetails.Size = new System.Drawing.Size(462, 72);
            this.lblToppingsDetails.TabIndex = 45;
            this.lblToppingsDetails.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // sepDining
            // 
            this.sepDining.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.sepDining.Location = new System.Drawing.Point(24, 330);
            this.sepDining.Margin = new System.Windows.Forms.Padding(4);
            this.sepDining.Name = "sepDining";
            this.sepDining.Size = new System.Drawing.Size(462, 2);
            this.sepDining.TabIndex = 46;
            // 
            // lblDiningTitle
            // 
            this.lblDiningTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblDiningTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblDiningTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(43)))), ((int)(((byte)(41)))));
            this.lblDiningTitle.Location = new System.Drawing.Point(24, 344);
            this.lblDiningTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDiningTitle.Name = "lblDiningTitle";
            this.lblDiningTitle.Size = new System.Drawing.Size(462, 51);
            this.lblDiningTitle.TabIndex = 47;
            this.lblDiningTitle.Text = "Where to eat?";
            this.lblDiningTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlDining
            // 
            this.pnlDining.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlDining.Controls.Add(this.rbEatIn);
            this.pnlDining.Controls.Add(this.rbTakeOut);
            this.pnlDining.Location = new System.Drawing.Point(24, 405);
            this.pnlDining.Margin = new System.Windows.Forms.Padding(4);
            this.pnlDining.Name = "pnlDining";
            this.pnlDining.Size = new System.Drawing.Size(462, 118);
            this.pnlDining.TabIndex = 48;
            // 
            // rbEatIn
            // 
            this.rbEatIn.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbEatIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.rbEatIn.Checked = true;
            this.rbEatIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbEatIn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.rbEatIn.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.rbEatIn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.rbEatIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbEatIn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.rbEatIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(43)))), ((int)(((byte)(41)))));
            this.rbEatIn.Image = ((System.Drawing.Image)(resources.GetObject("rbEatIn.Image")));
            this.rbEatIn.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.rbEatIn.Location = new System.Drawing.Point(0, 0);
            this.rbEatIn.Margin = new System.Windows.Forms.Padding(4);
            this.rbEatIn.Name = "rbEatIn";
            this.rbEatIn.Size = new System.Drawing.Size(224, 114);
            this.rbEatIn.TabIndex = 49;
            this.rbEatIn.TabStop = true;
            this.rbEatIn.Text = "Eat in";
            this.rbEatIn.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rbEatIn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.rbEatIn.UseVisualStyleBackColor = false;
            // 
            // rbTakeOut
            // 
            this.rbTakeOut.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbTakeOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.rbTakeOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbTakeOut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.rbTakeOut.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.rbTakeOut.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.rbTakeOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbTakeOut.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.rbTakeOut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(43)))), ((int)(((byte)(41)))));
            this.rbTakeOut.Image = ((System.Drawing.Image)(resources.GetObject("rbTakeOut.Image")));
            this.rbTakeOut.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.rbTakeOut.Location = new System.Drawing.Point(238, 0);
            this.rbTakeOut.Margin = new System.Windows.Forms.Padding(4);
            this.rbTakeOut.Name = "rbTakeOut";
            this.rbTakeOut.Size = new System.Drawing.Size(224, 114);
            this.rbTakeOut.TabIndex = 50;
            this.rbTakeOut.Text = "Take out";
            this.rbTakeOut.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rbTakeOut.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.rbTakeOut.UseVisualStyleBackColor = false;
            // 
            // sepTotal
            // 
            this.sepTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.sepTotal.Location = new System.Drawing.Point(24, 548);
            this.sepTotal.Margin = new System.Windows.Forms.Padding(4);
            this.sepTotal.Name = "sepTotal";
            this.sepTotal.Size = new System.Drawing.Size(462, 2);
            this.sepTotal.TabIndex = 51;
            // 
            // lblTotalCaption
            // 
            this.lblTotalCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalCaption.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.lblTotalCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(120)))));
            this.lblTotalCaption.Location = new System.Drawing.Point(24, 566);
            this.lblTotalCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalCaption.Name = "lblTotalCaption";
            this.lblTotalCaption.Size = new System.Drawing.Size(135, 72);
            this.lblTotalCaption.TabIndex = 52;
            this.lblTotalCaption.Text = "Total";
            this.lblTotalCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTotalPrice
            // 
            this.lblTotalPrice.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalPrice.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.lblTotalPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(168)))), ((int)(((byte)(143)))));
            this.lblTotalPrice.Location = new System.Drawing.Point(162, 566);
            this.lblTotalPrice.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Size = new System.Drawing.Size(324, 72);
            this.lblTotalPrice.TabIndex = 53;
            this.lblTotalPrice.Text = "7,500 IQD";
            this.lblTotalPrice.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnPlaceOrder
            // 
            this.btnPlaceOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(168)))), ((int)(((byte)(143)))));
            this.btnPlaceOrder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPlaceOrder.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.btnPlaceOrder.FlatAppearance.BorderSize = 0;
            this.btnPlaceOrder.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(128)))));
            this.btnPlaceOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlaceOrder.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnPlaceOrder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnPlaceOrder.Image = ((System.Drawing.Image)(resources.GetObject("btnPlaceOrder.Image")));
            this.btnPlaceOrder.Location = new System.Drawing.Point(27, 660);
            this.btnPlaceOrder.Margin = new System.Windows.Forms.Padding(4);
            this.btnPlaceOrder.Name = "btnPlaceOrder";
            this.btnPlaceOrder.Size = new System.Drawing.Size(462, 72);
            this.btnPlaceOrder.TabIndex = 54;
            this.btnPlaceOrder.Text = "Place order";
            this.btnPlaceOrder.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnPlaceOrder.UseVisualStyleBackColor = false;
            this.btnPlaceOrder.Click += new System.EventHandler(this.btnPlaceOrder_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(229)))));
            this.btnReset.FlatAppearance.BorderSize = 0;
            this.btnReset.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnReset.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(112)))), ((int)(((byte)(120)))));
            this.btnReset.Image = ((System.Drawing.Image)(resources.GetObject("btnReset.Image")));
            this.btnReset.Location = new System.Drawing.Point(24, 735);
            this.btnReset.Margin = new System.Windows.Forms.Padding(4);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(462, 51);
            this.btnReset.TabIndex = 55;
            this.btnReset.Text = "Reset order";
            this.btnReset.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // frmPizzaOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1800, 975);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlPreview);
            this.Controls.Add(this.pnlCustomization);
            this.Controls.Add(this.pnlSummary);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimizeBox = false;
            this.Name = "frmPizzaOrder";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pizza Studio";
            this.pnlHeader.ResumeLayout(false);
            this.pnlLanguage.ResumeLayout(false);
            this.pnlPreview.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picPizza)).EndInit();
            this.pnlCustomization.ResumeLayout(false);
            this.pnlSizes.ResumeLayout(false);
            this.pnlToppings.ResumeLayout(false);
            this.pnlCrust.ResumeLayout(false);
            this.pnlSummary.ResumeLayout(false);
            this.pnlDining.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Panel pnlSeparator;
        private System.Windows.Forms.Button btnCreatePizza;
        private System.Windows.Forms.Panel pnlIndicator;
        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.Panel pnlLanguage;
        private System.Windows.Forms.Button btnEnglish;
        private System.Windows.Forms.Button btnArabic;
        private System.Windows.Forms.Button btnCart;
        private System.Windows.Forms.Panel pnlPreview;
        private System.Windows.Forms.PictureBox picPizza;
        private System.Windows.Forms.Label lblPreviewTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblFeatures;
        private System.Windows.Forms.Label lblCustom;
        private System.Windows.Forms.Panel pnlCustomization;
        private System.Windows.Forms.Label lblSizeTitle;
        private System.Windows.Forms.Panel pnlSizes;
        private System.Windows.Forms.RadioButton rbSmall;
        private System.Windows.Forms.RadioButton rbMedium;
        private System.Windows.Forms.RadioButton rbLarge;
        private System.Windows.Forms.Panel sepSize;
        private System.Windows.Forms.Label lblToppingsTitle;
        private System.Windows.Forms.Panel pnlToppings;
        private System.Windows.Forms.CheckBox chkCheese;
        private System.Windows.Forms.CheckBox chkMushrooms;
        private System.Windows.Forms.CheckBox chkTomatoes;
        private System.Windows.Forms.CheckBox chkOnions;
        private System.Windows.Forms.CheckBox chkOlives;
        private System.Windows.Forms.CheckBox chkPeppers;
        private System.Windows.Forms.Panel sepToppings;
        private System.Windows.Forms.Label lblCrustTitle;
        private System.Windows.Forms.Panel pnlCrust;
        private System.Windows.Forms.RadioButton rbThin;
        private System.Windows.Forms.RadioButton rbThick;
        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.Label lblSummaryTitle;
        private System.Windows.Forms.Panel sepSummary;
        private System.Windows.Forms.Label lblSizeCaption;
        private System.Windows.Forms.Label lblSizeValue;
        private System.Windows.Forms.Label lblCrustCaption;
        private System.Windows.Forms.Label lblCrustValue;
        private System.Windows.Forms.Label lblToppingsCaption;
        private System.Windows.Forms.Label lblToppingsValue;
        private System.Windows.Forms.Label lblToppingsDetails;
        private System.Windows.Forms.Panel sepDining;
        private System.Windows.Forms.Label lblDiningTitle;
        private System.Windows.Forms.Panel pnlDining;
        private System.Windows.Forms.RadioButton rbEatIn;
        private System.Windows.Forms.RadioButton rbTakeOut;
        private System.Windows.Forms.Panel sepTotal;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Label lblTotalPrice;
        private System.Windows.Forms.Button btnPlaceOrder;
        private System.Windows.Forms.Button btnReset;
    }
}
