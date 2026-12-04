namespace ImmoManager.UI.Forms;

partial class MieterZuweisenDialog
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
        this.lblHeader = new System.Windows.Forms.Label();
        this.pnlSelectionHeader = new System.Windows.Forms.Panel();
        this.lblMieterCaption = new System.Windows.Forms.Label();
        this.btnClearSelection = new System.Windows.Forms.Button();
        this.clbMieter = new System.Windows.Forms.CheckedListBox();
        this.pnlPreview = new System.Windows.Forms.Panel();
        this.lblDetails = new System.Windows.Forms.Label();
        this.flpFooter = new System.Windows.Forms.FlowLayoutPanel();
        this.btnOk = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.tlpRoot.SuspendLayout();
        this.pnlSelectionHeader.SuspendLayout();
        this.pnlPreview.SuspendLayout();
        this.flpFooter.SuspendLayout();
        this.SuspendLayout();
        // 
        // tlpRoot
        // 
        this.tlpRoot.ColumnCount = 1;
        this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpRoot.Controls.Add(this.lblHeader, 0, 0);
        this.tlpRoot.Controls.Add(this.pnlSelectionHeader, 0, 1);
        this.tlpRoot.Controls.Add(this.clbMieter, 0, 2);
        this.tlpRoot.Controls.Add(this.pnlPreview, 0, 3);
        this.tlpRoot.Controls.Add(this.flpFooter, 0, 4);
        this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpRoot.Location = new System.Drawing.Point(0, 0);
        this.tlpRoot.Name = "tlpRoot";
        this.tlpRoot.Padding = new System.Windows.Forms.Padding(18);
        this.tlpRoot.RowCount = 5;
        this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
        this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
        this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 118F));
        this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
        this.tlpRoot.Size = new System.Drawing.Size(580, 470);
        this.tlpRoot.TabIndex = 0;
        // 
        // lblHeader
        // 
        this.lblHeader.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
        this.lblHeader.Location = new System.Drawing.Point(21, 18);
        this.lblHeader.Name = "lblHeader";
        this.lblHeader.Size = new System.Drawing.Size(538, 48);
        this.lblHeader.TabIndex = 0;
        this.lblHeader.Text = "Immobilie / Wohnung";
        // 
        // pnlSelectionHeader
        // 
        this.pnlSelectionHeader.Controls.Add(this.lblMieterCaption);
        this.pnlSelectionHeader.Controls.Add(this.btnClearSelection);
        this.pnlSelectionHeader.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlSelectionHeader.Location = new System.Drawing.Point(18, 66);
        this.pnlSelectionHeader.Margin = new System.Windows.Forms.Padding(0);
        this.pnlSelectionHeader.Name = "pnlSelectionHeader";
        this.pnlSelectionHeader.Size = new System.Drawing.Size(544, 34);
        this.pnlSelectionHeader.TabIndex = 1;
        // 
        // lblMieterCaption
        // 
        this.lblMieterCaption.AutoSize = true;
        this.lblMieterCaption.Location = new System.Drawing.Point(2, 10);
        this.lblMieterCaption.Name = "lblMieterCaption";
        this.lblMieterCaption.Size = new System.Drawing.Size(277, 17);
        this.lblMieterCaption.TabIndex = 0;
        this.lblMieterCaption.Text = "Mieter auswählen (Mehrfachauswahl möglich):";
        // 
        // btnClearSelection
        // 
        this.btnClearSelection.BackColor = System.Drawing.Color.White;
        this.btnClearSelection.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnClearSelection.Dock = System.Windows.Forms.DockStyle.Right;
        this.btnClearSelection.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.btnClearSelection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnClearSelection.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.btnClearSelection.Location = new System.Drawing.Point(424, 0);
        this.btnClearSelection.Name = "btnClearSelection";
        this.btnClearSelection.Size = new System.Drawing.Size(120, 34);
        this.btnClearSelection.TabIndex = 1;
        this.btnClearSelection.Text = "Alle abwählen";
        this.btnClearSelection.UseVisualStyleBackColor = false;
        this.btnClearSelection.Click += new System.EventHandler(this.btnClearSelection_Click);
        // 
        // clbMieter
        // 
        this.clbMieter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.clbMieter.CheckOnClick = true;
        this.clbMieter.Dock = System.Windows.Forms.DockStyle.Fill;
        this.clbMieter.FormattingEnabled = true;
        this.clbMieter.IntegralHeight = false;
        this.clbMieter.Location = new System.Drawing.Point(18, 106);
        this.clbMieter.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
        this.clbMieter.Name = "clbMieter";
        this.clbMieter.Size = new System.Drawing.Size(544, 178);
        this.clbMieter.TabIndex = 2;
        this.clbMieter.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.clbMieter_ItemCheck);
        // 
        // pnlPreview
        // 
        this.pnlPreview.BackColor = System.Drawing.Color.White;
        this.pnlPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.pnlPreview.Controls.Add(this.lblDetails);
        this.pnlPreview.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlPreview.Location = new System.Drawing.Point(18, 294);
        this.pnlPreview.Margin = new System.Windows.Forms.Padding(0, 4, 0, 8);
        this.pnlPreview.Name = "pnlPreview";
        this.pnlPreview.Padding = new System.Windows.Forms.Padding(10);
        this.pnlPreview.Size = new System.Drawing.Size(544, 106);
        this.pnlPreview.TabIndex = 3;
        // 
        // lblDetails
        // 
        this.lblDetails.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblDetails.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.lblDetails.Location = new System.Drawing.Point(10, 10);
        this.lblDetails.Name = "lblDetails";
        this.lblDetails.Size = new System.Drawing.Size(522, 84);
        this.lblDetails.TabIndex = 0;
        // 
        // flpFooter
        // 
        this.flpFooter.Controls.Add(this.btnOk);
        this.flpFooter.Controls.Add(this.btnCancel);
        this.flpFooter.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flpFooter.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.flpFooter.Location = new System.Drawing.Point(21, 411);
        this.flpFooter.Name = "flpFooter";
        this.flpFooter.Size = new System.Drawing.Size(538, 38);
        this.flpFooter.TabIndex = 4;
        this.flpFooter.WrapContents = false;
        // 
        // btnOk
        // 
        this.btnOk.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        this.btnOk.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
        this.btnOk.FlatAppearance.BorderSize = 0;
        this.btnOk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnOk.ForeColor = System.Drawing.Color.White;
        this.btnOk.Location = new System.Drawing.Point(405, 0);
        this.btnOk.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnOk.Name = "btnOk";
        this.btnOk.Size = new System.Drawing.Size(125, 32);
        this.btnOk.TabIndex = 0;
        this.btnOk.Text = "Übernehmen";
        this.btnOk.UseVisualStyleBackColor = false;
        // 
        // btnCancel
        // 
        this.btnCancel.BackColor = System.Drawing.Color.White;
        this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.btnCancel.Location = new System.Drawing.Point(287, 0);
        this.btnCancel.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(110, 32);
        this.btnCancel.TabIndex = 1;
        this.btnCancel.Text = "Abbrechen";
        this.btnCancel.UseVisualStyleBackColor = false;
        // 
        // MieterZuweisenDialog
        // 
        this.AcceptButton = this.btnOk;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        this.CancelButton = this.btnCancel;
        this.ClientSize = new System.Drawing.Size(580, 470);
        this.Controls.Add(this.tlpRoot);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "MieterZuweisenDialog";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Mieter mit Wohnung verknüpfen";
        this.tlpRoot.ResumeLayout(false);
        this.pnlSelectionHeader.ResumeLayout(false);
        this.pnlSelectionHeader.PerformLayout();
        this.pnlPreview.ResumeLayout(false);
        this.flpFooter.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel tlpRoot;
    private System.Windows.Forms.Label lblHeader;
    private System.Windows.Forms.Panel pnlSelectionHeader;
    private System.Windows.Forms.Label lblMieterCaption;
    private System.Windows.Forms.Button btnClearSelection;
    private System.Windows.Forms.CheckedListBox clbMieter;
    private System.Windows.Forms.Panel pnlPreview;
    private System.Windows.Forms.Label lblDetails;
    private System.Windows.Forms.FlowLayoutPanel flpFooter;
    private System.Windows.Forms.Button btnOk;
    private System.Windows.Forms.Button btnCancel;
}
