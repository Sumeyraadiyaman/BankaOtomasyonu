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
            using (var giris = new GirisForm())
            {
                if (giris.ShowDialog() != DialogResult.OK)
                    return;
            }
            Application.Run(new AnaPencere());

        }
    }
}