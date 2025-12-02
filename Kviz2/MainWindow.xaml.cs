using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Kviz
{
	public partial class MainWindow : Window
	{
		private List<string> temak = new List<string>();
		private List<Adatok> szurtKerdesek = new List<Adatok>();
		private int kerdes_sorszam = 0;
		private int pontszam = 0;
		private int probalkozas = 0;
		private int maxKerdesSzam = 10;
		private string felhasznaloNev = "";

		public MainWindow()
		{
			InitializeComponent();

			MessageBox.Show("Üdvözlünk a kvíz játékban!\nAdd meg a neved, válassz témát és indítsd a játékot.");

			try
			{
				TemakBeolvas();
				cmbTema.ItemsSource = temak.Distinct().ToList();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Hiba történt: " + ex.Message);
				Close();
			}
		}

		private void TemakBeolvas()
		{
			using (StreamReader sr = new StreamReader("kerdes.txt"))
			{
				while (!sr.EndOfStream)
				{
					string sor = sr.ReadLine();
					string[] adatok = sor.Split(';');
					if (adatok.Length == 8)
						temak.Add(adatok[7]);
				}
			}
		}

		private void KerdesekBeolvas(string tema)
		{
			szurtKerdesek.Clear();

			using (StreamReader sr = new StreamReader("kerdes.txt"))
			{
				while (!sr.EndOfStream)
				{
					string sor = sr.ReadLine();
					string[] adatok = sor.Split(';');

					if (adatok.Length == 8 && (tema == null || adatok[7] == tema))
					{
						szurtKerdesek.Add(new Adatok(
							adatok[1], adatok[2], adatok[3],
							adatok[4], adatok[5], adatok[6], adatok[7]
						));
					}
				}
			}
		}

		private void btnStart_Click(object sender, RoutedEventArgs e)
		{
			felhasznaloNev = txtNev.Text.Trim();

			if (felhasznaloNev == "")
			{
				MessageBox.Show("Kérjük add meg a neved!");
				return;
			}

			string selectedTema = cmbTema.SelectedItem?.ToString();

			if (!string.IsNullOrEmpty(selectedTema))
				KerdesekBeolvas(selectedTema);
			else
				KerdesekBeolvas(null);

			if (szurtKerdesek.Count == 0)
			{
				MessageBox.Show("Nincs elérhető kérdés!");
				return;
			}

			szurtKerdesek = szurtKerdesek.Take(maxKerdesSzam).ToList();

			canvasStart.Visibility = Visibility.Collapsed;
			canvasGame.Visibility = Visibility.Visible;

			kerdes_sorszam = 0;
			pontszam = 0;

			lblPontszam.Content = "Pontszám: 0";
			KerdesMegjelenito(kerdes_sorszam);
		}

		private void KerdesMegjelenito(int sorszam)
		{
			probalkozas = 0;

			lbl1.Content = $"Kérdés {sorszam + 1}/{szurtKerdesek.Count}: " +
						   szurtKerdesek[sorszam].Kerdes;

			btn1.Content = "A: " + szurtKerdesek[sorszam].Valasz1;
			btn2.Content = "B: " + szurtKerdesek[sorszam].Valasz2;
			btn3.Content = "C: " + szurtKerdesek[sorszam].Valasz3;
			btn4.Content = "D: " + szurtKerdesek[sorszam].Valasz4;

			ResetButtonBackgrounds();
		}

		private void ResetButtonBackgrounds()
		{
			btn1.Background = Brushes.LightBlue;
			btn2.Background = Brushes.LightBlue;
			btn3.Background = Brushes.LightBlue;
			btn4.Background = Brushes.LightBlue;
		}

		private void btn_Click(object sender, RoutedEventArgs e)
		{
			if (kerdes_sorszam >= szurtKerdesek.Count) return;

			Button b = (Button)sender;
			probalkozas++;

			if (szurtKerdesek[kerdes_sorszam].Helyes_valasz ==
				b.Content.ToString().Substring(0, 1))
			{
				if (probalkozas == 1) pontszam += 3;
				else if (probalkozas == 2) pontszam += 2;
				else if (probalkozas == 3) pontszam += 1;

				lblPontszam.Content = "Pontszám: " + pontszam;
				b.Background = Brushes.Green;

				if (kerdes_sorszam == szurtKerdesek.Count - 1)
					ShowSummary();
				else
				{
					kerdes_sorszam++;
					KerdesMegjelenito(kerdes_sorszam);
				}
			}
			else
			{
				b.Background = Brushes.Red;

				if (probalkozas == 4)
				{
					kerdes_sorszam++;
					if (kerdes_sorszam < szurtKerdesek.Count)
						KerdesMegjelenito(kerdes_sorszam);
					else
						ShowSummary();
				}
			}
		}

		private void sldKerdesekSzama_ValueChanged(object sender,
			RoutedPropertyChangedEventArgs<double> e)
		{
			if (lblKerdesekSzama != null)
			{
				maxKerdesSzam = (int)sldKerdesekSzama.Value;
				lblKerdesekSzama.Content = maxKerdesSzam.ToString();
			}
		}

		private void ShowSummary()
		{
			canvasGame.Visibility = Visibility.Collapsed;
			canvasSummary.Visibility = Visibility.Visible;

			int osszesKerdes = szurtKerdesek.Count;

			lblElerhetoPont.Content =
				$"Elért pont/Elérhető pont: {pontszam}/{osszesKerdes * 3}";

			lblJoValaszokSzazaleka.Content =
				$"Jó válaszok százaléka: {((double)pontszam / (osszesKerdes * 3) * 100):F2}%";
		}

		private void btnRogzit_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				using (StreamWriter sw = new StreamWriter("eredmenyek.txt", true))
				{
					sw.WriteLine($"{felhasznaloNev}: {pontszam}");
				}

				MessageBox.Show("Eredmény sikeresen rögzítve!");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Hiba: " + ex.Message);
			}
		}

		private void btnUjJatek_Click(object sender, RoutedEventArgs e)
		{
			canvasSummary.Visibility = Visibility.Collapsed;
			canvasStart.Visibility = Visibility.Visible;
		}

		private void btnKilepes_Click(object sender, RoutedEventArgs e)
		{
			Close();
		}
	}
}
