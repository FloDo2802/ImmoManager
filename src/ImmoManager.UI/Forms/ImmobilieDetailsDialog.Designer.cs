namespace ImmoManager.UI.Forms;

partial class ImmobilieDetailsDialog
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        System.Windows.Forms.DataGridViewCellStyle altStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle defaultStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle flaecheStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle raeumeStyle = new System.Windows.Forms.DataGridViewCellStyle();
        this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
        this.lblHeader = new System.Windows.Forms.Label();
        this.grpStammdaten = new System.Windows.Forms.GroupBox();
        this.tlpStammdaten = new System.Windows.Forms.TableLayoutPanel();
        this.lblIdCaption = new System.Windows.Forms.Label();
        this.lblIdValue = new System.Windows.Forms.Label();
        this.lblBezeichnungCaption = new System.Windows.Forms.Label();
        this.lblBezeichnungValue = new System.Windows.Forms.Label();
        this.lblAdresseCaption = new System.Windows.Forms.Label();
        this.lblAdresseValue = new System.Windows.Forms.Label();
        this.lblFlurnummerCaption = new System.Windows.Forms.Label();
        this.lblFlurnummerValue = new System.Windows.Forms.Label();
        this.lblWohnungenCaption = new System.Windows.Forms.Label();
        this.lblWohnungenValue = new System.Windows.Forms.Label();
        this.lblGesamtflaecheCaption = new System.Windows.Forms.Label();
        this.lblGesamtflaecheValue = new System.Windows.Forms.Label();
        this.lblGesamtmieteCaption = new System.Windows.Forms.Label();
        this.lblGesamtmieteValue = new System.Windows.Forms.Label();
        this.grpWohnungen = new System.Windows.Forms.GroupBox();
        this.gridWohnungen = new System.Windows.Forms.DataGridView();
        this.colBezeichnung = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colWohnflaeche = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colAnzahlRaeume = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colMieter = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.flpFooter = new System.Windows.Forms.FlowLayoutPanel();
        this.btnClose = new System.Windows.Forms.Button();
        this.btnEdit = new System.Windows.Forms.Button();
        this.btnDokumente = new System.Windows.Forms.Button();
        this.tlpRoot.SuspendLayout();
        this.grpStammdaten.SuspendLayout();
        this.tlpStammdaten.SuspendLayout();
        this.grpWohnungen.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.gridWohnungen)).BeginInit();
        this.flpFooter.SuspendLayout();
        this.SuspendLayout();
        // 
        // tlpRoot
        // 
        this.tlpRoot.ColumnCount = 1;
        this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpRoot.Controls.Add(this.lblHeader, 0, 0);
        this.tlpRoot.Controls.Add(this.grpStammdaten, 0, 1);
        this.tlpRoot.Controls.Add(this.grpWohnungen, 0, 2);
        this.tlpRoot.Controls.Add(this.flpFooter, 0, 3);
        this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpRoot.Location = new System.Drawing.Point(0, 0);
        this.tlpRoot.Name = "tlpRoot";
        this.tlpRoot.Padding = new System.Windows.Forms.Padding(18);
        this.tlpRoot.RowCount = 4;
        this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 250F));
        this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
        this.tlpRoot.Size = new System.Drawing.Size(620, 560);
        this.tlpRoot.TabIndex = 0;
        // 
        // lblHeader
        // 
        this.lblHeader.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
        this.lblHeader.Location = new System.Drawing.Point(21, 18);
        this.lblHeader.Name = "lblHeader";
        this.lblHeader.Size = new System.Drawing.Size(578, 36);
        this.lblHeader.TabIndex = 0;
        this.lblHeader.Text = "Immobilien-Details";
        this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // grpStammdaten
        // 
        this.grpStammdaten.BackColor = System.Drawing.Color.White;
        this.grpStammdaten.Controls.Add(this.tlpStammdaten);
        this.grpStammdaten.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpStammdaten.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.grpStammdaten.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.grpStammdaten.Location = new System.Drawing.Point(21, 57);
        this.grpStammdaten.Name = "grpStammdaten";
        this.grpStammdaten.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
        this.grpStammdaten.Size = new System.Drawing.Size(578, 244);
        this.grpStammdaten.TabIndex = 1;
        this.grpStammdaten.TabStop = false;
        this.grpStammdaten.Text = "Stammdaten & Kennzahlen";
        // 
        // tlpStammdaten
        // 
        this.tlpStammdaten.ColumnCount = 2;
        this.tlpStammdaten.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
        this.tlpStammdaten.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpStammdaten.Controls.Add(this.lblIdCaption, 0, 0);
        this.tlpStammdaten.Controls.Add(this.lblIdValue, 1, 0);
        this.tlpStammdaten.Controls.Add(this.lblBezeichnungCaption, 0, 1);
        this.tlpStammdaten.Controls.Add(this.lblBezeichnungValue, 1, 1);
        this.tlpStammdaten.Controls.Add(this.lblAdresseCaption, 0, 2);
        this.tlpStammdaten.Controls.Add(this.lblAdresseValue, 1, 2);
        this.tlpStammdaten.Controls.Add(this.lblFlurnummerCaption, 0, 3);
        this.tlpStammdaten.Controls.Add(this.lblFlurnummerValue, 1, 3);
        this.tlpStammdaten.Controls.Add(this.lblWohnungenCaption, 0, 4);
        this.tlpStammdaten.Controls.Add(this.lblWohnungenValue, 1, 4);
        this.tlpStammdaten.Controls.Add(this.lblGesamtflaecheCaption, 0, 5);
        this.tlpStammdaten.Controls.Add(this.lblGesamtflaecheValue, 1, 5);
        this.tlpStammdaten.Controls.Add(this.lblGesamtmieteCaption, 0, 6);
        this.tlpStammdaten.Controls.Add(this.lblGesamtmieteValue, 1, 6);
        this.tlpStammdaten.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpStammdaten.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.tlpStammdaten.Location = new System.Drawing.Point(12, 25);
        this.tlpStammdaten.Name = "tlpStammdaten";
        this.tlpStammdaten.RowCount = 7;
        this.tlpStammdaten.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
        this.tlpStammdaten.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
        this.tlpStammdaten.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
        this.tlpStammdaten.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
        this.tlpStammdaten.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
        this.tlpStammdaten.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
        this.tlpStammdaten.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
        this.tlpStammdaten.Size = new System.Drawing.Size(554, 211);
        this.tlpStammdaten.TabIndex = 0;
        // 
        // lblIdCaption
        // 
        this.lblIdCaption.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblIdCaption.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblIdCaption.Location = new System.Drawing.Point(3, 0);
        this.lblIdCaption.Name = "lblIdCaption";
        this.lblIdCaption.Size = new System.Drawing.Size(194, 30);
        this.lblIdCaption.TabIndex = 0;
        this.lblIdCaption.Text = "Immobilien-ID:";
        this.lblIdCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // lblIdValue
        // 
        this.lblIdValue.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblIdValue.Location = new System.Drawing.Point(203, 0);
        this.lblIdValue.Name = "lblIdValue";
        this.lblIdValue.Size = new System.Drawing.Size(348, 30);
        this.lblIdValue.TabIndex = 1;
        this.lblIdValue.Text = "–";
        this.lblIdValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // lblBezeichnungCaption
        // 
        this.lblBezeichnungCaption.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblBezeichnungCaption.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblBezeichnungCaption.Location = new System.Drawing.Point(3, 30);
        this.lblBezeichnungCaption.Name = "lblBezeichnungCaption";
        this.lblBezeichnungCaption.Size = new System.Drawing.Size(194, 30);
        this.lblBezeichnungCaption.TabIndex = 2;
        this.lblBezeichnungCaption.Text = "Bezeichnung:";
        this.lblBezeichnungCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // lblBezeichnungValue
        // 
        this.lblBezeichnungValue.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblBezeichnungValue.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblBezeichnungValue.Location = new System.Drawing.Point(203, 30);
        this.lblBezeichnungValue.Name = "lblBezeichnungValue";
        this.lblBezeichnungValue.Size = new System.Drawing.Size(348, 30);
        this.lblBezeichnungValue.TabIndex = 3;
        this.lblBezeichnungValue.Text = "–";
        this.lblBezeichnungValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // lblAdresseCaption
        // 
        this.lblAdresseCaption.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblAdresseCaption.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblAdresseCaption.Location = new System.Drawing.Point(3, 60);
        this.lblAdresseCaption.Name = "lblAdresseCaption";
        this.lblAdresseCaption.Size = new System.Drawing.Size(194, 30);
        this.lblAdresseCaption.TabIndex = 4;
        this.lblAdresseCaption.Text = "Adresse:";
        this.lblAdresseCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // lblAdresseValue
        // 
        this.lblAdresseValue.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblAdresseValue.Location = new System.Drawing.Point(203, 60);
        this.lblAdresseValue.Name = "lblAdresseValue";
        this.lblAdresseValue.Size = new System.Drawing.Size(348, 30);
        this.lblAdresseValue.TabIndex = 5;
        this.lblAdresseValue.Text = "–";
        this.lblAdresseValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // lblFlurnummerCaption
        // 
        this.lblFlurnummerCaption.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblFlurnummerCaption.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblFlurnummerCaption.Location = new System.Drawing.Point(3, 90);
        this.lblFlurnummerCaption.Name = "lblFlurnummerCaption";
        this.lblFlurnummerCaption.Size = new System.Drawing.Size(194, 30);
        this.lblFlurnummerCaption.TabIndex = 6;
        this.lblFlurnummerCaption.Text = "Flurnummer:";
        this.lblFlurnummerCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // lblFlurnummerValue
        // 
        this.lblFlurnummerValue.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblFlurnummerValue.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblFlurnummerValue.Location = new System.Drawing.Point(203, 90);
        this.lblFlurnummerValue.Name = "lblFlurnummerValue";
        this.lblFlurnummerValue.Size = new System.Drawing.Size(348, 30);
        this.lblFlurnummerValue.TabIndex = 7;
        this.lblFlurnummerValue.Text = "–";
        this.lblFlurnummerValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // lblWohnungenCaption
        // 
        this.lblWohnungenCaption.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblWohnungenCaption.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblWohnungenCaption.Location = new System.Drawing.Point(3, 120);
        this.lblWohnungenCaption.Name = "lblWohnungenCaption";
        this.lblWohnungenCaption.Size = new System.Drawing.Size(194, 30);
        this.lblWohnungenCaption.TabIndex = 8;
        this.lblWohnungenCaption.Text = "Wohnungen (vermietet / gesamt):";
        this.lblWohnungenCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // lblWohnungenValue
        // 
        this.lblWohnungenValue.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblWohnungenValue.Location = new System.Drawing.Point(203, 120);
        this.lblWohnungenValue.Name = "lblWohnungenValue";
        this.lblWohnungenValue.Size = new System.Drawing.Size(348, 30);
        this.lblWohnungenValue.TabIndex = 9;
        this.lblWohnungenValue.Text = "–";
        this.lblWohnungenValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // lblGesamtflaecheCaption
        // 
        this.lblGesamtflaecheCaption.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblGesamtflaecheCaption.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblGesamtflaecheCaption.Location = new System.Drawing.Point(3, 150);
        this.lblGesamtflaecheCaption.Name = "lblGesamtflaecheCaption";
        this.lblGesamtflaecheCaption.Size = new System.Drawing.Size(194, 30);
        this.lblGesamtflaecheCaption.TabIndex = 10;
        this.lblGesamtflaecheCaption.Text = "Gesamtwohnfläche:";
        this.lblGesamtflaecheCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // lblGesamtflaecheValue
        // 
        this.lblGesamtflaecheValue.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblGesamtflaecheValue.Location = new System.Drawing.Point(203, 150);
        this.lblGesamtflaecheValue.Name = "lblGesamtflaecheValue";
        this.lblGesamtflaecheValue.Size = new System.Drawing.Size(348, 30);
        this.lblGesamtflaecheValue.TabIndex = 11;
        this.lblGesamtflaecheValue.Text = "–";
        this.lblGesamtflaecheValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // lblGesamtmieteCaption
        // 
        this.lblGesamtmieteCaption.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblGesamtmieteCaption.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblGesamtmieteCaption.Location = new System.Drawing.Point(3, 180);
        this.lblGesamtmieteCaption.Name = "lblGesamtmieteCaption";
        this.lblGesamtmieteCaption.Size = new System.Drawing.Size(194, 30);
        this.lblGesamtmieteCaption.TabIndex = 12;
        this.lblGesamtmieteCaption.Text = "Monatl. Gesamtmiete (aktiv):";
        this.lblGesamtmieteCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // lblGesamtmieteValue
        // 
        this.lblGesamtmieteValue.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblGesamtmieteValue.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblGesamtmieteValue.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
        this.lblGesamtmieteValue.Location = new System.Drawing.Point(203, 180);
        this.lblGesamtmieteValue.Name = "lblGesamtmieteValue";
        this.lblGesamtmieteValue.Size = new System.Drawing.Size(348, 30);
        this.lblGesamtmieteValue.TabIndex = 13;
        this.lblGesamtmieteValue.Text = "–";
        this.lblGesamtmieteValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // grpWohnungen
        // 
        this.grpWohnungen.Controls.Add(this.gridWohnungen);
        this.grpWohnungen.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpWohnungen.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.grpWohnungen.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.grpWohnungen.Location = new System.Drawing.Point(21, 307);
        this.grpWohnungen.Name = "grpWohnungen";
        this.grpWohnungen.Padding = new System.Windows.Forms.Padding(10);
        this.grpWohnungen.Size = new System.Drawing.Size(578, 188);
        this.grpWohnungen.TabIndex = 2;
        this.grpWohnungen.TabStop = false;
        this.grpWohnungen.Text = "Enthaltene Wohnungen";
        // 
        // gridWohnungen
        // 
        this.gridWohnungen.AllowUserToAddRows = false;
        this.gridWohnungen.AllowUserToDeleteRows = false;
        this.gridWohnungen.AllowUserToResizeRows = false;
        altStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        altStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        altStyle.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        altStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
        altStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.gridWohnungen.AlternatingRowsDefaultCellStyle = altStyle;
        this.gridWohnungen.AutoGenerateColumns = false;
        this.gridWohnungen.BackgroundColor = System.Drawing.Color.White;
        this.gridWohnungen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.gridWohnungen.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        this.gridWohnungen.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        headerStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        headerStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        headerStyle.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
        this.gridWohnungen.ColumnHeadersDefaultCellStyle = headerStyle;
        this.gridWohnungen.ColumnHeadersHeight = 32;
        this.gridWohnungen.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colBezeichnung,
            this.colWohnflaeche,
            this.colAnzahlRaeume,
            this.colMieter});
        defaultStyle.BackColor = System.Drawing.Color.White;
        defaultStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        defaultStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        defaultStyle.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        defaultStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
        defaultStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.gridWohnungen.DefaultCellStyle = defaultStyle;
        this.gridWohnungen.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gridWohnungen.EnableHeadersVisualStyles = false;
        this.gridWohnungen.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.gridWohnungen.Location = new System.Drawing.Point(10, 27);
        this.gridWohnungen.MultiSelect = false;
        this.gridWohnungen.Name = "gridWohnungen";
        this.gridWohnungen.ReadOnly = true;
        this.gridWohnungen.RowHeadersVisible = false;
        this.gridWohnungen.RowTemplate.Height = 28;
        this.gridWohnungen.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.gridWohnungen.Size = new System.Drawing.Size(558, 151);
        this.gridWohnungen.TabIndex = 0;
        // 
        // colBezeichnung
        // 
        this.colBezeichnung.DataPropertyName = "Bezeichnung";
        this.colBezeichnung.HeaderText = "Wohnung";
        this.colBezeichnung.Name = "colBezeichnung";
        this.colBezeichnung.ReadOnly = true;
        this.colBezeichnung.Width = 125;
        // 
        // colWohnflaeche
        // 
        this.colWohnflaeche.DataPropertyName = "Wohnflaeche";
        flaecheStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        flaecheStyle.Format = "N2";
        this.colWohnflaeche.DefaultCellStyle = flaecheStyle;
        this.colWohnflaeche.HeaderText = "Fläche (m²)";
        this.colWohnflaeche.Name = "colWohnflaeche";
        this.colWohnflaeche.ReadOnly = true;
        this.colWohnflaeche.Width = 95;
        // 
        // colAnzahlRaeume
        // 
        this.colAnzahlRaeume.DataPropertyName = "AnzahlRaeume";
        raeumeStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        this.colAnzahlRaeume.DefaultCellStyle = raeumeStyle;
        this.colAnzahlRaeume.HeaderText = "Räume";
        this.colAnzahlRaeume.Name = "colAnzahlRaeume";
        this.colAnzahlRaeume.ReadOnly = true;
        this.colAnzahlRaeume.Width = 65;
        // 
        // colMieter
        // 
        this.colMieter.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this.colMieter.DataPropertyName = "MieterAnzeige";
        this.colMieter.HeaderText = "Mieter";
        this.colMieter.Name = "colMieter";
        this.colMieter.ReadOnly = true;
        // 
        // flpFooter
        // 
        this.flpFooter.Controls.Add(this.btnClose);
        this.flpFooter.Controls.Add(this.btnEdit);
        this.flpFooter.Controls.Add(this.btnDokumente);
        this.flpFooter.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flpFooter.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.flpFooter.Location = new System.Drawing.Point(21, 501);
        this.flpFooter.Name = "flpFooter";
        this.flpFooter.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
        this.flpFooter.Size = new System.Drawing.Size(578, 38);
        this.flpFooter.TabIndex = 3;
        this.flpFooter.WrapContents = false;
        // 
        // btnClose
        // 
        this.btnClose.BackColor = System.Drawing.Color.White;
        this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnClose.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.btnClose.Location = new System.Drawing.Point(460, 6);
        this.btnClose.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnClose.Name = "btnClose";
        this.btnClose.Size = new System.Drawing.Size(110, 32);
        this.btnClose.TabIndex = 0;
        this.btnClose.Text = "Schließen";
        this.btnClose.UseVisualStyleBackColor = false;
        // 
        // btnEdit
        // 
        this.btnEdit.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        this.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnEdit.FlatAppearance.BorderSize = 0;
        this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnEdit.ForeColor = System.Drawing.Color.White;
        this.btnEdit.Location = new System.Drawing.Point(322, 6);
        this.btnEdit.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnEdit.Name = "btnEdit";
        this.btnEdit.Size = new System.Drawing.Size(130, 32);
        this.btnEdit.TabIndex = 1;
        this.btnEdit.Text = "Bearbeiten...";
        this.btnEdit.UseVisualStyleBackColor = false;
        this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
        // 
        // btnDokumente
        // 
        this.btnDokumente.BackColor = System.Drawing.Color.White;
        this.btnDokumente.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnDokumente.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.btnDokumente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnDokumente.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.btnDokumente.Location = new System.Drawing.Point(184, 6);
        this.btnDokumente.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnDokumente.Name = "btnDokumente";
        this.btnDokumente.Size = new System.Drawing.Size(130, 32);
        this.btnDokumente.TabIndex = 2;
        this.btnDokumente.Text = "Dokumente...";
        this.btnDokumente.UseVisualStyleBackColor = false;
        this.btnDokumente.Click += new System.EventHandler(this.btnDokumente_Click);
        // 
        // ImmobilieDetailsDialog
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        this.CancelButton = this.btnClose;
        this.ClientSize = new System.Drawing.Size(620, 560);
        this.Controls.Add(this.tlpRoot);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "ImmobilieDetailsDialog";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Immobilien-Details";
        this.tlpRoot.ResumeLayout(false);
        this.grpStammdaten.ResumeLayout(false);
        this.tlpStammdaten.ResumeLayout(false);
        this.grpWohnungen.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.gridWohnungen)).EndInit();
        this.flpFooter.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel tlpRoot;
    private System.Windows.Forms.Label lblHeader;
    private System.Windows.Forms.GroupBox grpStammdaten;
    private System.Windows.Forms.TableLayoutPanel tlpStammdaten;
    private System.Windows.Forms.Label lblIdCaption;
    private System.Windows.Forms.Label lblIdValue;
    private System.Windows.Forms.Label lblBezeichnungCaption;
    private System.Windows.Forms.Label lblBezeichnungValue;
    private System.Windows.Forms.Label lblAdresseCaption;
    private System.Windows.Forms.Label lblAdresseValue;
    private System.Windows.Forms.Label lblFlurnummerCaption;
    private System.Windows.Forms.Label lblFlurnummerValue;
    private System.Windows.Forms.Label lblWohnungenCaption;
    private System.Windows.Forms.Label lblWohnungenValue;
    private System.Windows.Forms.Label lblGesamtflaecheCaption;
    private System.Windows.Forms.Label lblGesamtflaecheValue;
    private System.Windows.Forms.Label lblGesamtmieteCaption;
    private System.Windows.Forms.Label lblGesamtmieteValue;
    private System.Windows.Forms.GroupBox grpWohnungen;
    private System.Windows.Forms.DataGridView gridWohnungen;
    private System.Windows.Forms.DataGridViewTextBoxColumn colBezeichnung;
    private System.Windows.Forms.DataGridViewTextBoxColumn colWohnflaeche;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAnzahlRaeume;
    private System.Windows.Forms.DataGridViewTextBoxColumn colMieter;
    private System.Windows.Forms.FlowLayoutPanel flpFooter;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.Button btnEdit;
    private System.Windows.Forms.Button btnDokumente;
}
