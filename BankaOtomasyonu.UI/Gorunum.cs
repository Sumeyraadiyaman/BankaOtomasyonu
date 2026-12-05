using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using System.Diagnostics;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrintingLinks;

namespace BankaOtomasyonu.UI;

public static class Gorunum
{
    public static readonly Color Lacivert = Color.FromArgb(0x04, 0x2C, 0x53);
    public static readonly Color Yesil = Color.FromArgb(0x1D, 0x9E, 0x75);
    public static readonly Color Kirmizi = Color.FromArgb(0xD9, 0x48, 0x48);

    // Ekranın ana eylemi (Kaydet, Hesap Aç, İşlemi Yap...)
    public static void BirincilButon(SimpleButton buton)
    {
        buton.Appearance.BackColor = Yesil;
        buton.Appearance.ForeColor = Color.White;
        buton.Appearance.Font = new Font("Segoe UI Semibold", 10);
    }

    // Geri alınamayan eylem (Sil)
    public static void TehlikeButon(SimpleButton buton)
    {
        buton.Appearance.BackColor = Kirmizi;
        buton.Appearance.ForeColor = Color.White;
    }

    // Bütün tabloların ortak görünümü
    public static void TabloAyarla(GridView view)
    {
        view.OptionsBehavior.Editable = false;
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsView.ShowAutoFilterRow = false;
        view.OptionsView.ShowIndicator = false;
        view.OptionsView.EnableAppearanceEvenRow = true;
        view.OptionsFind.AlwaysVisible = true;
        view.OptionsFind.FindNullPrompt = "Ara...";
        view.OptionsFind.ShowFindButton = false;
        view.OptionsFind.ShowClearButton = false;
        view.OptionsSelection.EnableAppearanceFocusedCell = false;
        view.FocusRectStyle = DrawFocusRectStyle.RowFullFocus;
        view.RowHeight = 34;
    }

    // AktifMi = false olan satırları gri ve italik gösterir
    public static void PasifleriSoluklastir(GridView view, string alan = "AktifMi")
    {
        if (view.FormatRules.Count > 0 || view.Columns[alan] == null)
            return;

        var kosul = new FormatConditionRuleValue
        {
            Condition = FormatCondition.Equal,
            Value1 = false
        };
        kosul.Appearance.ForeColor = Color.Gray;
        kosul.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Italic);

        view.FormatRules.Add(new GridFormatRule
        {
            Column = view.Columns[alan],
            ApplyToRow = true,
            Rule = kosul
        });
    }
    // Tabloyu Excel'e ya da PDF'e aktarır (aramayla süzülmüş satırlar dahil)
    public static void DisariAktar(GridView view, string dosyaAdi, string baslik, bool pdf)
    {
        using var dialog = new SaveFileDialog
        {
            FileName = $"{dosyaAdi}_{DateTime.Now:yyyyMMdd_HHmm}",
            Filter = pdf ? "PDF dosyası (*.pdf)|*.pdf" : "Excel dosyası (*.xlsx)|*.xlsx"
        };

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            if (pdf)
            {
                view.AppearancePrint.Row.Font = new Font("Segoe UI", 8);
                view.AppearancePrint.HeaderPanel.Font = new Font("Segoe UI Semibold", 8);
                view.AppearancePrint.Row.TextOptions.WordWrap = WordWrap.Wrap;
                view.OptionsPrint.AutoWidth = true;
                var link = new PrintableComponentLink(new PrintingSystem())
                {
                    Component = view.GridControl,
                    Landscape = true
                };

                link.PageHeaderFooter = new PageHeaderFooter(
                    new PageHeaderArea(new[] { "Kernel Bank", baslik, "[Date Printed]" }, new Font("Segoe UI", 10), BrickAlignment.Center),
                    new PageFooterArea(new[] { "", "Sayfa [Page #]", "" }, new Font("Segoe UI", 8), BrickAlignment.Center));

                link.CreateDocument();
                link.ExportToPdf(dialog.FileName);
            }
            else
            {
                view.ExportToXlsx(dialog.FileName);
            }

            var cevap = XtraMessageBox.Show("Dosya kaydedildi. Açmak ister misiniz?", "Dışa Aktarma", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (cevap == DialogResult.Yes)
                Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Dosya kaydedilemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}