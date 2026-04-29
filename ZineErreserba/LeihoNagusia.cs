using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ZineErreserba
{
    internal sealed class LeihoNagusia : Form
    {
        private readonly Color koloreAtzekoa = Color.FromArgb(246, 242, 235);
        private readonly Color koloreNagusia = Color.FromArgb(32, 57, 67);
        private readonly Color koloreBigarrena = Color.FromArgb(183, 91, 62);
        private readonly Color koloreBerdea = Color.FromArgb(58, 127, 104);
        private readonly Color koloreUrdina = Color.FromArgb(64, 111, 153);
        private readonly Color koloreArriskua = Color.FromArgb(158, 57, 53);
        private readonly Color kolorePanela = Color.FromArgb(255, 250, 242);

        private readonly TabControl fitxak = new TabControl();
        private readonly ToolTip laguntzaTestua = new ToolTip();

        private readonly DataGridView erreserbaTaula = new DataGridView();
        private readonly PictureBox erreserbaKartela = new PictureBox();
        private readonly Label aukeratutakoPelikula = new Label();
        private readonly TextBox erreserbaIzena = new TextBox();
        private readonly NumericUpDown erreserbaKopurua = new NumericUpDown();
        private readonly Button erreserbatuBotoia = new Button();

        private readonly DataGridView kudeaketaTaula = new DataGridView();
        private readonly PictureBox kudeaketaKartela = new PictureBox();
        private readonly TextBox pelikulaIzena = new TextBox();
        private readonly NumericUpDown eserlekuKopurua = new NumericUpDown();
        private readonly Button sortuBotoia = new Button();
        private readonly Button aldatuBotoia = new Button();
        private readonly Button softDeleteBotoia = new Button();
        private readonly Button berreskuratuBotoia = new Button();
        private readonly Button hardDeleteBotoia = new Button();
        private readonly Button freskatuBotoia = new Button();

        private int hautatutakoErreserbaPelikulaId = -1;
        private int hautatutakoKudeaketaPelikulaId = -1;

        public LeihoNagusia()
        {
            Text = "ZineErreserba";
            MinimumSize = new Size(1040, 680);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10F);
            BackColor = koloreAtzekoa;

            EraikiInterfazea();
            KargatuDatuak();
        }

        private void EraikiInterfazea()
        {
            TableLayoutPanel edukia = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = koloreAtzekoa
            };
            edukia.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));
            edukia.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(edukia);

            Panel goiburua = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = koloreNagusia,
                Padding = new Padding(22, 12, 22, 10)
            };
            edukia.Controls.Add(goiburua, 0, 0);

            Label izenburua = new Label
            {
                Text = "ZineErreserba",
                Dock = DockStyle.Top,
                Height = 34,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold)
            };
            goiburua.Controls.Add(izenburua);

            Label azpititulua = new Label
            {
                Text = "Pelikulak, eserlekuak eta erreserbak kudeatzeko aplikazioa",
                Dock = DockStyle.Bottom,
                Height = 24,
                ForeColor = Color.FromArgb(220, 236, 231),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular)
            };
            goiburua.Controls.Add(azpititulua);

            fitxak.Dock = DockStyle.Fill;
            fitxak.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            fitxak.Padding = new Point(16, 6);
            fitxak.DrawMode = TabDrawMode.OwnerDrawFixed;
            fitxak.SizeMode = TabSizeMode.Fixed;
            fitxak.ItemSize = new Size(180, 42);
            fitxak.DrawItem += Fitxak_DrawItem;
            edukia.Controls.Add(fitxak, 0, 1);

            fitxak.TabPages.Add(SortuErreserbaFitxa());
            fitxak.TabPages.Add(SortuKudeaketaFitxa());
        }

        private TabPage SortuErreserbaFitxa()
        {
            TabPage fitxa = new TabPage("Erreserbak");
            fitxa.BackColor = koloreAtzekoa;

            TableLayoutPanel nagusia = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(16),
                BackColor = koloreAtzekoa
            };
            nagusia.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
            nagusia.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
            fitxa.Controls.Add(nagusia);

            erreserbaTaula.Dock = DockStyle.Fill;
            erreserbaTaula.ReadOnly = true;
            erreserbaTaula.AllowUserToAddRows = false;
            erreserbaTaula.AllowUserToDeleteRows = false;
            erreserbaTaula.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            erreserbaTaula.MultiSelect = false;
            erreserbaTaula.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            erreserbaTaula.RowHeadersVisible = false;
            erreserbaTaula.SelectionChanged += ErreserbaTaula_SelectionChanged;
            EstilizatuTaula(erreserbaTaula);
            nagusia.Controls.Add(erreserbaTaula, 0, 0);

            FlowLayoutPanel albokoa = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(18),
                BackColor = kolorePanela
            };
            nagusia.Controls.Add(albokoa, 1, 0);

            erreserbaKartela.Size = new Size(220, 330);
            erreserbaKartela.SizeMode = PictureBoxSizeMode.Zoom;
            erreserbaKartela.BorderStyle = BorderStyle.FixedSingle;
            erreserbaKartela.BackColor = Color.FromArgb(236, 230, 218);
            albokoa.Controls.Add(erreserbaKartela);

            albokoa.Controls.Add(SortuAtalIzenburua("Erreserba berria"));

            aukeratutakoPelikula.AutoSize = false;
            aukeratutakoPelikula.Width = 280;
            aukeratutakoPelikula.Height = 55;
            aukeratutakoPelikula.Font = new Font(Font, FontStyle.Bold);
            aukeratutakoPelikula.ForeColor = koloreNagusia;
            aukeratutakoPelikula.Text = "Aukeratu pelikula bat";
            albokoa.Controls.Add(aukeratutakoPelikula);

            albokoa.Controls.Add(SortuEtiketa("Erreserbaren izena"));
            erreserbaIzena.Width = 260;
            erreserbaIzena.Height = 28;
            EstilizatuSarrera(erreserbaIzena);
            albokoa.Controls.Add(erreserbaIzena);

            albokoa.Controls.Add(SortuEtiketa("Eserleku kopurua (1-5)"));
            erreserbaKopurua.Minimum = 1;
            erreserbaKopurua.Maximum = 5;
            erreserbaKopurua.Width = 90;
            erreserbaKopurua.Height = 28;
            EstilizatuSarrera(erreserbaKopurua);
            albokoa.Controls.Add(erreserbaKopurua);

            erreserbatuBotoia.Text = "Erreserbatu";
            erreserbatuBotoia.Width = 180;
            erreserbatuBotoia.Height = 38;
            erreserbatuBotoia.Click += ErreserbatuBotoia_Click;
            EstilizatuBotoia(erreserbatuBotoia, koloreBigarrena);
            albokoa.Controls.Add(erreserbatuBotoia);

            return fitxa;
        }

        private TabPage SortuKudeaketaFitxa()
        {
            TabPage fitxa = new TabPage("Pelikulen kudeaketa");
            fitxa.BackColor = koloreAtzekoa;

            TableLayoutPanel nagusia = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(16),
                BackColor = koloreAtzekoa
            };
            nagusia.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
            nagusia.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
            fitxa.Controls.Add(nagusia);

            kudeaketaTaula.Dock = DockStyle.Fill;
            kudeaketaTaula.ReadOnly = true;
            kudeaketaTaula.AllowUserToAddRows = false;
            kudeaketaTaula.AllowUserToDeleteRows = false;
            kudeaketaTaula.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            kudeaketaTaula.MultiSelect = false;
            kudeaketaTaula.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            kudeaketaTaula.RowHeadersVisible = false;
            kudeaketaTaula.SelectionChanged += KudeaketaTaula_SelectionChanged;
            EstilizatuTaula(kudeaketaTaula);
            nagusia.Controls.Add(kudeaketaTaula, 0, 0);

            FlowLayoutPanel albokoa = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(18),
                BackColor = kolorePanela
            };
            nagusia.Controls.Add(albokoa, 1, 0);

            kudeaketaKartela.Size = new Size(150, 220);
            kudeaketaKartela.SizeMode = PictureBoxSizeMode.Zoom;
            kudeaketaKartela.BorderStyle = BorderStyle.FixedSingle;
            kudeaketaKartela.BackColor = Color.FromArgb(236, 230, 218);
            albokoa.Controls.Add(kudeaketaKartela);

            albokoa.Controls.Add(SortuAtalIzenburua("Pelikula datuak"));

            albokoa.Controls.Add(SortuEtiketa("Pelikularen izenburua"));
            pelikulaIzena.Width = 260;
            pelikulaIzena.Height = 28;
            EstilizatuSarrera(pelikulaIzena);
            albokoa.Controls.Add(pelikulaIzena);

            albokoa.Controls.Add(SortuEtiketa("Eserleku kopurua"));
            eserlekuKopurua.Minimum = 1;
            eserlekuKopurua.Maximum = 500;
            eserlekuKopurua.Value = 80;
            eserlekuKopurua.Width = 90;
            eserlekuKopurua.Height = 28;
            EstilizatuSarrera(eserlekuKopurua);
            albokoa.Controls.Add(eserlekuKopurua);

            FlowLayoutPanel botoiPanela = new FlowLayoutPanel
            {
                Width = 280,
                Height = 132,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Margin = new Padding(0, 12, 0, 0),
                BackColor = kolorePanela
            };
            albokoa.Controls.Add(botoiPanela);

            sortuBotoia.Text = "Sortu";
            sortuBotoia.Width = 132;
            sortuBotoia.Height = 34;
            sortuBotoia.Click += SortuBotoia_Click;
            EstilizatuBotoia(sortuBotoia, koloreBerdea);
            botoiPanela.Controls.Add(sortuBotoia);

            aldatuBotoia.Text = "Aldatu";
            aldatuBotoia.Width = 132;
            aldatuBotoia.Height = 34;
            aldatuBotoia.Click += AldatuBotoia_Click;
            EstilizatuBotoia(aldatuBotoia, koloreUrdina);
            botoiPanela.Controls.Add(aldatuBotoia);

            softDeleteBotoia.Text = "Ezkutatu";
            softDeleteBotoia.Width = 132;
            softDeleteBotoia.Height = 34;
            softDeleteBotoia.Click += SoftDeleteBotoia_Click;
            EstilizatuBotoia(softDeleteBotoia, koloreBigarrena);
            laguntzaTestua.SetToolTip(softDeleteBotoia, "Ezabaketa logikoa: pelikula ezkutatu, datu-basetik kendu gabe.");
            botoiPanela.Controls.Add(softDeleteBotoia);

            berreskuratuBotoia.Text = "Berreskuratu";
            berreskuratuBotoia.Width = 132;
            berreskuratuBotoia.Height = 34;
            berreskuratuBotoia.Click += BerreskuratuBotoia_Click;
            EstilizatuBotoia(berreskuratuBotoia, koloreBerdea);
            botoiPanela.Controls.Add(berreskuratuBotoia);

            hardDeleteBotoia.Text = "Ezabatu";
            hardDeleteBotoia.Width = 132;
            hardDeleteBotoia.Height = 34;
            hardDeleteBotoia.Click += HardDeleteBotoia_Click;
            EstilizatuBotoia(hardDeleteBotoia, koloreArriskua);
            laguntzaTestua.SetToolTip(hardDeleteBotoia, "Ezabaketa fisikoa: pelikula betiko ezabatu.");
            botoiPanela.Controls.Add(hardDeleteBotoia);

            freskatuBotoia.Text = "Freskatu";
            freskatuBotoia.Width = 132;
            freskatuBotoia.Height = 34;
            freskatuBotoia.Click += FreskatuBotoia_Click;
            EstilizatuBotoia(freskatuBotoia, Color.FromArgb(96, 99, 102));
            botoiPanela.Controls.Add(freskatuBotoia);

            return fitxa;
        }

        private static Label SortuEtiketa(string testua)
        {
            return new Label
            {
                Text = testua,
                AutoSize = true,
                ForeColor = Color.FromArgb(32, 57, 67),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Margin = new Padding(0, 12, 0, 4)
            };
        }

        private Label SortuAtalIzenburua(string testua)
        {
            return new Label
            {
                Text = testua,
                AutoSize = false,
                Width = 280,
                Height = 30,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = koloreBigarrena,
                Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold),
                Margin = new Padding(0, 14, 0, 2)
            };
        }

        private static void EstilizatuSarrera(Control kontrola)
        {
            kontrola.BackColor = Color.White;
            kontrola.ForeColor = Color.FromArgb(32, 57, 67);
            kontrola.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            TextBox testuKutxa = kontrola as TextBox;
            if (testuKutxa != null)
            {
                testuKutxa.BorderStyle = BorderStyle.FixedSingle;
            }

            NumericUpDown zenbakia = kontrola as NumericUpDown;
            if (zenbakia != null)
            {
                zenbakia.BorderStyle = BorderStyle.FixedSingle;
            }
        }

        private void Fitxak_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabPage fitxa = fitxak.TabPages[e.Index];
            bool hautatuta = e.Index == fitxak.SelectedIndex;
            Rectangle eremua = e.Bounds;
            eremua.Inflate(-4, -5);

            using (SolidBrush brotxa = new SolidBrush(hautatuta ? koloreBigarrena : Color.White))
            {
                e.Graphics.FillRectangle(brotxa, eremua);
            }

            Color testuKolorea = hautatuta ? Color.White : koloreNagusia;
            TextRenderer.DrawText(
                e.Graphics,
                fitxa.Text,
                new Font("Segoe UI", 10F, FontStyle.Bold),
                eremua,
                testuKolorea,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void EstilizatuTaula(DataGridView taula)
        {
            taula.BackgroundColor = Color.White;
            taula.BorderStyle = BorderStyle.None;
            taula.EnableHeadersVisualStyles = false;
            taula.ColumnHeadersDefaultCellStyle.BackColor = koloreNagusia;
            taula.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            taula.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            taula.ColumnHeadersHeight = 38;
            taula.DefaultCellStyle.BackColor = Color.White;
            taula.DefaultCellStyle.ForeColor = Color.FromArgb(35, 35, 35);
            taula.DefaultCellStyle.SelectionBackColor = Color.FromArgb(223, 172, 137);
            taula.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 30, 30);
            taula.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 246, 238);
            taula.GridColor = Color.FromArgb(225, 216, 202);
            taula.RowTemplate.Height = 34;
        }

        private static void EstilizatuBotoia(Button botoia, Color kolorea)
        {
            botoia.FlatStyle = FlatStyle.Flat;
            botoia.FlatAppearance.BorderSize = 0;
            botoia.BackColor = kolorea;
            botoia.ForeColor = Color.White;
            botoia.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            botoia.Cursor = Cursors.Hand;
            botoia.Margin = new Padding(0, 8, 0, 0);
        }

        private void KargatuDatuak()
        {
            erreserbaTaula.DataSource = DatuBasea.LortuPelikulaAktiboenTaula();
            kudeaketaTaula.DataSource = DatuBasea.LortuKudeaketaTaula();
            EzkutatuZutabeTeknikoak(erreserbaTaula);
            EzkutatuZutabeTeknikoak(kudeaketaTaula);
        }

        private static void EzkutatuZutabeTeknikoak(DataGridView taula)
        {
            if (taula.Columns.Contains("Id"))
            {
                taula.Columns["Id"].Visible = false;
            }

            if (taula.Columns.Contains("KartelFitxategia"))
            {
                taula.Columns["KartelFitxategia"].Visible = false;
            }
        }

        private void ErreserbaTaula_SelectionChanged(object sender, EventArgs e)
        {
            DataRowView errenkada = LortuHautatutakoErrenkada(erreserbaTaula);
            if (errenkada == null)
            {
                return;
            }

            hautatutakoErreserbaPelikulaId = Convert.ToInt32(errenkada["Id"]);
            aukeratutakoPelikula.Text = errenkada["Pelikula"] + Environment.NewLine + "Libre: " + errenkada["Libreak"];
            KargatuKartela(erreserbaKartela, errenkada["KartelFitxategia"].ToString());
        }

        private void KudeaketaTaula_SelectionChanged(object sender, EventArgs e)
        {
            DataRowView errenkada = LortuHautatutakoErrenkada(kudeaketaTaula);
            if (errenkada == null)
            {
                return;
            }

            hautatutakoKudeaketaPelikulaId = Convert.ToInt32(errenkada["Id"]);
            pelikulaIzena.Text = errenkada["Pelikula"].ToString();
            eserlekuKopurua.Value = Convert.ToDecimal(errenkada["Eserlekuak"]);
            KargatuKartela(kudeaketaKartela, errenkada["KartelFitxategia"].ToString());
        }

        private static DataRowView LortuHautatutakoErrenkada(DataGridView taula)
        {
            if (taula.CurrentRow == null)
            {
                return null;
            }

            return taula.CurrentRow.DataBoundItem as DataRowView;
        }

        private static void KargatuKartela(PictureBox kutxa, string kartelFitxategia)
        {
            string bidea = DatuBasea.LortuKartelBidea(kartelFitxategia);
            kutxa.Image = null;

            if (File.Exists(bidea))
            {
                using (Image irudia = Image.FromFile(bidea))
                {
                    kutxa.Image = new Bitmap(irudia);
                }
            }
        }

        private void ErreserbatuBotoia_Click(object sender, EventArgs e)
        {
            try
            {
                if (hautatutakoErreserbaPelikulaId < 1)
                {
                    ErakutsiAbisua("Aukeratu pelikula bat.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(erreserbaIzena.Text))
                {
                    ErakutsiAbisua("Idatzi erreserbaren izena.");
                    return;
                }

                DatuBasea.ErreserbaEgin(hautatutakoErreserbaPelikulaId, erreserbaIzena.Text.Trim(), (int)erreserbaKopurua.Value);
                erreserbaIzena.Clear();
                KargatuDatuak();
                ErakutsiMezua("Erreserba ondo gorde da.");
            }
            catch (Exception ex)
            {
                ErakutsiErrorea(ex.Message);
            }
        }

        private void SortuBotoia_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(pelikulaIzena.Text))
                {
                    ErakutsiAbisua("Idatzi pelikularen izenburua.");
                    return;
                }

                DatuBasea.PelikulaSortu(pelikulaIzena.Text.Trim(), (int)eserlekuKopurua.Value);
                GarbituKudeaketaInprimakia();
                KargatuDatuak();
                ErakutsiMezua("Pelikula sortu da.");
            }
            catch (Exception ex)
            {
                ErakutsiErrorea(ex.Message);
            }
        }

        private void AldatuBotoia_Click(object sender, EventArgs e)
        {
            try
            {
                if (hautatutakoKudeaketaPelikulaId < 1)
                {
                    ErakutsiAbisua("Aukeratu pelikula bat.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(pelikulaIzena.Text))
                {
                    ErakutsiAbisua("Idatzi pelikularen izenburua.");
                    return;
                }

                DatuBasea.PelikulaAldatu(hautatutakoKudeaketaPelikulaId, pelikulaIzena.Text.Trim(), (int)eserlekuKopurua.Value);
                KargatuDatuak();
                ErakutsiMezua("Pelikula eguneratu da.");
            }
            catch (Exception ex)
            {
                ErakutsiErrorea(ex.Message);
            }
        }

        private void SoftDeleteBotoia_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Baieztatu("Pelikula zerrenda publikotik ezkutatu nahi duzu?"))
                {
                    return;
                }

                DatuBasea.SoftDeleteEgin(hautatutakoKudeaketaPelikulaId);
                KargatuDatuak();
            }
            catch (Exception ex)
            {
                ErakutsiErrorea(ex.Message);
            }
        }

        private void BerreskuratuBotoia_Click(object sender, EventArgs e)
        {
            try
            {
                DatuBasea.Berreskuratu(hautatutakoKudeaketaPelikulaId);
                KargatuDatuak();
            }
            catch (Exception ex)
            {
                ErakutsiErrorea(ex.Message);
            }
        }

        private void HardDeleteBotoia_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Baieztatu("Pelikula eta haren erreserbak betiko ezabatu nahi dituzu?"))
                {
                    return;
                }

                DatuBasea.HardDeleteEgin(hautatutakoKudeaketaPelikulaId);
                GarbituKudeaketaInprimakia();
                KargatuDatuak();
            }
            catch (Exception ex)
            {
                ErakutsiErrorea(ex.Message);
            }
        }

        private void FreskatuBotoia_Click(object sender, EventArgs e)
        {
            KargatuDatuak();
        }

        private void GarbituKudeaketaInprimakia()
        {
            hautatutakoKudeaketaPelikulaId = -1;
            pelikulaIzena.Clear();
            eserlekuKopurua.Value = 80;
            kudeaketaKartela.Image = null;
        }

        private static void ErakutsiMezua(string mezua)
        {
            MessageBox.Show(mezua, "ZineErreserba", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static void ErakutsiAbisua(string mezua)
        {
            MessageBox.Show(mezua, "ZineErreserba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static void ErakutsiErrorea(string mezua)
        {
            MessageBox.Show(mezua, "ZineErreserba", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static bool Baieztatu(string mezua)
        {
            return MessageBox.Show(mezua, "ZineErreserba", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}
