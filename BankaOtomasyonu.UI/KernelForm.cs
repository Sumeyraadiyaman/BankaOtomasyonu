using DevExpress.XtraEditors;
using System.IO;

namespace BankaOtomasyonu.UI;

public class KernelForm : XtraForm
{
    private static readonly string IkonYolu = Path.Combine(AppContext.BaseDirectory, "Assets", "kernel-logo.ico");
    private static readonly Icon? UygulamaIkonu = File.Exists(IkonYolu) ? new Icon(IkonYolu) : null;

    public KernelForm()
    {
        if (UygulamaIkonu != null)
            IconOptions.Icon = UygulamaIkonu;
    }
}