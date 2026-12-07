namespace ImmoManager.UI.Forms;

partial class DokumentDialog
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
        this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
        this.lblTyp = new System.Windows.Forms.Label();
        this.cmbTyp = new System.Windows.Forms.ComboBox();
        this.lblBezeichnung = new System.Windows.Forms.Label();
        this.txtBezeichnung = new System.Windows.Forms.TextBox();
        this.lblDatei = new System.Windows.Forms.Label();
        this.tlpDatei = new System.Windows.Forms.TableLayoutPanel();
        this.txtDateiname = new System.Windows.Forms.TextBox();
        this.btnDateiWaehlen = new System.Windows.Forms.Button();
        this.lblOhneMwst = new System.Windows.Forms.Label();
        this.flpOhneMwst = new System.Windows.Forms.FlowLayoutPanel();
        this.chkOhneMwst = new System.Windows.Forms.CheckBox();
        this.numBetragOhneMwst = new System.Windows.Forms.NumericUpDown();
        this.lblInklMwst = new System.Windows.Forms.Label();
        this.numBetragInklMwst = new System.Windows.Forms.NumericUpDown();
        this.lblHinweis = new System.Windows.Forms.Label();
        this.flpButtons = new System.Windows.Forms.FlowLayoutPanel();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
        this.tlpMain.SuspendLayout();
        this.tlpDatei.SuspendLayout();
        this.flpOhneMwst.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numBetragOhneMwst)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numBetragInklMwst)).BeginInit();
        this.flpButtons.SuspendLayout();
        this.SuspendLayout();
        // 
        // tlpMain
        // 
        this.tlpMain.ColumnCount = 2;
        this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 185F));
        this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpMain.Controls.Add(this.lblTyp, 0, 0);
        this.tlpMain.Controls.Add(this.cmbTyp, 1, 0);
        this.tlpMain.Controls.Add(this.lblBezeichnung, 0, 1);
        this.tlpMain.Controls.Add(this.txtBezeichnung, 1, 1);
        this.tlpMain.Controls.Add(this.lblDatei, 0, 2);
        this.tlpMain.Controls.Add(this.tlpDatei, 1, 2);
        this.tlpMain.Controls.Add(this.lblOhneMwst, 0, 3);
        this.tlpMain.Controls.Add(this.flpOhneMwst, 1, 3);
        this.tlpMain.Controls.Add(this.lblInklMwst, 0, 4);
        this.tlpMain.Controls.Add(this.numBetragInklMwst, 1, 4);
        this.tlpMain.Controls.Add(this.lblHinweis, 0, 5);
        this.tlpMain.Controls.Add(this.flpButtons, 0, 6);
        this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpMain.Location = new System.Drawing.Point(0, 0);
        this.tlpMain.Name = "tlpMain";
        this.tlpMain.Padding = new System.Windows.Forms.Padding(18);
        this.tlpMain.RowCount = 7;
        this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
        this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
        this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
        this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
        this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
        this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
        this.tlpMain.Size = new System.Drawing.Size(580, 340);
        this.tlpMain.TabIndex = 0;
        // 
        // lblTyp
        // 
        this.lblTyp.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblTyp.Location = new System.Drawing.Point(21, 18);
        this.lblTyp.Name = "lblTyp";
        this.lblTyp.Size = new System.Drawing.Size(179, 40);
        this.lblTyp.TabIndex = 0;
        this.lblTyp.Text = "Typ *:";
        this.lblTyp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // cmbTyp
        // 
        this.cmbTyp.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cmbTyp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbTyp.FormattingEnabled = true;
        this.cmbTyp.Items.AddRange(new object[] {
            "Rechnung",
            "Grundsteuer",
            "Sonstiges"});
        this.cmbTyp.Location = new System.Drawing.Point(203, 24);
        this.cmbTyp.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
        this.cmbTyp.Name = "cmbTyp";
        this.cmbTyp.Size = new System.Drawing.Size(359, 24);
        this.cmbTyp.TabIndex = 1;
        // 
        // lblBezeichnung
        // 
        this.lblBezeichnung.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblBezeichnung.Location = new System.Drawing.Point(21, 58);
        this.lblBezeichnung.Name = "lblBezeichnung";
        this.lblBezeichnung.Size = new System.Drawing.Size(179, 40);
        this.lblBezeichnung.TabIndex = 2;
        this.lblBezeichnung.Text = "Bezeichnung *:";
        this.lblBezeichnung.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // txtBezeichnung
        // 
        this.txtBezeichnung.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtBezeichnung.Location = new System.Drawing.Point(203, 64);
        this.txtBezeichnung.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
        this.txtBezeichnung.Name = "txtBezeichnung";
        this.txtBezeichnung.PlaceholderText = "z. B. Grundsteuerbescheid 2026 oder Heizungswartung";
        this.txtBezeichnung.Size = new System.Drawing.Size(359, 24);
        this.txtBezeichnung.TabIndex = 3;
        // 
        // lblDatei
        // 
        this.lblDatei.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblDatei.Location = new System.Drawing.Point(21, 98);
        this.lblDatei.Name = "lblDatei";
        this.lblDatei.Size = new System.Drawing.Size(179, 42);
        this.lblDatei.TabIndex = 4;
        this.lblDatei.Text = "Datei (PDF/Excel/Word) *:";
        this.lblDatei.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // tlpDatei
        // 
        this.tlpDatei.ColumnCount = 2;
        this.tlpDatei.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpDatei.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 128F));
        this.tlpDatei.Controls.Add(this.txtDateiname, 0, 0);
        this.tlpDatei.Controls.Add(this.btnDateiWaehlen, 1, 0);
        this.tlpDatei.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpDatei.Location = new System.Drawing.Point(203, 98);
        this.tlpDatei.Margin = new System.Windows.Forms.Padding(0);
        this.tlpDatei.Name = "tlpDatei";
        this.tlpDatei.RowCount = 1;
        this.tlpDatei.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpDatei.Size = new System.Drawing.Size(359, 42);
        this.tlpDatei.TabIndex = 5;
        // 
        // txtDateiname
        // 
        this.txtDateiname.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtDateiname.Location = new System.Drawing.Point(0, 7);
        this.txtDateiname.Margin = new System.Windows.Forms.Padding(0, 7, 8, 6);
        this.txtDateiname.Name = "txtDateiname";
        this.txtDateiname.PlaceholderText = "Keine Datei ausgewählt";
        this.txtDateiname.ReadOnly = true;
        this.txtDateiname.Size = new System.Drawing.Size(223, 24);
        this.txtDateiname.TabIndex = 0;
        // 
        // btnDateiWaehlen
        // 
        this.btnDateiWaehlen.BackColor = System.Drawing.Color.White;
        this.btnDateiWaehlen.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnDateiWaehlen.Dock = System.Windows.Forms.DockStyle.Fill;
        this.btnDateiWaehlen.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.btnDateiWaehlen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnDateiWaehlen.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.btnDateiWaehlen.Location = new System.Drawing.Point(231, 4);
        this.btnDateiWaehlen.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
        this.btnDateiWaehlen.Name = "btnDateiWaehlen";
        this.btnDateiWaehlen.Size = new System.Drawing.Size(128, 34);
        this.btnDateiWaehlen.TabIndex = 1;
        this.btnDateiWaehlen.Text = "Datei wählen...";
        this.btnDateiWaehlen.UseVisualStyleBackColor = false;
        this.btnDateiWaehlen.Click += new System.EventHandler(this.btnDateiWaehlen_Click);
        // 
        // lblOhneMwst
        // 
        this.lblOhneMwst.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblOhneMwst.Location = new System.Drawing.Point(21, 140);
        this.lblOhneMwst.Name = "lblOhneMwst";
        this.lblOhneMwst.Size = new System.Drawing.Size(179, 40);
        this.lblOhneMwst.TabIndex = 6;
        this.lblOhneMwst.Text = "Betrag ohne MwSt. (€):";
        this.lblOhneMwst.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // flpOhneMwst
        // 
        this.flpOhneMwst.Controls.Add(this.chkOhneMwst);
        this.flpOhneMwst.Controls.Add(this.numBetragOhneMwst);
        this.flpOhneMwst.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flpOhneMwst.Location = new System.Drawing.Point(203, 140);
        this.flpOhneMwst.Margin = new System.Windows.Forms.Padding(0);
        this.flpOhneMwst.Name = "flpOhneMwst";
        this.flpOhneMwst.Size = new System.Drawing.Size(359, 40);
        this.flpOhneMwst.TabIndex = 7;
        this.flpOhneMwst.WrapContents = false;
        // 
        // chkOhneMwst
        // 
        this.chkOhneMwst.AutoSize = true;
        this.chkOhneMwst.Location = new System.Drawing.Point(0, 9);
        this.chkOhneMwst.Margin = new System.Windows.Forms.Padding(0, 9, 10, 0);
        this.chkOhneMwst.Name = "chkOhneMwst";
        this.chkOhneMwst.Size = new System.Drawing.Size(81, 21);
        this.chkOhneMwst.TabIndex = 0;
        this.chkOhneMwst.Text = "Angeben";
        this.chkOhneMwst.UseVisualStyleBackColor = true;
        this.chkOhneMwst.CheckedChanged += new System.EventHandler(this.chkOhneMwst_CheckedChanged);
        // 
        // numBetragOhneMwst
        // 
        this.numBetragOhneMwst.DecimalPlaces = 2;
        this.numBetragOhneMwst.Enabled = false;
        this.numBetragOhneMwst.Increment = new decimal(new int[] { 10, 0, 0, 0 });
        this.numBetragOhneMwst.Location = new System.Drawing.Point(91, 7);
        this.numBetragOhneMwst.Margin = new System.Windows.Forms.Padding(0, 7, 0, 0);
        this.numBetragOhneMwst.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
        this.numBetragOhneMwst.Name = "numBetragOhneMwst";
        this.numBetragOhneMwst.Size = new System.Drawing.Size(160, 24);
        this.numBetragOhneMwst.TabIndex = 1;
        this.numBetragOhneMwst.ThousandsSeparator = true;
        // 
        // lblInklMwst
        // 
        this.lblInklMwst.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblInklMwst.Location = new System.Drawing.Point(21, 180);
        this.lblInklMwst.Name = "lblInklMwst";
        this.lblInklMwst.Size = new System.Drawing.Size(179, 40);
        this.lblInklMwst.TabIndex = 8;
        this.lblInklMwst.Text = "Betrag inkl. MwSt. (€) *:";
        this.lblInklMwst.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // numBetragInklMwst
        // 
        this.numBetragInklMwst.DecimalPlaces = 2;
        this.numBetragInklMwst.Increment = new decimal(new int[] { 10, 0, 0, 0 });
        this.numBetragInklMwst.Location = new System.Drawing.Point(203, 187);
        this.numBetragInklMwst.Margin = new System.Windows.Forms.Padding(0, 7, 0, 5);
        this.numBetragInklMwst.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
        this.numBetragInklMwst.Name = "numBetragInklMwst";
        this.numBetragInklMwst.Size = new System.Drawing.Size(160, 24);
        this.numBetragInklMwst.TabIndex = 9;
        this.numBetragInklMwst.ThousandsSeparator = true;
        // 
        // lblHinweis
        // 
        this.tlpMain.SetColumnSpan(this.lblHinweis, 2);
        this.lblHinweis.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblHinweis.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblHinweis.Location = new System.Drawing.Point(21, 220);
        this.lblHinweis.Name = "lblHinweis";
        this.lblHinweis.Size = new System.Drawing.Size(538, 58);
        this.lblHinweis.TabIndex = 10;
        this.lblHinweis.Text = "Unterstützte Formate: PDF (.pdf), Excel (.xls, .xlsx), Word (.doc, .docx). * Pflichtfelder";
        this.lblHinweis.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
        // 
        // flpButtons
        // 
        this.tlpMain.SetColumnSpan(this.flpButtons, 2);
        this.flpButtons.Controls.Add(this.btnSave);
        this.flpButtons.Controls.Add(this.btnCancel);
        this.flpButtons.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flpButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.flpButtons.Location = new System.Drawing.Point(21, 281);
        this.flpButtons.Name = "flpButtons";
        this.flpButtons.Size = new System.Drawing.Size(538, 38);
        this.flpButtons.TabIndex = 11;
        this.flpButtons.WrapContents = false;
        // 
        // btnSave
        // 
        this.btnSave.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSave.FlatAppearance.BorderSize = 0;
        this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSave.ForeColor = System.Drawing.Color.White;
        this.btnSave.Location = new System.Drawing.Point(410, 0);
        this.btnSave.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(120, 32);
        this.btnSave.TabIndex = 0;
        this.btnSave.Text = "Speichern";
        this.btnSave.UseVisualStyleBackColor = false;
        this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
        // 
        // btnCancel
        // 
        this.btnCancel.BackColor = System.Drawing.Color.White;
        this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.btnCancel.Location = new System.Drawing.Point(292, 0);
        this.btnCancel.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(110, 32);
        this.btnCancel.TabIndex = 1;
        this.btnCancel.Text = "Abbrechen";
        this.btnCancel.UseVisualStyleBackColor = false;
        // 
        // openFileDialog
        // 
        this.openFileDialog.Filter = "Unterstützte Dokumente (*.pdf;*.xls;*.xlsx;*.doc;*.docx)|*.pdf;*.xls;*.xlsx;*.doc;*.docx|PDF-Dokumente (*.pdf)|*.pdf|Excel-Dateien (*.xls;*.xlsx)|*.xls;*.xlsx|Word-Dokumente (*.doc;*.docx)|*.doc;*.docx";
        this.openFileDialog.Title = "Dokument auswählen";
        // 
        // DokumentDialog
        // 
        this.AcceptButton = this.btnSave;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        this.CancelButton = this.btnCancel;
        this.ClientSize = new System.Drawing.Size(580, 340);
        this.Controls.Add(this.tlpMain);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "DokumentDialog";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Dokument";
        this.tlpMain.ResumeLayout(false);
        this.tlpMain.PerformLayout();
        this.tlpDatei.ResumeLayout(false);
        this.tlpDatei.PerformLayout();
        this.flpOhneMwst.ResumeLayout(false);
        this.flpOhneMwst.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numBetragOhneMwst)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numBetragInklMwst)).EndInit();
        this.flpButtons.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel tlpMain;
    private System.Windows.Forms.Label lblTyp;
    private System.Windows.Forms.ComboBox cmbTyp;
    private System.Windows.Forms.Label lblBezeichnung;
    private System.Windows.Forms.TextBox txtBezeichnung;
    private System.Windows.Forms.Label lblDatei;
    private System.Windows.Forms.TableLayoutPanel tlpDatei;
    private System.Windows.Forms.TextBox txtDateiname;
    private System.Windows.Forms.Button btnDateiWaehlen;
    private System.Windows.Forms.Label lblOhneMwst;
    private System.Windows.Forms.FlowLayoutPanel flpOhneMwst;
    private System.Windows.Forms.CheckBox chkOhneMwst;
    private System.Windows.Forms.NumericUpDown numBetragOhneMwst;
    private System.Windows.Forms.Label lblInklMwst;
    private System.Windows.Forms.NumericUpDown numBetragInklMwst;
    private System.Windows.Forms.Label lblHinweis;
    private System.Windows.Forms.FlowLayoutPanel flpButtons;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.OpenFileDialog openFileDialog;
}
