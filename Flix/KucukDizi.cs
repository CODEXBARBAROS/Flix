using System;
namespace Flix
{
	public class KucukDizi
	{
        public string Ad { get; set; }
        public string Tur { get; set; }
        public string Yonetmen { get; set; }

        public override string ToString()
        {
            return $"Ad: {Ad}, Tür: {Tur}, Yönetmen: {Yonetmen}";
        }
    }
}

