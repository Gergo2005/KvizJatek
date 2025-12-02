namespace Kviz
{
	internal class Adatok
	{
		public string Kerdes { get; set; }
		public string Valasz1 { get; set; }
		public string Valasz2 { get; set; }
		public string Valasz3 { get; set; }
		public string Valasz4 { get; set; }
		public string Helyes_valasz { get; set; }
		public string Tema { get; set; }

		public Adatok(string kerdes, string valasz1, string valasz2, string valasz3,
					  string valasz4, string helyes_valasz, string tema)
		{
			Kerdes = kerdes;
			Valasz1 = valasz1;
			Valasz2 = valasz2;
			Valasz3 = valasz3;
			Valasz4 = valasz4;
			Helyes_valasz = helyes_valasz;
			Tema = tema;
		}
	}
}
