namespace ImmoManager.UI.Forms;

partial class MainForm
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
        this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
        this.pnlHeader = new System.Windows.Forms.Panel();
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblSubtitle = new System.Windows.Forms.Label();
        this.lblBackendBadge = new System.Windows.Forms.Label();
        this.tlpKpis = new System.Windows.Forms.TableLayoutPanel();
        this.pnlKpiImmobilien = new System.Windows.Forms.Panel();
        this.lblKpiImmobilienValue = new System.Windows.Forms.Label();
        this.lblKpiImmobilienTitle = new System.Windows.Forms.Label();
        this.pnlKpiWohnungen = new System.Windows.Forms.Panel();
        this.lblKpiWohnungenValue = new System.Windows.Forms.Label();
        this.lblKpiWohnungenTitle = new System.Windows.Forms.Label();
        this.pnlKpiMiete = new System.Windows.Forms.Panel();
        this.lblKpiMieteValue = new System.Windows.Forms.Label();
        this.lblKpiMieteTitle = new System.Windows.Forms.Label();
        this.pnlKpiKaution = new System.Windows.Forms.Panel();
        this.lblKpiKautionValue = new System.Windows.Forms.Label();
        this.lblKpiKautionTitle = new System.Windows.Forms.Label();
        this.tabMain = new System.Windows.Forms.TabControl();
        this.tabImmobilien = new System.Windows.Forms.TabPage();
        this.immobilienControl = new ImmoManager.UI.Controls.ImmobilienWohnungenControl();
        this.tabMieter = new System.Windows.Forms.TabPage();
        this.mieterControl = new ImmoManager.UI.Controls.MieterControl();
        this.tabVermietung = new System.Windows.Forms.TabPage();
        this.vermietungControl = new ImmoManager.UI.Controls.VermietungControl();
        this.tlpRoot.SuspendLayout();
        this.pnlHeader.SuspendLayout();
        this.tlpKpis.SuspendLayout();
        this.pnlKpiImmobilien.SuspendLayout();
        this.pnlKpiWohnungen.SuspendLayout();
        this.pnlKpiMiete.SuspendLayout();
        this.pnlKpiKaution.SuspendLayout();
        this.tabMain.SuspendLayout();
        this.tabImmobilien.SuspendLayout();
        this.tabMieter.SuspendLayout();
        this.tabVermietung.SuspendLayout();
        this.SuspendLayout();
        // 
        // tlpRoot
        // 
        this.tlpRoot.ColumnCount = 1;
        this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpRoot.Controls.Add(this.pnlHeader, 0, 0);
        this.tlpRoot.Controls.Add(this.tlpKpis, 0, 1);
        this.tlpRoot.Controls.Add(this.tabMain, 0, 2);
        this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpRoot.Location = new System.Drawing.Point(0, 0);
        this.tlpRoot.Name = "tlpRoot";
        this.tlpRoot.RowCount = 3;
        this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
        this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 86F));
        this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpRoot.Size = new System.Drawing.Size(1264, 761);
        this.tlpRoot.TabIndex = 0;
        // 
        // pnlHeader
        // 
        this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(30, 58, 95);
        this.pnlHeader.Controls.Add(this.lblTitle);
        this.pnlHeader.Controls.Add(this.lblSubtitle);
        this.pnlHeader.Controls.Add(this.lblBackendBadge);
        this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlHeader.Location = new System.Drawing.Point(0, 0);
        this.pnlHeader.Margin = new System.Windows.Forms.Padding(0);
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Padding = new System.Windows.Forms.Padding(18, 10, 18, 10);
        this.pnlHeader.Size = new System.Drawing.Size(1264, 62);
        this.pnlHeader.TabIndex = 0;
        // 
        // lblTitle
        // 
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.ForeColor = System.Drawing.Color.White;
        this.lblTitle.Location = new System.Drawing.Point(18, 8);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(152, 28);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "ImmoManager";
        // 
        // lblSubtitle
        // 
        this.lblSubtitle.AutoSize = true;
        this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
        this.lblSubtitle.Location = new System.Drawing.Point(20, 36);
        this.lblSubtitle.Name = "lblSubtitle";
        this.lblSubtitle.Size = new System.Drawing.Size(347, 15);
        this.lblSubtitle.TabIndex = 1;
        this.lblSubtitle.Text = "Verwaltung vermieteter Immobilien, Wohnungen, Räume & Mieter";
        // 
        // lblBackendBadge
        // 
        this.lblBackendBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.lblBackendBadge.AutoSize = true;
        this.lblBackendBadge.BackColor = System.Drawing.Color.FromArgb(51, 84, 128);
        this.lblBackendBadge.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblBackendBadge.ForeColor = System.Drawing.Color.White;
        this.lblBackendBadge.Location = new System.Drawing.Point(1110, 16);
        this.lblBackendBadge.Name = "lblBackendBadge";
        this.lblBackendBadge.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
        this.lblBackendBadge.Size = new System.Drawing.Size(134, 29);
        this.lblBackendBadge.TabIndex = 2;
        this.lblBackendBadge.Text = "Backend: SQLite";
        // 
        // tlpKpis
        // 
        this.tlpKpis.ColumnCount = 4;
        this.tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.tlpKpis.Controls.Add(this.pnlKpiImmobilien, 0, 0);
        this.tlpKpis.Controls.Add(this.pnlKpiWohnungen, 1, 0);
        this.tlpKpis.Controls.Add(this.pnlKpiMiete, 2, 0);
        this.tlpKpis.Controls.Add(this.pnlKpiKaution, 3, 0);
        this.tlpKpis.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpKpis.Location = new System.Drawing.Point(0, 62);
        this.tlpKpis.Margin = new System.Windows.Forms.Padding(0);
        this.tlpKpis.Name = "tlpKpis";
        this.tlpKpis.Padding = new System.Windows.Forms.Padding(12, 10, 12, 6);
        this.tlpKpis.RowCount = 1;
        this.tlpKpis.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpKpis.Size = new System.Drawing.Size(1264, 86);
        this.tlpKpis.TabIndex = 1;
        // 
        // pnlKpiImmobilien
        // 
        this.pnlKpiImmobilien.BackColor = System.Drawing.Color.White;
        this.pnlKpiImmobilien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.pnlKpiImmobilien.Controls.Add(this.lblKpiImmobilienValue);
        this.pnlKpiImmobilien.Controls.Add(this.lblKpiImmobilienTitle);
        this.pnlKpiImmobilien.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlKpiImmobilien.Location = new System.Drawing.Point(16, 10);
        this.pnlKpiImmobilien.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this.pnlKpiImmobilien.Name = "pnlKpiImmobilien";
        this.pnlKpiImmobilien.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
        this.pnlKpiImmobilien.Size = new System.Drawing.Size(302, 70);
        this.pnlKpiImmobilien.TabIndex = 0;
        // 
        // lblKpiImmobilienValue
        // 
        this.lblKpiImmobilienValue.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblKpiImmobilienValue.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblKpiImmobilienValue.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
        this.lblKpiImmobilienValue.Location = new System.Drawing.Point(12, 26);
        this.lblKpiImmobilienValue.Name = "lblKpiImmobilienValue";
        this.lblKpiImmobilienValue.Size = new System.Drawing.Size(276, 34);
        this.lblKpiImmobilienValue.TabIndex = 1;
        this.lblKpiImmobilienValue.Text = "–";
        this.lblKpiImmobilienValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // lblKpiImmobilienTitle
        // 
        this.lblKpiImmobilienTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblKpiImmobilienTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblKpiImmobilienTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblKpiImmobilienTitle.Location = new System.Drawing.Point(12, 8);
        this.lblKpiImmobilienTitle.Name = "lblKpiImmobilienTitle";
        this.lblKpiImmobilienTitle.Size = new System.Drawing.Size(276, 18);
        this.lblKpiImmobilienTitle.TabIndex = 0;
        this.lblKpiImmobilienTitle.Text = "Immobilien";
        // 
        // pnlKpiWohnungen
        // 
        this.pnlKpiWohnungen.BackColor = System.Drawing.Color.White;
        this.pnlKpiWohnungen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.pnlKpiWohnungen.Controls.Add(this.lblKpiWohnungenValue);
        this.pnlKpiWohnungen.Controls.Add(this.lblKpiWohnungenTitle);
        this.pnlKpiWohnungen.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlKpiWohnungen.Location = new System.Drawing.Point(326, 10);
        this.pnlKpiWohnungen.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this.pnlKpiWohnungen.Name = "pnlKpiWohnungen";
        this.pnlKpiWohnungen.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
        this.pnlKpiWohnungen.Size = new System.Drawing.Size(302, 70);
        this.pnlKpiWohnungen.TabIndex = 1;
        // 
        // lblKpiWohnungenValue
        // 
        this.lblKpiWohnungenValue.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblKpiWohnungenValue.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblKpiWohnungenValue.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
        this.lblKpiWohnungenValue.Location = new System.Drawing.Point(12, 26);
        this.lblKpiWohnungenValue.Name = "lblKpiWohnungenValue";
        this.lblKpiWohnungenValue.Size = new System.Drawing.Size(276, 34);
        this.lblKpiWohnungenValue.TabIndex = 1;
        this.lblKpiWohnungenValue.Text = "–";
        this.lblKpiWohnungenValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // lblKpiWohnungenTitle
        // 
        this.lblKpiWohnungenTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblKpiWohnungenTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblKpiWohnungenTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblKpiWohnungenTitle.Location = new System.Drawing.Point(12, 8);
        this.lblKpiWohnungenTitle.Name = "lblKpiWohnungenTitle";
        this.lblKpiWohnungenTitle.Size = new System.Drawing.Size(276, 18);
        this.lblKpiWohnungenTitle.TabIndex = 0;
        this.lblKpiWohnungenTitle.Text = "Wohnungen (vermietet / gesamt)";
        // 
        // pnlKpiMiete
        // 
        this.pnlKpiMiete.BackColor = System.Drawing.Color.White;
        this.pnlKpiMiete.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.pnlKpiMiete.Controls.Add(this.lblKpiMieteValue);
        this.pnlKpiMiete.Controls.Add(this.lblKpiMieteTitle);
        this.pnlKpiMiete.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlKpiMiete.Location = new System.Drawing.Point(636, 10);
        this.pnlKpiMiete.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this.pnlKpiMiete.Name = "pnlKpiMiete";
        this.pnlKpiMiete.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
        this.pnlKpiMiete.Size = new System.Drawing.Size(302, 70);
        this.pnlKpiMiete.TabIndex = 2;
        // 
        // lblKpiMieteValue
        // 
        this.lblKpiMieteValue.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblKpiMieteValue.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblKpiMieteValue.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
        this.lblKpiMieteValue.Location = new System.Drawing.Point(12, 26);
        this.lblKpiMieteValue.Name = "lblKpiMieteValue";
        this.lblKpiMieteValue.Size = new System.Drawing.Size(276, 34);
        this.lblKpiMieteValue.TabIndex = 1;
        this.lblKpiMieteValue.Text = "–";
        this.lblKpiMieteValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // lblKpiMieteTitle
        // 
        this.lblKpiMieteTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblKpiMieteTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblKpiMieteTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblKpiMieteTitle.Location = new System.Drawing.Point(12, 8);
        this.lblKpiMieteTitle.Name = "lblKpiMieteTitle";
        this.lblKpiMieteTitle.Size = new System.Drawing.Size(276, 18);
        this.lblKpiMieteTitle.TabIndex = 0;
        this.lblKpiMieteTitle.Text = "Monatliche Gesamtmiete (aktiv)";
        // 
        // pnlKpiKaution
        // 
        this.pnlKpiKaution.BackColor = System.Drawing.Color.White;
        this.pnlKpiKaution.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.pnlKpiKaution.Controls.Add(this.lblKpiKautionValue);
        this.pnlKpiKaution.Controls.Add(this.lblKpiKautionTitle);
        this.pnlKpiKaution.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlKpiKaution.Location = new System.Drawing.Point(946, 10);
        this.pnlKpiKaution.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this.pnlKpiKaution.Name = "pnlKpiKaution";
        this.pnlKpiKaution.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
        this.pnlKpiKaution.Size = new System.Drawing.Size(302, 70);
        this.pnlKpiKaution.TabIndex = 3;
        // 
        // lblKpiKautionValue
        // 
        this.lblKpiKautionValue.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblKpiKautionValue.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblKpiKautionValue.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
        this.lblKpiKautionValue.Location = new System.Drawing.Point(12, 26);
        this.lblKpiKautionValue.Name = "lblKpiKautionValue";
        this.lblKpiKautionValue.Size = new System.Drawing.Size(276, 34);
        this.lblKpiKautionValue.TabIndex = 1;
        this.lblKpiKautionValue.Text = "–";
        this.lblKpiKautionValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // lblKpiKautionTitle
        // 
        this.lblKpiKautionTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblKpiKautionTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblKpiKautionTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblKpiKautionTitle.Location = new System.Drawing.Point(12, 8);
        this.lblKpiKautionTitle.Name = "lblKpiKautionTitle";
        this.lblKpiKautionTitle.Size = new System.Drawing.Size(276, 18);
        this.lblKpiKautionTitle.TabIndex = 0;
        this.lblKpiKautionTitle.Text = "Verwaltete Kautionen (aktiv)";
        // 
        // tabMain
        // 
        this.tabMain.Controls.Add(this.tabImmobilien);
        this.tabMain.Controls.Add(this.tabMieter);
        this.tabMain.Controls.Add(this.tabVermietung);
        this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tabMain.Location = new System.Drawing.Point(3, 151);
        this.tabMain.Name = "tabMain";
        this.tabMain.Padding = new System.Drawing.Point(14, 6);
        this.tabMain.SelectedIndex = 0;
        this.tabMain.Size = new System.Drawing.Size(1258, 607);
        this.tabMain.TabIndex = 2;
        // 
        // tabImmobilien
        // 
        this.tabImmobilien.Controls.Add(this.immobilienControl);
        this.tabImmobilien.Location = new System.Drawing.Point(4, 30);
        this.tabImmobilien.Name = "tabImmobilien";
        this.tabImmobilien.Size = new System.Drawing.Size(1250, 573);
        this.tabImmobilien.TabIndex = 0;
        this.tabImmobilien.Text = "Immobilien & Wohnungen";
        this.tabImmobilien.UseVisualStyleBackColor = true;
        // 
        // immobilienControl
        // 
        this.immobilienControl.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        this.immobilienControl.Dock = System.Windows.Forms.DockStyle.Fill;
        this.immobilienControl.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.immobilienControl.Location = new System.Drawing.Point(0, 0);
        this.immobilienControl.Name = "immobilienControl";
        this.immobilienControl.Padding = new System.Windows.Forms.Padding(12);
        this.immobilienControl.Size = new System.Drawing.Size(1250, 573);
        this.immobilienControl.TabIndex = 0;
        // 
        // tabMieter
        // 
        this.tabMieter.Controls.Add(this.mieterControl);
        this.tabMieter.Location = new System.Drawing.Point(4, 30);
        this.tabMieter.Name = "tabMieter";
        this.tabMieter.Size = new System.Drawing.Size(1250, 573);
        this.tabMieter.TabIndex = 1;
        this.tabMieter.Text = "Mieter";
        this.tabMieter.UseVisualStyleBackColor = true;
        // 
        // mieterControl
        // 
        this.mieterControl.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        this.mieterControl.Dock = System.Windows.Forms.DockStyle.Fill;
        this.mieterControl.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.mieterControl.Location = new System.Drawing.Point(0, 0);
        this.mieterControl.Name = "mieterControl";
        this.mieterControl.Padding = new System.Windows.Forms.Padding(12);
        this.mieterControl.Size = new System.Drawing.Size(1250, 573);
        this.mieterControl.TabIndex = 0;
        // 
        // tabVermietung
        // 
        this.tabVermietung.Controls.Add(this.vermietungControl);
        this.tabVermietung.Location = new System.Drawing.Point(4, 30);
        this.tabVermietung.Name = "tabVermietung";
        this.tabVermietung.Size = new System.Drawing.Size(1250, 573);
        this.tabVermietung.TabIndex = 2;
        this.tabVermietung.Text = "Vermietungsübersicht";
        this.tabVermietung.UseVisualStyleBackColor = true;
        // 
        // vermietungControl
        // 
        this.vermietungControl.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        this.vermietungControl.Dock = System.Windows.Forms.DockStyle.Fill;
        this.vermietungControl.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.vermietungControl.Location = new System.Drawing.Point(0, 0);
        this.vermietungControl.Name = "vermietungControl";
        this.vermietungControl.Padding = new System.Windows.Forms.Padding(12);
        this.vermietungControl.Size = new System.Drawing.Size(1250, 573);
        this.vermietungControl.TabIndex = 0;
        // 
        // MainForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        this.ClientSize = new System.Drawing.Size(1264, 761);
        this.Controls.Add(this.tlpRoot);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.MinimumSize = new System.Drawing.Size(1100, 700);
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "ImmoManager – Immobilien- & Mietverwaltung";
        this.Shown += new System.EventHandler(this.MainForm_Shown);
        this.tlpRoot.ResumeLayout(false);
        this.pnlHeader.ResumeLayout(false);
        this.pnlHeader.PerformLayout();
        this.tlpKpis.ResumeLayout(false);
        this.pnlKpiImmobilien.ResumeLayout(false);
        this.pnlKpiWohnungen.ResumeLayout(false);
        this.pnlKpiMiete.ResumeLayout(false);
        this.pnlKpiKaution.ResumeLayout(false);
        this.tabMain.ResumeLayout(false);
        this.tabImmobilien.ResumeLayout(false);
        this.tabMieter.ResumeLayout(false);
        this.tabVermietung.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel tlpRoot;
    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblSubtitle;
    private System.Windows.Forms.Label lblBackendBadge;
    private System.Windows.Forms.TableLayoutPanel tlpKpis;
    private System.Windows.Forms.Panel pnlKpiImmobilien;
    private System.Windows.Forms.Label lblKpiImmobilienTitle;
    private System.Windows.Forms.Label lblKpiImmobilienValue;
    private System.Windows.Forms.Panel pnlKpiWohnungen;
    private System.Windows.Forms.Label lblKpiWohnungenTitle;
    private System.Windows.Forms.Label lblKpiWohnungenValue;
    private System.Windows.Forms.Panel pnlKpiMiete;
    private System.Windows.Forms.Label lblKpiMieteTitle;
    private System.Windows.Forms.Label lblKpiMieteValue;
    private System.Windows.Forms.Panel pnlKpiKaution;
    private System.Windows.Forms.Label lblKpiKautionTitle;
    private System.Windows.Forms.Label lblKpiKautionValue;
    private System.Windows.Forms.TabControl tabMain;
    private System.Windows.Forms.TabPage tabImmobilien;
    private ImmoManager.UI.Controls.ImmobilienWohnungenControl immobilienControl;
    private System.Windows.Forms.TabPage tabMieter;
    private ImmoManager.UI.Controls.MieterControl mieterControl;
    private System.Windows.Forms.TabPage tabVermietung;
    private ImmoManager.UI.Controls.VermietungControl vermietungControl;
}
