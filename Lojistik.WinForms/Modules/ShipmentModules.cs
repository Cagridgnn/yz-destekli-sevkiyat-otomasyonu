using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Tile;
using DevExpress.XtraMap;
using Lojistik.Entities;
using Lojistik.WinForms.Forms;
using Lojistik.WinForms.ViewModels;

namespace Lojistik.WinForms.Modules
{
    public class ShipmentPlanningModule : ModuleBase<ShipmentPlanningViewModel>
    {
        private GridControl _grid;
        private GridView _view;
        private MapItemStorage _pins;
        private SimpleButton _btnEdit, _btnDelete;

        public ShipmentPlanningModule(ShipmentPlanningViewModel vm) : base(vm) { }

        protected override void BuildUi()
        {
            var btnAdd = Ui.AccentButton("Yeni Sevkiyat Ekle", "svgimages/outlook inspired/newtask.svg");
            _btnEdit = Ui.Button("Sevkiyat Güncelle", "svgimages/xaf/action_inline_edit.svg");
            _btnDelete = Ui.Button("Sevkiyat Sil", "svgimages/icon builder/actions_delete.svg");
            var btnPdf = Ui.Button("PDF'e Aktar", "svgimages/export/exporttopdf.svg");
            _btnEdit.Enabled = _btnDelete.Enabled = false;

            btnAdd.Click += async (s, e) => { if (OpenShipmentForm(ViewModel.CreateAddShipmentViewModel())) await ViewModel.Refresh(); };
            _btnEdit.Click += async (s, e) => { if (OpenShipmentForm(ViewModel.CreateEditShipmentViewModel())) await ViewModel.Refresh(); };
            _btnDelete.Click += async (s, e) => await ViewModel.DeleteShipment();
            btnPdf.Click += (s, e) => ExportPdf();

            // Sol: liste
            _grid = new GridControl();
            _view = new GridView(_grid);
            _grid.MainView = _view;
            Ui.ReadOnlyList(_view);
            Ui.AddColumn(_view, nameof(Sevkiyat.SevkiyatId), "ID", 40);
            Ui.AddColumn(_view, "Musteri.Unvan", "Müşteri", 130);
            Ui.AddColumn(_view, "Arac.Plaka", "Araç", 90);
            Ui.AddColumn(_view, nameof(Sevkiyat.Durum), "Durum", 100);
            Ui.AddColumn(_view, nameof(Sevkiyat.TahminiVaris), "Varış", 120, format: "dd.MM.yyyy HH:mm");
            _grid.DataSource = ViewModel.Shipments;
            _view.FocusedRowChanged += (s, e) => ViewModel.SelectedShipment = _view.GetFocusedRow() as Sevkiyat;
            _view.DoubleClick += async (s, e) => { if (ViewModel.CanEditShipment && OpenShipmentForm(ViewModel.CreateEditShipmentViewModel())) await ViewModel.Refresh(); };

            ViewModel.PropertyChanged += (s, e) =>
            {
                _btnEdit.Enabled = ViewModel.CanEditShipment;
                _btnDelete.Enabled = ViewModel.CanDeleteShipment;
            };

            // Sağ: harita
            var map = CreateMap();
            ViewModel.MapItemsChanged += (s, e) => ShowPins();

            var split = new SplitContainerControl { Dock = DockStyle.Fill };
            split.SplitterPosition = 600;
            split.Panel1.Controls.Add(Ui.Group("Sevkiyatlar", _grid));
            split.Panel1.Padding = new Padding(0, 0, 6, 0);
            split.Panel2.Controls.Add(Ui.Group("Teslimat Noktaları", map, "OpenStreetMap"));
            split.Panel2.Padding = new Padding(6, 0, 0, 0);
            split.Appearance.BackColor = Ui.PageBack;
            split.Appearance.Options.UseBackColor = true;

            Controls.Add(split);
            Controls.Add(Ui.Toolbar(btnAdd, _btnEdit, _btnDelete, btnPdf));
        }

        private MapControl CreateMap()
        {
            var map = new MapControl
            {
                Dock = DockStyle.Fill,
                CenterPoint = new GeoPoint(39, 35),
                ZoomLevel = 6,
                ShowToolTips = true
            };
            map.NavigationPanelOptions.Visible = false; // alttaki beyaz koordinat şeridi gizlenir

            // OpenStreetMap karoları uygulamayı tanıtan User-Agent ile CachedTileSource üzerinden indirilir
            // (DevExpress'in kendi indiricisi OSM tarafından 418 "Access blocked" ile reddediliyor).
            // MapTiler anahtarı .env'de varsa onun haritası kullanılır.
            string mapTilerKey = Environment.GetEnvironmentVariable("MAPTILER_API_KEY");
            var tileSource = string.IsNullOrWhiteSpace(mapTilerKey)
                ? new CachedTileSource("https://tile.openstreetmap.org/{z}/{x}/{y}.png", "osm")
                : new CachedTileSource("https://api.maptiler.com/maps/streets-v2/{z}/{x}/{y}.png?key=" + mapTilerKey, "maptiler");

            map.Layers.Add(new ImageLayer { DataProvider = new ImageTileDataProvider { TileSource = tileSource } });
            _pins = new MapItemStorage();
            map.Layers.Add(new VectorItemsLayer { Data = _pins, ToolTipPattern = "{Title}\n{Description}" });
            return map;
        }

        private void ShowPins()
        {
            _pins.Items.Clear();
            foreach (var item in ViewModel.MapItems)
            {
                var pin = new MapPushpin { Location = new GeoPoint(item.Latitude, item.Longitude) };
                pin.Attributes.Add(new MapItemAttribute { Name = "Title", Value = item.Title });
                pin.Attributes.Add(new MapItemAttribute { Name = "Description", Value = item.Description });
                _pins.Items.Add(pin);
            }
        }

        private bool OpenShipmentForm(AddShipmentViewModel vm)
        {
            if (vm == null) return false;
            using var form = new ShipmentForm(vm);
            return form.ShowDialog(FindForm()) == DialogResult.OK;
        }

        private void ExportPdf()
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "PDF dosyası (*.pdf)|*.pdf",
                FileName = $"Sevkiyatlar_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                _grid.ExportToPdf(dialog.FileName);
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                ViewModel.Dialog.Error($"PDF oluşturulamadı: {ex.Message}");
            }
        }

        public override async void OnShown() => await ViewModel.Refresh();
    }

    /// <summary>
    /// Kanban: sevkiyatlar duruma göre sütunlarda kart olarak gösterilir.
    /// Kart başka sütuna sürüklenince ViewModel.UpdateStatus ile durum kaydedilir.
    /// </summary>
    public class KanbanModule : ModuleBase<KanbanViewModel>
    {
        private TileView _tiles;

        public KanbanModule(KanbanViewModel vm) : base(vm) { }

        protected override void BuildUi()
        {
            var grid = new GridControl { Dock = DockStyle.Fill };
            _tiles = new TileView(grid);
            grid.MainView = _tiles;

            var colNo = _tiles.Columns.AddVisible(nameof(Sevkiyat.SevkiyatId));
            var colMusteri = _tiles.Columns.AddVisible("Musteri.Unvan");
            var colArac = _tiles.Columns.AddVisible("Arac.Plaka");
            var colSofor = _tiles.Columns.AddVisible("Sofor.AdSoyad");
            var colYuk = _tiles.Columns.AddVisible(nameof(Sevkiyat.YukCinsi));
            var colVaris = _tiles.Columns.AddVisible(nameof(Sevkiyat.TahminiVaris));
            var colDurum = _tiles.Columns.AddVisible(nameof(Sevkiyat.Durum));

            _tiles.OptionsTiles.LayoutMode = TileViewLayoutMode.Kanban;
            _tiles.OptionsTiles.Orientation = Orientation.Horizontal;
            _tiles.OptionsTiles.ItemSize = new Size(300, 116);
            _tiles.OptionsTiles.Padding = new Padding(10);
            _tiles.OptionsTiles.ItemPadding = new Padding(16, 10, 10, 8); // solda durum şeridine yer
            _tiles.OptionsTiles.IndentBetweenItems = 8;
            _tiles.OptionsTiles.IndentBetweenGroups = 14;
            _tiles.OptionsTiles.GroupTextPadding = new Padding(10, 8, 0, 8);
            _tiles.OptionsBehavior.Editable = false;
            _tiles.OptionsKanban.ShowGroupBackground = DevExpress.Utils.DefaultBoolean.True;
            _tiles.OptionsDragDrop.AllowDrag = true;
            _tiles.ColumnSet.GroupColumn = colDurum;
            _tiles.Appearance.GroupText.Font = new Font("Segoe UI Semibold", 11f);
            _tiles.Appearance.EmptySpace.BackColor = Ui.PageBack; // sütunların arası sayfa zemininde
            _tiles.Appearance.EmptySpace.Options.UseBackColor = true;

            foreach (var status in ViewModel.Statuses)
            {
                var group = new KanbanGroup { GroupValue = status, Caption = status };
                group.Appearance.BackColor = Ui.StatusTint(status);
                group.Appearance.ForeColor = Ui.StatusColor(status);
                _tiles.OptionsKanban.Groups.Add(group);
            }

            // Kartın solunda durum rengiyle şerit
            _tiles.CustomDrawTile += (s, e) =>
            {
                if (_tiles.GetRow(e.RowHandle) is not Sevkiyat sv) return;
                e.DefaultDraw();
                var b = e.Bounds;
                e.Cache.FillRectangle(Ui.StatusColor(sv.Durum), new Rectangle(b.X, b.Y, 5, b.Height));
                e.Handled = true;
            };

            // Kart şablonu: üstte müşteri ve no, altında araç/şoför, yük ve varış
            AddElement(colMusteri, new Point(0, 0), 11f, FontStyle.Bold);
            AddElement(colNo, new Point(0, 0), 9f, FontStyle.Regular, TileItemContentAlignment.TopRight);
            AddElement(colArac, new Point(0, 28), 9f, FontStyle.Regular);
            AddElement(colYuk, new Point(150, 28), 9f, FontStyle.Regular);
            AddElement(colSofor, new Point(0, 50), 9f, FontStyle.Regular);
            AddElement(colVaris, new Point(0, 72), 9f, FontStyle.Regular);

            // Kart üzerindeki metinlere kısa etiket eklenir ("Araç: 34 ABC 123" gibi)
            var etiketler = new Dictionary<DevExpress.XtraGrid.Columns.GridColumn, string>
            {
                [colNo] = "#", [colArac] = "Araç: ", [colSofor] = "Şoför: ", [colYuk] = "Yük: ", [colVaris] = "Varış: "
            };
            _tiles.CustomColumnDisplayText += (s, e) =>
            {
                if (e.Value == null || !etiketler.TryGetValue(e.Column, out var onEk)) return;
                string deger = e.Value is DateTime t ? t.ToString("dd.MM.yyyy HH:mm") : e.Value.ToString();
                e.DisplayText = onEk + deger;
            };

            // Bırakınca görünüm Durum alanını kendisi değiştirir; değişikliği geri alıp kaydı ViewModel'e
            // yaptırırız (log + hata durumunda geri alma ViewModel.UpdateStatus içinde).
            _tiles.ItemDrop += (s, e) =>
            {
                var sevkiyat = ViewModel.Shipments.ElementAtOrDefault(e.ListSourceRowIndex);
                string eskiDurum = e.PrevGroupColumnValue as string;
                string yeniDurum = e.GroupColumnValue as string;
                if (sevkiyat == null || eskiDurum == null || yeniDurum == null || eskiDurum == yeniDurum) return;
                sevkiyat.Durum = eskiDurum;
                BeginInvoke(() =>
                {
                    ViewModel.UpdateStatus(sevkiyat, yeniDurum);
                    _tiles.RefreshData();
                    UpdateGroupCaptions();
                });
            };

            grid.DataSource = ViewModel.Shipments;
            UpdateGroupCaptions();

            var hint = Ui.Label("Kartı başka bir sütuna sürükleyerek sevkiyatın durumunu değiştirebilirsiniz.", color: Color.Gray);
            hint.Dock = DockStyle.Top;
            hint.Padding = new Padding(4, 0, 0, 8);
            Controls.Add(grid);
            Controls.Add(hint);
        }

        /// <summary>Sütun başlıklarında kart sayısı: "Yolda (2)".</summary>
        private void UpdateGroupCaptions()
        {
            foreach (KanbanGroup group in _tiles.OptionsKanban.Groups)
            {
                string status = (string)group.GroupValue;
                group.Caption = $"{status}  ({ViewModel.Shipments.Count(s => s.Durum == status)})";
            }
        }

        private void AddElement(DevExpress.XtraGrid.Columns.GridColumn column, Point location, float fontSize, FontStyle style,
            TileItemContentAlignment alignment = TileItemContentAlignment.TopLeft)
        {
            var el = new TileViewItemElement
            {
                Column = column,
                TextAlignment = alignment,
                TextLocation = location
            };
            el.Appearance.Normal.Font = new Font("Segoe UI", fontSize, style);
            el.Appearance.Normal.Options.UseFont = true;
            _tiles.TileTemplate.Add(el);
        }
    }
}
