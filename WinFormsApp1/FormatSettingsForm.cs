using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class FormatSettingsForm : Form
    {
        private readonly RichTextBox targetRichTextBox;
        private Color selectedColor;
        private FontStyle selectedStyle;

        public FormatSettingsForm(RichTextBox richTextBox)
        {
            InitializeComponent();
            targetRichTextBox = richTextBox;
            StartPosition = FormStartPosition.CenterParent;
            Load += FormatSettingsForm_Load;
        }

        private void FormatSettingsForm_Load(object sender, EventArgs e)
        {
            cmbFonts.Items.AddRange(new string[] { "Segoe UI", "Arial", "Times New Roman", "Calibri", "Tahoma" });
            cmbStyle.Items.AddRange(new string[] { "Regular", "Bold", "Italic" });

            if (cmbFonts.Items.Count > 0) cmbFonts.SelectedIndex = 0;
            cmbStyle.SelectedIndex = 0;
            nudFontSize.Value = 12;

            if (targetRichTextBox != null && targetRichTextBox.SelectionFont != null)
            {
                cmbFonts.SelectedItem = targetRichTextBox.SelectionFont.Name;
                nudFontSize.Value = (decimal)targetRichTextBox.SelectionFont.Size;
                cmbStyle.SelectedItem = targetRichTextBox.SelectionFont.Style.ToString();
                selectedColor = targetRichTextBox.SelectionColor;
            }
            else selectedColor = Color.Black;

            UpdateSamplePreview();

            cmbFonts.SelectedIndexChanged += (_, __) => UpdateSamplePreview();
            cmbStyle.SelectedIndexChanged += (_, __) => UpdateSamplePreview();
            nudFontSize.ValueChanged += (_, __) => UpdateSamplePreview();
            chkUnderline.CheckedChanged += (_, __) => UpdateSamplePreview();
            chkStrikeout.CheckedChanged += (_, __) => UpdateSamplePreview();
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog dlg = new ColorDialog())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    selectedColor = dlg.Color;
                    UpdateSamplePreview();
                }
            }
        }

        private void UpdateSamplePreview()
        {
            string fontName = cmbFonts.SelectedItem?.ToString() ?? "Segoe UI";
            float fontSize = (float)nudFontSize.Value;

            FontStyle style = FontStyle.Regular;
            string styleText = cmbStyle.SelectedItem?.ToString() ?? "Regular";

            if (styleText == "Bold") style |= FontStyle.Bold;
            if (styleText == "Italic") style |= FontStyle.Italic;
            if (chkUnderline.Checked) style |= FontStyle.Underline;
            if (chkStrikeout.Checked) style |= FontStyle.Strikeout;

            selectedStyle = style;

            lblSample.Font = new Font(fontName, fontSize, style);
            lblSample.ForeColor = selectedColor;
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (targetRichTextBox == null) return;

            Font newFont = new Font(cmbFonts.SelectedItem?.ToString() ?? "Segoe UI", (float)nudFontSize.Value, selectedStyle);

            if (targetRichTextBox.SelectionLength > 0)
            {
                targetRichTextBox.SelectionFont = newFont;
                targetRichTextBox.SelectionColor = selectedColor;
            }
            else
            {
                targetRichTextBox.SelectAll();
                targetRichTextBox.SelectionFont = newFont;
                targetRichTextBox.SelectionColor = selectedColor;
                targetRichTextBox.SelectionLength = 0;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
