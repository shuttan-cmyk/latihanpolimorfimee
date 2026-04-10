ImageProcessor imageProcessor = new ImageProcessor();
imageProcessor.Resize(-20);
imageProcessor.Resize(50);
imageProcessor.Resize(200);
imageProcessor.Resize(100);
imageProcessor.Resize(600, 400);
imageProcessor.Resize("A4");

class ImageProcessor

{
	public void Resize(int persen)
	{
		if (persen <= 0)
		{
			Console.WriteLine("Eror! Persentase tidak boleh nol atau negatif");
		}
		else if (persen <= 100)
		{
			Console.WriteLine($"Mengecilkan gambar sebesar {persen}%");
		}
		else if (persen > 100)
		{
			Console.WriteLine($"Memperbesar gambar sebesar {persen}%");
		}
		else
		{
			Console.WriteLine("Ukuran tetap (100%)! tidak ada perubahan");
		}
	}

	public void Resize(int panjang, int lebar)
	{
		Console.WriteLine($"Mengubah ukuran gambar menjadi {panjang} px X {lebar}");
	}

	public void Resize(string ukuranKertas)
	{
		Console.WriteLine($"Menyesuaikan ke format kertas {ukuranKertas}");
	}

}
