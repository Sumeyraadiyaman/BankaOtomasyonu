namespace BankaOtomasyonu.UI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle(DevExpress.LookAndFeel.SkinStyle.WXI);
            DevExpress.XtraEditors.WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 10);
            try
            {
                BLL.KurulumServisi.VeritabaniniHazirla();

                if (!BLL.KurulumServisi.YoneticiVarMi())
                {
                    string sifre = DevExpress.XtraEditors.XtraInputBox.Show(
                        "İlk kurulum: 'admin' kullanıcısı için bir yönetici şifresi belirleyin (en az 6 karakter).",
                        "Kernel Bank – İlk Kurulum", "");

                    if (string.IsNullOrWhiteSpace(sifre))
                        return;

                    BLL.KurulumServisi.IlkYoneticiyiOlustur(sifre);
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Uygulama başlatılamadı:\n" + ex.Message,
                    "Kernel Bank", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            using (var giris = new GirisForm())
            {
                if (giris.ShowDialog() != DialogResult.OK)
                    return;
            }
            Application.Run(new AnaPencere());

        }
    }
}