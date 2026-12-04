namespace BankaOtomasyonu.UI {
    partial class AnaForm {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if(disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AnaForm));
            ribbonControl1 = new DevExpress.XtraBars.Ribbon.RibbonControl();
            btnMusteriler = new DevExpress.XtraBars.BarButtonItem();
            btnHesaplar = new DevExpress.XtraBars.BarButtonItem();
            btnIslemler = new DevExpress.XtraBars.BarButtonItem();
            btnSubeler = new DevExpress.XtraBars.BarButtonItem();
            btnPersoneller = new DevExpress.XtraBars.BarButtonItem();
            btnAnaliz = new DevExpress.XtraBars.BarButtonItem();
            ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ((System.ComponentModel.ISupportInitialize)ribbonControl1).BeginInit();
            SuspendLayout();
            // 
            // ribbonControl1
            // 
            ribbonControl1.EmptyAreaImageOptions.ImagePadding = new Padding(35, 37, 35, 37);
            ribbonControl1.ExpandCollapseItem.Id = 0;
            ribbonControl1.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbonControl1.ExpandCollapseItem, btnMusteriler, btnHesaplar, btnIslemler, btnSubeler, btnPersoneller, btnAnaliz });
            ribbonControl1.Location = new Point(0, 0);
            ribbonControl1.Margin = new Padding(4);
            ribbonControl1.MaxItemId = 7;
            ribbonControl1.Name = "ribbonControl1";
            ribbonControl1.OptionsMenuMinWidth = 385;
            ribbonControl1.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { ribbonPage1 });
            ribbonControl1.Size = new Size(884, 193);
            // 
            // btnMusteriler
            // 
            btnMusteriler.Caption = "Müşteriler";
            btnMusteriler.Id = 1;
            btnMusteriler.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnMusteriler.ImageOptions.SvgImage");
            btnMusteriler.Name = "btnMusteriler";
            btnMusteriler.ItemClick += btnMusteriler_ItemClick;
            // 
            // btnHesaplar
            // 
            btnHesaplar.Caption = "Hesaplar";
            btnHesaplar.Id = 2;
            btnHesaplar.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnHesaplar.ImageOptions.SvgImage");
            btnHesaplar.Name = "btnHesaplar";
            btnHesaplar.ItemClick += btnHesaplar_ItemClick;
            // 
            // btnIslemler
            // 
            btnIslemler.Caption = "İşlemler";
            btnIslemler.Id = 3;
            btnIslemler.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnIslemler.ImageOptions.SvgImage");
            btnIslemler.Name = "btnIslemler";
            btnIslemler.ItemClick += btnIslemler_ItemClick;
            // 
            // btnSubeler
            // 
            btnSubeler.Caption = "Şubeler";
            btnSubeler.Id = 4;
            btnSubeler.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnSubeler.ImageOptions.SvgImage");
            btnSubeler.Name = "btnSubeler";
            btnSubeler.ItemClick += btnSubeler_ItemClick;
            // 
            // btnPersoneller
            // 
            btnPersoneller.Caption = "Personeller";
            btnPersoneller.Id = 5;
            btnPersoneller.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnPersoneller.ImageOptions.SvgImage");
            btnPersoneller.Name = "btnPersoneller";
            btnPersoneller.ItemClick += btnPersoneller_ItemClick;
            // 
            // btnAnaliz
            // 
            btnAnaliz.Caption = "Yapay Zeka Analizi";
            btnAnaliz.Id = 6;
            btnAnaliz.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnAnaliz.ImageOptions.SvgImage");
            btnAnaliz.Name = "btnAnaliz";
            btnAnaliz.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnAnaliz.ItemClick += barButtonItem2_ItemClick;
            // 
            // ribbonPage1
            // 
            ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroup1 });
            ribbonPage1.Name = "ribbonPage1";
            ribbonPage1.Text = "Banka İşlemleri";
            // 
            // ribbonPageGroup1
            // 
            ribbonPageGroup1.ItemLinks.Add(btnMusteriler);
            ribbonPageGroup1.ItemLinks.Add(btnHesaplar);
            ribbonPageGroup1.ItemLinks.Add(btnIslemler);
            ribbonPageGroup1.ItemLinks.Add(btnSubeler);
            ribbonPageGroup1.ItemLinks.Add(btnPersoneller);
            ribbonPageGroup1.ItemLinks.Add(btnAnaliz);
            ribbonPageGroup1.Name = "ribbonPageGroup1";
            ribbonPageGroup1.Text = "Yönetim";
            // 
            // AnaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 443);
            Controls.Add(ribbonControl1);
            Margin = new Padding(4);
            Name = "AnaForm";
            Ribbon = ribbonControl1;
            Text = "Banka Otomasyonu";
            ((System.ComponentModel.ISupportInitialize)ribbonControl1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl1;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraBars.BarButtonItem barButtonItem1;
        private DevExpress.XtraBars.BarButtonItem btnMusteriler;
        private DevExpress.XtraBars.BarButtonItem btnHesaplar;
        private DevExpress.XtraBars.BarButtonItem btn;
        private DevExpress.XtraBars.BarButtonItem btnIslemler;
        private DevExpress.XtraBars.BarButtonItem btnSubeler;
        private DevExpress.XtraBars.BarButtonItem btnPersoneller;
        private DevExpress.XtraBars.BarButtonItem btnAnaliz;
    }
}