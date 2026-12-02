Pizza Studio | UI only | C# / .NET Framework 4.8

1. Extract the entire ZIP. Open PizzaStudioDesign.sln in Visual Studio on Windows.
2. Build > Build Solution. Open frmPizzaOrder.cs using View Designer.
3. F5 previews the English form. To preview Arabic, change the Application.Run line in Program.cs to new frmPizzaOrderArabic(). Only one Application.Run line should be active.
4. Double-click a button in the designer to implement its event yourself. Use CheckedChanged for RadioButton/CheckBox as needed. Size, crust, and dining options are in separate panels, so they form independent groups.
5. All visible price labels and the summary are placeholder values; no order, pricing, cart, navigation or language events exist. Both forms are static visual versions. Native radio and checkbox selection still works.
6. Standard WinForms controls and included PNG assets are used, so no NuGet packages are required. UiStyle.cs rounds the control regions after InitializeComponent; the Designer may show square corners. At fixed 1200x650 client size, use 100% scaling for preview if needed. High DPI and Arabic rendering must be checked on Windows.
7. To reuse the forms in another project, copy both .cs, .Designer.cs, .resx files, UiStyle.cs and the Assets folder, then add the forms and resources to the project. Keep namespace consistent. Opening the included solution is easier.
8. Prices in IQD are samples. Pizza and food icons are cropped from the approved generated mockup; no external downloads required.

Validation: files and resource references checked structurally; build/runtime not tested on Windows in this environment.
