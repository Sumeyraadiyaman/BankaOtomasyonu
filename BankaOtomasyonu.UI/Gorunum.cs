using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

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
}